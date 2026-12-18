using Model;
using Model.Enums;
using Model.Interfaces;
using Shared;
using System;

namespace Presenter
{
    internal class ShopPresenter : IDisposable
    {
        private readonly IShopView _shopView;
        private readonly ILogic _logic;


        /// <summary>
        /// Связывает магазин с игровой логикой, заполняет список рас и выводит начальные баланс и каталог.
        /// </summary>
        /// <param name="shopView">Представление магазина, которое отображает каталог и передаёт запросы игрока.</param>
        /// <param name="logic">Фасад игровой модели для выполнения команд и получения уведомлений об изменениях.</param>
        public ShopPresenter(IShopView shopView, ILogic logic)
        {
            _shopView = shopView;
            _logic = logic;

            _shopView.BuyRequest += OnBuyRequest;
            _logic.GoldChanged += UpdateBalance;
            _logic.StateChanged += UpdateCatalog;
            _logic.ShopBalanceInfo += _shopView.ShowBalance;
            _shopView.AddRandomRequest += OnAddRandomRequest;
            _shopView.RemoveRequest += OnRemoveRequest;
            _shopView.EditRequest += OnEditRequest;

            string[] raceNames = Enum.GetNames(typeof(Race));
            _shopView.SetAvailableRaces(raceNames);

            UpdateCatalog();
        }
        private void UpdateBalance(long gold) 
        {
            _logic.RequestShopBalance();
        }
        private void UpdateCatalog()
        {
            var units = _logic.GetUnitCatalog();
            _shopView.ShowCatalog(units);
        }
        private void OnBuyRequest(Guid Id) 
        {
            BuyResult result = _logic.BuyUnit(Id);

            switch (result) 
            {
                case BuyResult.Success:
                    _shopView.PurchaseSuccess();
                    break;

                case BuyResult.AlreadyOwned:
                    _shopView.PurchaseError("You already own this unit");
                    break;

                case BuyResult.NotEnoughGold:
                    _shopView.PurchaseError("Not enough gold.");
                    break;

                case BuyResult.NotFound:
                    _shopView.PurchaseError("Unit not found.");
                    break;
            }
        }
        private void OnAddRandomRequest(string raceName) 
        {
            if (!Enum.TryParse(raceName, out Race race)) 
            {
                _shopView.PurchaseError("Race not found.");
                return;
            }

            AddRandomResult result = _logic.AddRandomUnitToCatalog(race);

            switch (result) 
            {
                case AddRandomResult.Success:
                    _shopView.PurchaseSuccess();
                    break;

                case AddRandomResult.NotEnoughGold:
                    _shopView.PurchaseError(
                        $"Not enough gold. You need {_logic.RandomUnitCost}, you have {_logic.Gold}.");
                    break;

                case AddRandomResult.NoMoreUnits:
                    _shopView.PurchaseError(
                        "All possible units of this race are already in the catalog.");
                    break;
            }
        }
        private void OnEditRequest(EditUnitDto changes)
        {
            bool updated = _logic.EditCatalogUnit(changes.Id, changes.BaseYield, changes.Price);

            if (!updated) _shopView.PurchaseError("Could not update this unit.");
        }
        private void OnRemoveRequest(Guid unitId)
        {
            bool removed = _logic.RemoveCatalogUnit(unitId);

            if (!removed) _shopView.PurchaseError("Could not remove this unit from the catalog.");
        }
        /// <summary>
        /// Отписывает презентер от событий представления и игровой модели.
        /// </summary>
        public void Dispose() 
        {
            _shopView.BuyRequest -= OnBuyRequest;
            _logic.GoldChanged -= UpdateBalance;
            _logic.StateChanged -= UpdateCatalog;
            _logic.ShopBalanceInfo -= _shopView.ShowBalance;
            _shopView.AddRandomRequest -= OnAddRandomRequest;
            _shopView.RemoveRequest -= OnRemoveRequest;
            _shopView.EditRequest -= OnEditRequest;
        }
    }
}
