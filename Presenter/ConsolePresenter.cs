using Model;
using Model.Enums;
using Model.Interfaces;
using Shared;
using Shared.DTO;
using System;

namespace Presenter
{
    internal class ConsolePresenter : IDisposable
    {
        private readonly IConsoleView _view;
        private readonly ILogic _logic;

        /// <summary>
        /// Связывает консоль с игровой логикой, подписывается на события и передаёт начальные данные заголовка.
        /// </summary>
        /// <param name="view">Консольное представление, принимающее данные и передающее команды игрока.</param>
        /// <param name="logic">Фасад игровой модели для выполнения команд и получения уведомлений об изменениях.</param>
        public ConsolePresenter(IConsoleView view, ILogic logic)
        {
            _view = view;
            _logic = logic;

            _view.BuyRequest += OnBuyRequest;
            _view.AddRandomRequest += OnAddRandomRequest;
            _view.EditRequest += OnEditRequest;
            _logic.PrestigeInfo += _view.SetPrestigeInfo;
            _logic.ConsoleHeaderInfo += _view.SetHeader;
            _view.RemoveRequest += OnRemoveRequest;
            _view.CatalogRequest += OnCatalogRequest;
            _view.ArmyRequest += OnArmyRequest;
            _view.SellRequest += OnSellRequest;
            _view.PrestigeInfoRequest += OnPrestigeInfoRequest;
            _view.PrestigeRequest += OnPrestigeRequest;
            _logic.WinGame += _view.OnWinGame;
            _logic.LoseGame += _view.OnGameOver;
        }
        private void OnBuyRequest(ShopUnitDto unit)
        {
            BuyResult result = _logic.BuyUnit(unit.Id);

            switch (result)
            {
                case BuyResult.Success:
                    _view.ShowMessage($"{unit.Name} успешно куплен.");
                    break;

                case BuyResult.NotEnoughGold:
                    _view.ShowMessage("Недостаточно золота.");
                    break;

                case BuyResult.AlreadyOwned:
                    _view.ShowMessage("Этот юнит уже есть в вашей армии.");
                    break;

                case BuyResult.NotFound:
                    _view.ShowMessage("Юнит не найден в каталоге.");
                    break;
            }
        }
        private void OnAddRandomRequest()
        {
            string[] raceNames = Enum.GetNames(typeof(Race));
            Race race;

            while (true)
            {
                string input = _view.ReadRace(raceNames);

                if (Enum.TryParse(input, true, out race) && Enum.IsDefined(typeof(Race), race)) break;

                _view.ShowMessage("Неверная раса. Повтори ввод.");
            }

            var result = _logic.AddRandomUnitToCatalog(race);

            switch (result)
            {
                case AddRandomResult.Success:
                    _view.ShowMessage($"Случайный юнит добавлен в каталог!\nСледующая генерация будет стоить {_logic.RandomUnitCost} золота.");
                    break;

                case AddRandomResult.NotEnoughGold:
                    _view.ShowMessage($"Недостаточно золота. Нужно {_logic.RandomUnitCost}, у вас {_logic.Gold}.");
                    break;

                case AddRandomResult.NoMoreUnits:
                    _view.ShowMessage($"Все возможные юниты расы «{race}» уже есть в каталоге.");
                    break;
            }
        }
        private void OnEditRequest(EditUnitDto changes)
        {
            bool updated = _logic.EditCatalogUnit(changes.Id, changes.BaseYield, changes.Price);

            if (updated) _view.ShowMessage("Юнит обновлён!");
            else _view.ShowMessage("Не удалось обновить юнита.");
        }

        private void OnRemoveRequest(ShopUnitDto unit)
        {
            bool removed = _logic.RemoveCatalogUnit(unit.Id);

            if (removed) _view.ShowMessage($"{unit.Name} удалён из каталога.");
            else _view.ShowMessage("Не удалось удалить юнита из каталога.");
        }
        private void OnCatalogRequest()
        {
            _view.SetCatalog(_logic.GetUnitCatalog());
        }
        private void OnArmyRequest()
        {
            _view.SetArmy(_logic.GetPlayerUnits());
        }

        private void OnSellRequest(ArmyUnitDto unit)
        {
            if (_logic.SellPlayerUnit(unit.Id)) _view.ShowMessage($"{unit.Name} продан за {unit.SalePrice} золота.");
            else _view.ShowMessage("Не удалось продать юнита.");
        }
        private void OnPrestigeInfoRequest()
        {
            _logic.RequestPrestigeInfo();
        }
        private void OnPrestigeRequest()
        {
            if (_logic.Prestige()) _view.ShowMessage($"Престиж выполнен! Новый множитель: ×{_logic.IncomeMultiplier}.");
            else _view.ShowMessage("Повысить престиж сейчас нельзя.");
        }
        /// <summary>
        /// Отписывает презентер от событий представления и игровой модели.
        /// </summary>
        public void Dispose()
        {
            _view.BuyRequest -= OnBuyRequest;
            _view.AddRandomRequest -= OnAddRandomRequest;
            _view.EditRequest -= OnEditRequest;
            _view.RemoveRequest -= OnRemoveRequest;
            _view.CatalogRequest -= OnCatalogRequest;
            _logic.PrestigeInfo -= _view.SetPrestigeInfo;
            _logic.ConsoleHeaderInfo -= _view.SetHeader;
            _view.ArmyRequest -= OnArmyRequest;
            _view.SellRequest -= OnSellRequest;
            _view.PrestigeInfoRequest -= OnPrestigeInfoRequest;
            _view.PrestigeRequest -= OnPrestigeRequest;
            _logic.WinGame -= _view.OnWinGame;
            _logic.LoseGame -= _view.OnGameOver;
        }
    }
}
