using Model.Enums;
using Model.Interfaces;
using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model.Services
{
    internal class UnitService
    {
        private readonly IUnitOfWorkCreate<Entity, GameState> _unitOfWorkCreate;
        private readonly Random _rand = new Random();

        private readonly IUnitCatalog _unitCatalog;

        internal const int RandomUnitBaseCost = 200;
        private const double RandomUnitCostGrowth = 1.5;
        private const int RandomUnitMaxCost = 1000000;
        private int _randomUnitCost = RandomUnitBaseCost;

        /// <summary>
        /// Текущая стоимость генерации случайного юнита.
        /// </summary>
        public int RandomUnitCost
        {
            get => _randomUnitCost;
            set
            {
                if (value < RandomUnitBaseCost)
                {
                    _randomUnitCost = RandomUnitBaseCost;
                }
                else if (value > RandomUnitMaxCost)
                {
                    _randomUnitCost = RandomUnitMaxCost;
                }
                else
                {
                    _randomUnitCost = value;
                }
            }
        }

        /// <summary>
        /// Конструктор сервиса юнитов с внедрением фабрики работы с БД (Dependency Injection).
        /// </summary>
        /// <param name="unitOfWorkCreate">Фабрика единиц работы для чтения и сохранения игровых данных.</param>
        /// <param name="unitCatalog">Каталог, содержащий доступные в магазине шаблоны юнитов.</param>
        public UnitService(IUnitOfWorkCreate<Entity, GameState> unitOfWorkCreate, IUnitCatalog unitCatalog)
        {
            _unitOfWorkCreate = unitOfWorkCreate ?? throw new ArgumentNullException(nameof(unitOfWorkCreate));
            _unitCatalog = unitCatalog ?? throw new ArgumentNullException(nameof(unitCatalog));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private IUnitOfWork<Entity, GameState> CreateUnitOfWork()
        {
            return _unitOfWorkCreate.Create();
        }

        /// <summary>
        /// Сбрасывает стоимость генерации случайного юнита до базовой.
        /// </summary>
        /// <returns>Базовая стоимость генерации, установленная после сброса.</returns>
        public int ResetRandomUnitCost()
        {
            RandomUnitCost = RandomUnitBaseCost;
            return RandomUnitCost;
        }

        /// <summary>
        /// Возвращает суммарный базовый доход всех юнитов армии игрока.
        /// </summary>
        /// <returns>Сумма доходов юнитов армии с учётом их уровней и рангов, до применения престижа.</returns>
        public int GetTotalYield()
        {
            return GetPlayerUnits().Sum(e => e.Yield);
        }

        /// <summary>
        /// Возвращает каталог юнитов, доступных для покупки.
        /// </summary>
        /// <returns>Список записей магазина с характеристиками юнитов и признаком наличия каждого в армии.</returns>
        public IReadOnlyList<ShopUnitDto> GetUnitCatalog()
        {
            var ownedNames = new HashSet<string>(GetPlayerUnits().Select(unit => unit.Name), StringComparer.Ordinal);

            var rows = new List<ShopUnitDto>();

            foreach (var unit in _unitCatalog.Units)
            {
                rows.Add(new ShopUnitDto(unit.Id, unit.Name, unit.Race.ToString(), unit.Rank.ToString(), unit.Level, unit.GetBaseYield(),
                    unit.Yield, unit.Price, ownedNames.Contains(unit.Name)));
            }

            return rows.AsReadOnly();
        }

        /// <summary>
        /// Возвращает список купленных игроком юнитов (только для чтения).
        /// </summary>
        /// <returns>Список доменных объектов юнитов, принадлежащих игроку.</returns>
        public IReadOnlyList<Entity> GetPlayerUnits()
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                return ReadPlayerUnits(unitOfWork).AsReadOnly();
            }
        }

        /// <summary>
        /// Формирует данные для отображения каждого купленного юнита в армии игрока.
        /// </summary>
        /// <returns>Список записей армии с рассчитанным доходом и ценой продажи каждого юнита.</returns>
        public IReadOnlyList<ArmyUnitDto> GetArmyRows()
        {
            return GetPlayerUnits().Select(unit => new ArmyUnitDto(unit.Id, unit.Name, unit.Race.ToString(), unit.Rank.ToString(), unit.Level, unit.Yield, unit.Price, unit.SalePrice)).ToList();
        }
        /// <summary>
        /// Используется для получения списка юнитов игрока в рамках одной транзакции.
        /// </summary>
        /// <param name="unitOfWork">Реализация UnitOfWork</param>
        /// <returns>Список юнитов игрока</returns>
        private List<Entity> ReadPlayerUnits(IUnitOfWork<Entity, GameState> unitOfWork)
        {
            List<Entity> units = new List<Entity>();
            foreach (var entity in unitOfWork.Entities.ReadAll())
            {
                if (entity.IsPlayerUnit)
                {
                    units.Add(entity);
                }
            }
            return units;
        }

        /// <summary>
        /// Создаёт нового юнита и добавляет его в общий каталог магазина.
        /// </summary>
        /// <param name="name">Имя юнита.</param>
        /// <param name="race">Раса юнита.</param>
        /// <param name="rank">Ранг юнита.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        public void AddUnitToCatalog(string name, Race race, Rank rank, int baseYield, int price)
        {
            Entity unit = new Entity(name, race, rank, baseYield, price)
            {
                IsPlayerUnit = false
            };

            using (var unitOfWork = CreateUnitOfWork())
            {
                unitOfWork.Entities.Add(unit);
                unitOfWork.Save();
            }

            _unitCatalog.AddUnit(unit);
        }
        /// <summary>
        /// Создаёт случайного юнита в каталоге. Возвращает null, если создать больше нельзя.
        /// </summary>
        /// <param name="race">Раса юнита.</param>
        /// <returns>Добавленный в каталог юнит или null, если для указанной расы не удалось подобрать имя.</returns>
        public Entity TryCreateRandomUnit(Race race)
        {
            if (!_unitCatalog.AddUnitRandomized(race)) return null;
            return _unitCatalog.Units[_unitCatalog.Units.Count - 1];
        }
        /// <summary>
        /// Возвращает стоимость следующего случайного юнита, учитывая рост стоимости.
        /// </summary>
        /// <returns>Стоимость следующего случайного юнита</returns>
        public int GetNextRandomUnitCost() =>
            Math.Min(RandomUnitMaxCost, (int)Math.Ceiling(RandomUnitCost * RandomUnitCostGrowth));

        /// <summary>
        /// Возвращает юнитов каталога, цена которых не превышает текущее золото игрока.
        /// </summary>
        /// <param name="currentGold">Запас золота, с которым сравнивается цена покупки юнита.</param>
        /// <returns>Юниты каталога, цена которых не превышает доступное золото.</returns>
        public List<Entity> GetAffordableUnits(long currentGold)
        {
            return _unitCatalog.Units
                .Where(u => u.Price <= currentGold)
                .ToList();
        }

        /// <summary>
        /// Возвращает юнитов каталога указанной расы.
        /// </summary>
        /// <param name="race">Раса юнита.</param>
        /// <returns>Список юнитов каталога указанной расы.</returns>
        public List<Entity> GetUnitsByRace(Race race)
        {
            return _unitCatalog.Units
                .Where(u => u.Race == race)
                .ToList();
        }

        /// <summary>
        /// Удаляет юнита из армии игрока по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор купленного юнита в армии игрока.</param>
        /// <returns>true, если юнит найден в армии и удалён, иначе false.</returns>
        public bool RemovePlayerUnit(Guid id)
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                Entity unit = unitOfWork.Entities.ReadById(id);

                if (unit == null || !unit.IsPlayerUnit)
                {
                    return false;
                }

                unitOfWork.Entities.Delete(id);
                unitOfWork.Save();
            }
            return true;
        }

        /// <summary>
        /// Удаляет юнита из каталога по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <returns>true, если запись каталога найдена и удалена, иначе false.</returns>
        public bool RemoveCatalogUnit(Guid id)
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                Entity unit = unitOfWork.Entities.ReadById(id);

                if (unit == null || unit.IsPlayerUnit)
                {
                    return false;
                }

                unitOfWork.Entities.Delete(id);
                unitOfWork.Save();
            }

            _unitCatalog.RemoveUnit(id);
            return true;
        }

        /// <summary>
        /// Проверяет по имени, куплен ли юнит.
        /// </summary>
        /// <param name="unit">Юнит, имя которого нужно проверить в армии игрока.</param>
        /// <returns>true, если в армии есть юнит с таким именем, иначе false.</returns>
        public bool IsUnitOwnedbyName(Entity unit)
        {
            foreach (var playerUnit in GetPlayerUnits())
            {
                if (playerUnit.Name == unit.Name)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Обновляет характеристики юнита в каталоге.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        /// <returns>true, если изменения сохранены для выбранной записи каталога, иначе false.</returns>
        public bool EditCatalogUnit(Guid id, int baseYield, int price)
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                Entity old = unitOfWork.Entities.ReadById(id);

                if (old == null || old.IsPlayerUnit)
                {
                    return false;
                }

                Entity updated = new Entity(old.Name, old.Race, old.Rank, baseYield, price)
                {
                    Id = old.Id,
                    Level = old.Level,
                    IsPlayerUnit = false
                };

                unitOfWork.Entities.Update(updated);
                unitOfWork.Save();

                _unitCatalog.UpdateUnit(updated);
            }
            return true;
        }

        /// <summary>
        /// Группирует юнитов армии по названию расы.
        /// </summary>
        /// <returns>Словарь, в котором названию расы соответствует список юнитов этой расы из армии.</returns>
        public Dictionary<string, List<Entity>> GetPlayerUnitsByRace() =>
            GetPlayerUnits().GroupBy(u => u.Race.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        /// <summary>
        /// Группирует юнитов армии по названию ранга.
        /// </summary>
        /// <returns>Словарь, в котором названию ранга соответствует список юнитов этого ранга из армии.</returns>
        public Dictionary<string, List<Entity>> GetPlayerUnitsByRank() =>
            GetPlayerUnits().GroupBy(u => u.Rank.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        /// <summary>
        /// Группирует юнитов магазина по названию расы.
        /// </summary>
        /// <returns>Словарь, в котором названию расы соответствует список юнитов этой расы из магазина.</returns>
        public Dictionary<string, List<Entity>> GetCatalogUnitsByRace() =>
            _unitCatalog.Units.GroupBy(u => u.Race.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        /// <summary>
        /// Группирует юнитов магазина по названию ранга.
        /// </summary>
        /// <returns>Словарь, в котором названию ранга соответствует список юнитов этого ранга из магазина.</returns>
        public Dictionary<string, List<Entity>> GetCatalogUnitsByRank() =>
            _unitCatalog.Units.GroupBy(u => u.Rank.ToString()).ToDictionary(g => g.Key, g => g.ToList());

        internal int CheapestAvailableCost()
        {
            int cheapest = RandomUnitCost;
            IReadOnlyList<Entity> catalog = _unitCatalog.Units;
            for (int i = 0; i < catalog.Count; i++)
            {
                int price = catalog[i].Price;
                if (price < cheapest)
                {
                    cheapest = price;
                }
            }
            return cheapest;
        }

        /// <summary>
        /// Выбирает случайного юнита и проводит проверку на повышение уровня.
        /// </summary>
        /// <returns>true, если уровень выбранного юнита повышен и сохранён, иначе false.</returns>
        public bool TryRandomLevelUp()
        {
            using (var unitOfWork = CreateUnitOfWork())
            {
                List<Entity> units = ReadPlayerUnits(unitOfWork);
                if (units.Count == 0) return false;

                Entity unit = units[_rand.Next(units.Count)];
                if (unit.Level >= 99) return false;

                Race race = unit.Race;
                var field = race.GetType().GetField(race.ToString());
                if (field == null) return false;

                var tierAttr = (TierAttribute)Attribute.GetCustomAttribute(field, typeof(TierAttribute));
                if (tierAttr == null || tierAttr.Tier <= 0) return false;

                double successChance = 0.05 / tierAttr.Tier;

                if (_rand.NextDouble() < successChance)
                {
                    unit.Level++;
                    unitOfWork.Entities.Update(unit);
                    unitOfWork.Save();
                    return true;
                }
            }
            return false;
        }
    }
}