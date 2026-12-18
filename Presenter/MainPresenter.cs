using Model;
using Model.Interfaces;
using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    internal class MainPresenter : IDisposable
    {
        private readonly IMainView _mainView;
        private readonly ILogic _logic;

        /// <summary>
        /// Связывает главное окно с игровой логикой и заполняет армию, баланс и статистику.
        /// </summary>
        /// <param name="mainView">Главное игровое окно, которое отображает армию, баланс и статистику.</param>
        /// <param name="logic">Фасад игровой модели для выполнения команд и получения уведомлений об изменениях.</param>
        public MainPresenter(IMainView mainView, ILogic logic)
        {
            _mainView = mainView;
            _logic = logic;

            _mainView.TickProgressRequest += OnTickProgressRequest;
            _mainView.SellRequest += OnSellRequest;
            _mainView.PrestigeRequest += OnPrestigeRequest;
            _logic.UpdateArmyE += UpdateArmy;
            _logic.MainStatsInfo += _mainView.ShowStats;
            _logic.GoldChanged += _mainView.ShowGold;
            _logic.WinGame += _mainView.OnWinGame;
            _logic.LoseGame += _mainView.OnGameOver;
        }
        private void UpdateArmy(IReadOnlyList<ArmyUnitDto> Dto)
        {
            _mainView.ShowArmy(Dto);
        }
        private void OnSellRequest(Guid unitId)
        {
            if (_logic.SellPlayerUnit(unitId)) _mainView.SellSuccess();
        }
        private void OnPrestigeRequest()
        {
            if (_logic.IsMaxPrestige)
            {
                _mainView.ShowError("You reached max prestige level.");
                return;
            }

            if (!_logic.CanPrestige)
            {
                _mainView.ShowError($"Income per tick: {_logic.GoldPerTick}. Required for prestige: {_logic.PrestigeIncomeRequirement}.");
                return;
            }

            if (!_mainView.ConfirmPrestige()) return;

            if (!_logic.Prestige()) _mainView.ShowError("Prestige is no longer available.");
        }
        private void OnTickProgressRequest()
        {
            double progress = 0;

            if (_logic.GoldPerTick > 0)
                progress = _logic.GetProgressFraction();

            _mainView.ShowTickProgress(progress);
        }
        /// <summary>
        /// Отписывает презентер от событий представления и игровой модели.
        /// </summary>
        public void Dispose()
        {
            _mainView.TickProgressRequest -= OnTickProgressRequest;
            _mainView.SellRequest -= OnSellRequest;
            _mainView.PrestigeRequest -= OnPrestigeRequest;
            _logic.WinGame -= _mainView.OnWinGame;
            _logic.MainStatsInfo -= _mainView.ShowStats;
            _logic.LoseGame -= _mainView.OnGameOver;
        }
    }
}
