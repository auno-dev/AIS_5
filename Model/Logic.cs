using Model.Enums;
using Model.Interfaces;
using Model.Services;
using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;

namespace Model
{
    public class Logic : ILogic
    {
        private Guid gameStateId;
        private readonly GameTimer _tickTimer;
        private readonly IUnitCatalog _unitCatalog;
        private readonly ProgressionService _progressionService = new ProgressionService();
        private readonly UnitService _unitService;
        private readonly TimeSpan _baseInterval = TimeSpan.FromSeconds(4);
        private readonly object gameLock = new object();
        private bool _isDisposed;
        private bool _gameOver;
        private long _gold = 500;
        private readonly IUnitOfWorkCreate<Entity, GameState> unitOfWorkCreate;

        /// <summary>
        /// Доход за один тик с учетом текущего уровня престижа.
        /// </summary>
        public int GoldPerTick { get; private set; }
        /// <summary>
        /// Текущее количество золота игрока
        /// </summary>
        public long Gold
        {
            get { return _gold; }
            private set 
            { 
                _gold = value;
                GoldChanged?.Invoke(value);
            }
        }
        /// <summary>
        /// Получает текущий уровень престижа.
        /// </summary>
        public int PrestigeLevel => _progressionService.PrestigeLevel;
        /// <summary>
        /// Получает текущий множитель дохода в зависимости от уровня престижа.
        /// </summary>
        public int IncomeMultiplier => _progressionService.IncomeMultiplier;
        /// <summary>
        /// Получает размер доходности, требуемый для перехода на следующий уровень престижа.
        /// </summary>
        public int PrestigeIncomeRequirement => _progressionService.PrestigeIncomeRequirement;
        /// <summary>
        /// Возвращает значение, указывающее, достигнут ли максимальный уровень престижа.
        /// </summary>
        public bool IsMaxPrestige => _progressionService.IsMaxPrestige;
        /// <summary>
        /// Возвращает значение, указывающее, может ли быть повышен престиж при текущей доходности за тик.
        /// </summary>
        public bool CanPrestige => _progressionService.CanPrestige(GoldPerTick);
        /// <summary>
        /// Получает текущую стоимость генерации случайного юнита.
        /// </summary>
        public int RandomUnitCost => _unitService.RandomUnitCost;
        
        /// <summary>
        /// Событие поражения в игре.
        /// </summary>
        public event Action LoseGame;
        /// <summary>
        /// Событие победы в игре.
        /// </summary>
        public event Action WinGame;

        /// <summary>
        /// Событие изменения баланса золота.
        /// </summary>
        public event Action<long> GoldChanged;
        /// <summary>
        /// Событие изменения состояния игры.
        /// </summary>
        public event Action StateChanged;
        /// <summary>
        /// Событие на изменение Армии
        /// </summary>
        public event Action<IReadOnlyList<ArmyUnitDto>> UpdateArmyE;
        /// <summary>
        /// Передаёт текущий уровень престижа, множитель дохода, требуемый доход и сведения о возможности повышения.
        /// </summary>
        public event Action<PrestigeDto> PrestigeInfo;
        /// <summary>
        /// Передаёт доход армии за тик до применения множителя, текущий уровень престижа и множитель дохода.
        /// </summary>
        public event Action<MainStatsDto> MainStatsInfo;
        /// <summary>
        /// Передаёт текущий запас золота, доход за тик и стоимость добавления случайного юнита для заголовка консоли.
        /// </summary>
        public event Action<ConsoleHeaderDto> ConsoleHeaderInfo;
        /// <summary>
        /// Передаёт текущий запас золота и стоимость добавления случайного юнита для отображения в магазине.
        /// </summary>
        public event Action<ShopBalanceDto> ShopBalanceInfo;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="Logic"/> и запускает игровой таймер.
        /// </summary>
        /// <param name="unitOfWorkCreate">Фабрика единиц работы для чтения и сохранения игровых данных.</param>
        /// <param name="unitCatalog">Каталог, содержащий доступные в магазине шаблоны юнитов.</param>
        public Logic(IUnitOfWorkCreate<Entity, GameState> unitOfWorkCreate, IUnitCatalog unitCatalog)
        {
            this.unitOfWorkCreate = unitOfWorkCreate;
            _unitCatalog = unitCatalog;
            _unitService = new UnitService(this.unitOfWorkCreate, _unitCatalog);

            InitializeGame();
            _isDisposed = false;
            _tickTimer = new GameTimer(_baseInterval);

            SubscribeToTick(GoldTickAdd, () => {
                if (_unitService.TryRandomLevelUp())
                {
                    StateChanged?.Invoke();
                    UpdateArmyE?.Invoke(GetPlayerUnits());
                }
            });

            StateChanged += RequestConsoleHeader;
            StateChanged += CalculateTotalYield;
            StateChanged += RequestMainStats;
            StateChanged += CheckGameOver; 

            CalculateTotalYield();
            _tickTimer.Start();
        }

        /// <summary>
        /// Старт новой игры: сброс состояния, создание нового юнита и сохранение состояния.
        /// </summary>
        public void NewGame()
        {
            bool wasRunning = _tickTimer.IsRunning;
            _tickTimer.Stop();

            try
            {
                lock (gameLock)
                {
                    List<Entity> oldCatalog = _unitCatalog.Units.ToList();

                    try
                    {
                        _unitCatalog.Clear();

                        if (!_unitCatalog.AddUnitRandomized(Race.Человек))
                        {
                            throw new InvalidOperationException("Не удалось создать первого юнита.");
                        }

                        GameState state = new GameState();
                        Entity firstUnit = _unitCatalog.Units[0];

                        using (var unitOfWork = CreateUnitOfWork())
                        {
                            foreach (var unit in unitOfWork.Entities.ReadAll())
                            {
                                unitOfWork.Entities.Delete(unit.Id);
                            }

                            foreach (var oldState in unitOfWork.GameStates.ReadAll())
                            {
                                unitOfWork.GameStates.Delete(oldState.Id);
                            }

                            unitOfWork.GameStates.Add(state);
                            unitOfWork.Entities.Add(firstUnit);

                            unitOfWork.Save();
                        }

                        gameStateId = state.Id;
                        _gold = state.Gold;
                        _progressionService.SetPrestigeLevel(state.PrestigeLevel);
                        _unitService.RandomUnitCost = state.RandomUnitCost;

                        GoldPerTick = 0;
                        _gameOver = false;
                    }
                    catch
                    {
                        _unitCatalog.Clear();

                        foreach (var unit in oldCatalog)
                        {
                            _unitCatalog.AddUnit(unit);
                        }

                        throw;
                    }
                }
            }
            catch
            {
                if (wasRunning)
                {
                    _tickTimer.Start();
                }

                throw;
            }

            _tickTimer.SetInterval(_baseInterval);

            GoldChanged?.Invoke(_gold);
            StateChanged?.Invoke();
            UpdateArmyE?.Invoke(GetPlayerUnits());

            _tickTimer.Start();
        }

        /// <summary>
        /// Инициализирует игру
        /// </summary>
        /// <exception cref="InvalidOperationException">Ошибка в создании нового юнита</exception>
        private void InitializeGame()
        {
            _unitCatalog.Clear();

            using (var unitOfWork = CreateUnitOfWork())
            {
                GameState state =
                    unitOfWork.GameStates.ReadAll().SingleOrDefault();

                if (state == null)
                {
                    state = new GameState();

                    bool added = _unitCatalog.AddUnitRandomized(Race.Человек);

                    if (!added)
                    {
                        throw new InvalidOperationException(
                            "Не удалось создать первого юнита.");
                    }

                    Entity firstUnit = _unitCatalog.Units[0];

                    unitOfWork.GameStates.Add(state);
                    unitOfWork.Entities.Add(firstUnit);

                    unitOfWork.Save();
                }
                else
                {
                    foreach (var entity in unitOfWork.Entities.ReadAll())
                    {
                        if (!entity.IsPlayerUnit)
                        {
                            _unitCatalog.AddUnit(entity);
                        }
                    }
                }

                gameStateId = state.Id;
                _gold = state.Gold;
                _progressionService.SetPrestigeLevel(state.PrestigeLevel);
                _unitService.RandomUnitCost = state.RandomUnitCost;
            }
        }

        private IUnitOfWork<Entity, GameState> CreateUnitOfWork()
        {
            return unitOfWorkCreate.Create();
        }

        /// <summary>
        /// Обновляет состояние игры
        /// </summary>
        /// <param name="unitOfWork">Реализация UnitOfWork</param>
        /// <param name="gold">Золото</param>
        /// <param name="prestigeLevel">Уровень престижа</param>
        /// <param name="randomUnitCost">Стоимость случайного юнита</param>
        /// <exception cref="InvalidOperationException">Ошибка при обновлении состояния игры</exception>
        private void UpdateGameState(IUnitOfWork<Entity, GameState> unitOfWork, long gold, int prestigeLevel, int randomUnitCost)
        {
            GameState state = unitOfWork.GameStates.ReadById(gameStateId);

            if (state == null)
            {
                throw new InvalidOperationException("Сохранение игры не найдено.");
            }

            state.Gold = gold;
            state.PrestigeLevel = prestigeLevel;
            state.RandomUnitCost = randomUnitCost;

            unitOfWork.GameStates.Update(state);
        }

        /// <summary>
        /// Подписывает обработчики на событие тика таймера.
        /// </summary>
        /// <param name="handlers">Массив обработчиков событий.</param>
        public void SubscribeToTick(params Action[] handlers)
        {
            for (int i = 0; i < handlers.Length; i++)
            {
                _tickTimer.OnTick += handlers[i];
            }
        }

        /// <summary>
        /// Начисление монет за тик.
        /// </summary>
        public void GoldTickAdd()
        {
            lock (gameLock)
            {
                using (var unitOfWork = CreateUnitOfWork())
                {
                    int totalYield = _unitService.GetTotalYield();
                    int income = totalYield * _progressionService.IncomeMultiplier;

                    if (income <= 0)
                    {
                        GoldPerTick = 0;
                        return;
                    }

                    long newGold = _gold + income;

                    UpdateGameState(unitOfWork, newGold, _progressionService.PrestigeLevel, _unitService.RandomUnitCost);
                    unitOfWork.Save();

                    _gold = newGold;
                    GoldPerTick = income;
                }
            }

            GoldChanged?.Invoke(_gold);
        }

        /// <summary>
        /// Возвращает долю интервала, прошедшую с момента последнего игрового тика.
        /// </summary>
        /// <returns>Доля прошедшего интервала от 0 до 1. При остановленном таймере возвращает 0.</returns>
        public double GetProgressFraction()
        {
            return _tickTimer.GetProgressFraction();
        }

        /// <summary>
        /// Подсчет общей доходности юнитов через сервисы.
        /// </summary>
        public void CalculateTotalYield()
        {
            int totalYield = _unitService.GetTotalYield();
            GoldPerTick = totalYield * _progressionService.IncomeMultiplier;
            CheckGameOver();
        }

        /// <summary>
        /// Получает общую доходность юнитов игрока с учетом уровня престижа.
        /// </summary>
        /// <returns>Общая доходность юнитов</returns>
        public int GetTotalYield()
        {
            return _unitService.GetTotalYield();
        }

        /// <summary>
        /// Проверяет условия окончания игры (победа при достижении 250 юнитов или поражение при отсутствии ресурсов).
        /// </summary>
        private void CheckGameOver()
        {
            if (_gameOver) return;
            int count = _unitService.GetPlayerUnits().Count;

            if (count >= 250)
            {
                _gameOver = true;
                WinGame?.Invoke();
                return;
            }

            bool dead;

            if (count == 0)
            {
                dead = Gold < _unitService.CheapestAvailableCost();
            }
            else
            {
                dead = Gold <= 0 && GoldPerTick <= 0;
            }

            if (dead)
            {
                _gameOver = true;
                LoseGame?.Invoke();
                NewGame();
            }
        }

        /// <summary>
        /// Покупает юнита из каталога, если хватает золота.
        /// </summary>
        /// <param name="unitId">ID юнита</param>
        /// <returns>Результат транзакции</returns>
        public BuyResult BuyUnit(Guid unitId)
        {
            lock (gameLock)
            {
                Entity unit = _unitCatalog.GetUnitById(unitId);

                if (unit == null) return BuyResult.NotFound;
                if (unit.Price > _gold) return BuyResult.NotEnoughGold;

                if (_unitService.IsUnitOwnedbyName(unit))
                {
                    return BuyResult.AlreadyOwned;
                }

                using (var unitOfWork = CreateUnitOfWork())
                {
                    Entity boughtUnit = unit.Clone();
                    boughtUnit.IsPlayerUnit = true;

                    long newGold = _gold - unit.Price;

                    unitOfWork.Entities.Add(boughtUnit);

                    UpdateGameState(unitOfWork, newGold, _progressionService.PrestigeLevel, _unitService.RandomUnitCost);
                    unitOfWork.Save();

                    _gold = newGold;
                }
            }

            GoldChanged?.Invoke(_gold);
            StateChanged?.Invoke();
            UpdateArmyE?.Invoke(GetPlayerUnits());

            return BuyResult.Success;
        }

        /// <summary>
        /// Продаёт юнита из армии: удаляет его и возвращает половину цены в золото.
        /// </summary>
        /// <param name="unitId">ID юнита</param>
        /// <returns>false, если юнит с таким id не найден.</returns>
        public bool SellPlayerUnit(Guid unitId)
        {
            lock (gameLock)
            {
                using (var unitOfWork = CreateUnitOfWork())
                {
                    Entity unit = unitOfWork.Entities.ReadById(unitId);

                    if (unit == null || !unit.IsPlayerUnit)
                    {
                        return false;
                    }

                    long newGold = _gold + unit.SalePrice;

                    unitOfWork.Entities.Delete(unitId);

                    UpdateGameState(unitOfWork, newGold, _progressionService.PrestigeLevel, _unitService.RandomUnitCost);

                    unitOfWork.Save();

                    _gold = newGold;
                }
            }

            GoldChanged?.Invoke(_gold);
            StateChanged?.Invoke();
            UpdateArmyE?.Invoke(GetPlayerUnits());

            return true;
        }

        /// <summary>
        /// Повышает престиж при выполнении условий
        /// </summary>
        /// <returns>true, если уровень престижа повышен, иначе false.</returns>
        public bool Prestige()
        {
            lock (gameLock)
            {
                if (!_progressionService.TryPrestige(GoldPerTick)) return false;

                int newPrestigeLevel = _progressionService.PrestigeLevel;
                List<Entity> oldCatalog = _unitCatalog.Units.ToList();

                try
                {
                    _unitCatalog.Clear();

                    foreach (Race race in Enum.GetValues(typeof(Race)))
                    {
                        if (!_unitCatalog.AddUnitRandomized(race))
                        {
                            throw new InvalidOperationException("Не удалось создать каталог для нового престижа.");
                        }
                    }
                    using (var unitOfWork = CreateUnitOfWork())
                    {
                        foreach (var unit in unitOfWork.Entities.ReadAll())
                        {
                            unitOfWork.Entities.Delete(unit.Id);
                        }

                        foreach (var unit in _unitCatalog.Units)
                        {
                            unitOfWork.Entities.Add(unit);
                        }

                        UpdateGameState(unitOfWork, 500, newPrestigeLevel, UnitService.RandomUnitBaseCost);
                        unitOfWork.Save();
                    }
                    _unitService.ResetRandomUnitCost();
                    _gold = 500;
                    GoldPerTick = 0;
                }
                catch
                {
                    _unitCatalog.Clear();

                    foreach (var unit in oldCatalog)
                    {
                        _unitCatalog.AddUnit(unit);
                    }

                    _progressionService.SetPrestigeLevel(newPrestigeLevel - 1);
                    throw;
                }
            }
            GoldChanged?.Invoke(_gold);
            StateChanged?.Invoke();
            UpdateArmyE?.Invoke(GetPlayerUnits());
            return true;
        }

        /// <summary>
        /// Возвращает каталог доступных юнитов.
        /// </summary>
        /// <returns>Список записей магазина с характеристиками юнитов и признаком наличия каждого в армии.</returns>
        public IReadOnlyList<ShopUnitDto> GetUnitCatalog()
        {
            lock (gameLock)
            {
                return _unitService.GetUnitCatalog();
            }
        }

        /// <summary>
        /// Возвращает список купленных юнитов игрока.
        /// </summary>
        /// <returns>Список купленных юнитов с данными для отображения армии.</returns>
        public IReadOnlyList<ArmyUnitDto> GetPlayerUnits()
        {
            return _unitService.GetArmyRows();
        }
        /// <summary>
        /// Возвращает список юнитов из каталога, цена которых не превышает текущее золото игрока.
        /// </summary>
        /// <returns>Список доступных для покупки юнитов.</returns>
        public List<Entity> GetAffordableUnits() => _unitService.GetAffordableUnits(_gold);

        /// <summary>
        /// Возвращает юнитов каталога указанной расы.
        /// </summary>
        /// <param name="race">Раса юнитов.</param>
        /// <returns>Список юнитов выбранной расы.</returns>
        public List<Entity> GetUnitsByRace(Race race) => _unitService.GetUnitsByRace(race);
        /// <summary>
        /// Группирует армию игрока по расам.
        /// </summary>
        /// <returns>Словарь, где ключ — название расы, а значение — список юнитов игрока.</returns>
        public Dictionary<string, List<Entity>> GetPlayerUnitsByRace() => _unitService.GetPlayerUnitsByRace();
        
        /// <summary>
        /// Группирует армию игрока по рангам.
        /// </summary>
        /// <returns>Словарь, где ключ — название ранга, а значение — список юнитов игрока.</returns>
        public Dictionary<string, List<Entity>> GetPlayerUnitsByRank() => _unitService.GetPlayerUnitsByRank();
        /// <summary>
        /// Группирует каталог юнитов по расам.
        /// </summary>
        /// <returns>Словарь, где ключ — название расы, а значение — список юнитов в каталоге.</returns>
        public Dictionary<string, List<Entity>> GetCatalogUnitsByRace() => _unitService.GetCatalogUnitsByRace();
        /// <summary>
        /// Группирует каталог юнитов по рангам.
        /// </summary>
        /// <returns>Словарь, где ключ — название ранга, а значение — список юнитов в каталоге.</returns>
        public Dictionary<string, List<Entity>> GetCatalogUnitsByRank() => _unitService.GetCatalogUnitsByRank();

        /// <summary>
        /// Проверяет наличие юнита в армии игрока по имени через сервис юнитов.
        /// </summary>
        /// <param name="unit">Юнит для проверки</param>
        /// <returns>True, если юнит куплен, иначе False</returns>
        public bool IsUnitOwnedbyName(Entity unit)
        {
            return _unitService.IsUnitOwnedbyName(unit);
        }

        /// <summary>
        /// Добавляет случайного юнита в каталог через сервис юнитов.
        /// </summary>
        /// <param name="race">Раса юнита</param>
        /// <returns>Результат добавления случайного юнита</returns>
        public AddRandomResult AddRandomUnitToCatalog(Race race)
        {
            lock (gameLock)
            {
                if (_gold < _unitService.RandomUnitCost) return AddRandomResult.NotEnoughGold;

                Entity unit = _unitService.TryCreateRandomUnit(race);
                if (unit == null) return AddRandomResult.NoMoreUnits;

                long newGold = _gold - _unitService.RandomUnitCost;
                int newCost = _unitService.GetNextRandomUnitCost();

                try
                {
                    using (var uow = CreateUnitOfWork())
                    {
                        uow.Entities.Add(unit);
                        UpdateGameState(uow, newGold, _progressionService.PrestigeLevel, newCost);
                        uow.Save();
                    }
                }
                catch
                {
                    _unitCatalog.RemoveUnit(unit.Id);
                    throw;
                }

                _gold = newGold;
                _unitService.RandomUnitCost = newCost;
            }

            GoldChanged?.Invoke(_gold);
            StateChanged?.Invoke();
            UpdateArmyE?.Invoke(GetPlayerUnits());
            return AddRandomResult.Success;
        }

        /// <summary>
        /// Добавляет нового юнита в общий каталог.
        /// </summary>
        /// <param name="name">Имя юнита.</param>
        /// <param name="race">Раса юнита.</param>
        /// <param name="rank">Ранг юнита.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        public void AddUnitToCatalog(string name, Race race, Rank rank, int baseYield, int price)
        {
            lock (gameLock) { _unitService.AddUnitToCatalog(name, race, rank, baseYield, price); }
            StateChanged?.Invoke();
        }

        /// <summary>
        /// Удаляет юнита из армии игрока.
        /// </summary>
        /// <param name="id">Идентификатор купленного юнита в армии игрока.</param>
        /// <returns>true, если юнит найден в армии и удалён, иначе false.</returns>
        public bool RemovePlayerUnit(Guid id)
        {
            bool success;
            lock (gameLock) { success = _unitService.RemovePlayerUnit(id); }
            if (success)
            {
                StateChanged?.Invoke();
            }
            return success;
        }
        /// <summary>
        /// Формирует сведения о престиже и условиях его повышения и передаёт их через событие <see cref="PrestigeInfo"/>.
        /// </summary>
        public void RequestPrestigeInfo()
        {
            PrestigeDto info;

            lock (gameLock)
            {
                info = new PrestigeDto(PrestigeLevel, IncomeMultiplier, PrestigeIncomeRequirement, IsMaxPrestige, CanPrestige);
            }

            PrestigeInfo?.Invoke(info);
        }
        /// <summary>
        /// Формирует статистику для главного окна и передаёт её через событие <see cref="MainStatsInfo"/>.
        /// </summary>
        public void RequestMainStats() 
        {
            MainStatsDto stats;

            lock (gameLock)
            {
                stats = new MainStatsDto(GetTotalYield(), PrestigeLevel, IncomeMultiplier);
            }

            MainStatsInfo?.Invoke(stats);
        }
        /// <summary>
        /// Формирует данные для заголовка консоли и передаёт их через событие <see cref="ConsoleHeaderInfo"/>.
        /// </summary>
        public void RequestConsoleHeader()
        {
            ConsoleHeaderDto header;

            lock (gameLock)
            {
                header = new ConsoleHeaderDto(Gold, GoldPerTick, RandomUnitCost);
            }

            ConsoleHeaderInfo?.Invoke(header);
        }
        /// <summary>
        /// Формирует данные о балансе магазина и передаёт их через событие <see cref="ShopBalanceInfo"/>.
        /// </summary>
        public void RequestShopBalance()
        {
            ShopBalanceDto balance;

            lock (gameLock)
            {
                balance = new ShopBalanceDto(Gold, RandomUnitCost);
            }

            ShopBalanceInfo?.Invoke(balance);
        }
        /// <summary>
        /// Удаляет юнита из каталога.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <returns>true, если запись каталога найдена и удалена, иначе false.</returns>
        public bool RemoveCatalogUnit(Guid id)
        {
            bool success;
            lock (gameLock) { success = _unitService.RemoveCatalogUnit(id); }
            if (success) 
            { 
                StateChanged?.Invoke(); 
            }
            return success;
        }
        /// <summary>
        /// Редактирует характеристики юнита в каталоге.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        /// <returns>true, если изменения сохранены для выбранной записи каталога, иначе false.</returns>
        public bool EditCatalogUnit(Guid id, int baseYield, int price)
        {
            bool success;
            lock (gameLock) { success = _unitService.EditCatalogUnit(id, baseYield, price); }
            if (success)
            {
                StateChanged?.Invoke();
            }
            return success;
        }
        /// <summary>
        /// Сбрасывает ресурс объекта
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed) return;
            _tickTimer.Dispose();

            _isDisposed = true;
        }
    }
}