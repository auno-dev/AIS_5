using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;
using Model.Interfaces;
using Shared.DTO;

namespace ViewModel
{
    public sealed class MainViewModel : ViewModel
    {
        private readonly ILogic logic;
        private readonly DispatcherTimer timer;
        private List<ArmyUnitDto> army = new List<ArmyUnitDto>();
        private ArmyUnitDto selectedUnit;
        private long gold;
        private double tickProgress;
        private string sortBy = "No Sort";
        private string groupBy = "No Group";
        private bool descending;

        /// <summary>
        /// Список DTO юнитов армии, предназначенный для привязки к таблице главного окна.
        /// </summary>
        public BindingList<ArmyUnitDto> Units { get; } = new BindingList<ArmyUnitDto>();
        /// <summary>
        /// Представление списка юнитов армии, поддерживающее группировку данных.
        /// </summary>
        public ICollectionView UnitsView { get; }
        /// <summary>
        /// DTO с текущими показателями доходности армии и престижа игрока.
        /// </summary>
        public MainStatsDto Stats { get; } = new MainStatsDto(0, 0, 1);

        /// <summary>
        /// Текущий запас золота игрока, отображаемый в главном окне.
        /// </summary>
        public long Gold
        {
            get => gold;
            private set => SetProperty(ref gold, value);
        }

        /// <summary>
        /// Доля прошедшего игрового тика в диапазоне от 0 до 1.
        /// </summary>
        public double TickProgress
        {
            get => tickProgress;
            private set => SetProperty(ref tickProgress, value);
        }

        /// <summary>
        /// Выбранный юнит армии; изменение выбора обновляет доступность команды продажи.
        /// </summary>
        public ArmyUnitDto SelectedUnit
        {
            get => selectedUnit;
            set
            {
                SetProperty(ref selectedUnit, value);
                SellCommand?.RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Доступные варианты сортировки юнитов армии.
        /// </summary>
        public string[] SortOptions { get; } = new[] { "No Sort", "Name", "Level", "Yield", "Price" };
        /// <summary>
        /// Доступные варианты группировки юнитов армии.
        /// </summary>
        public string[] GroupOptions { get; } = new[] { "No Group", "Race", "Rank" };

        /// <summary>
        /// Выбранный критерий сортировки армии; при его изменении обновляется отображаемый список.
        /// </summary>
        public string SortBy
        {
            get => sortBy;
            set
            {
                if (sortBy == value) return;
                SetProperty(ref sortBy, value);
                ShowArmy();
            }
        }

        /// <summary>
        /// Признак сортировки юнитов армии по убыванию.
        /// </summary>
        public bool Descending
        {
            get => descending;
            set
            {
                if (descending == value) return;
                SetProperty(ref descending, value);
                ShowArmy();
            }
        }

        /// <summary>
        /// Выбранный критерий группировки юнитов армии.
        /// </summary>
        public string GroupBy
        {
            get => groupBy;
            set
            {
                if (groupBy == value) return;
                SetProperty(ref groupBy, value);

                var selected = SelectedUnit;
                UnitsView.GroupDescriptions.Clear();
                if (value == "Race")
                    UnitsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ArmyUnitDto.Race)));
                else if (value == "Rank")
                    UnitsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ArmyUnitDto.Rank)));
                SelectedUnit = selected;
            }
        }

        /// <summary>
        /// Команда продажи выбранного юнита армии.
        /// </summary>
        public RelayCommand SellCommand { get; }
        /// <summary>
        /// Команда отправки запроса на открытие окна магазина.
        /// </summary>
        public RelayCommand ShopCommand { get; }
        /// <summary>
        /// Команда повышения престижа игрока при соблюдении условий и получении подтверждения.
        /// </summary>
        public RelayCommand PrestigeCommand { get; }
        /// <summary>
        /// Возникает при запросе пользователя на открытие окна магазина.
        /// </summary>
        public event Action ShopRequested;
        /// <summary>
        /// Запрашивает подтверждение действия у пользователя и возвращает результат его выбора.
        /// </summary>
        public event Func<string, bool> ConfirmRequested;
        /// <summary>
        /// Возникает при победе или поражении игрока и передаёт сообщение о завершении игры.
        /// </summary>
        public event Action<string> GameFinished;

        /// <summary>
        /// Создаёт ViewModel главного окна, настраивает представление списка армии, таймер отображения прогресса и команды.
        /// </summary>
        public MainViewModel(ILogic logic)
        {
            this.logic = logic;
            UnitsView = CollectionViewSource.GetDefaultView(Units);
            timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            timer.Tick += (sender, e) => TickProgress = logic.GoldPerTick > 0 ? logic.GetProgressFraction() : 0;

            SellCommand = new RelayCommand(() => Run(Sell), () => SelectedUnit != null);
            ShopCommand = new RelayCommand(() => Run(() => ShopRequested?.Invoke()));
            PrestigeCommand = new RelayCommand(() => Run(Prestige));
        }

        /// <summary>
        /// Подписывается на события модели, загружает начальные данные армии и статистики, запускает таймер и сообщает о готовности ViewModel.
        /// </summary>
        public override void Initialize(Action<ViewModel> callback)
        {
            logic.UpdateArmyE += OnArmy;
            logic.MainStatsInfo += OnStats;
            logic.GoldChanged += OnGoldChanged;
            logic.WinGame += OnWin;
            logic.LoseGame += OnLose;

            Gold = logic.Gold;
            UpdateArmy(logic.GetPlayerUnits());
            Stats.UpdateFrom(new MainStatsDto(logic.GetTotalYield(), logic.PrestigeLevel, logic.IncomeMultiplier));
            timer.Start();
            callback(this);
        }

        private void OnArmy(IReadOnlyList<ArmyUnitDto> rows)
        {
            OnUi(() => Run(() => UpdateArmy(rows)));
        }

        private void UpdateArmy(IReadOnlyList<ArmyUnitDto> rows)
        {
            army = DtoList.Synchronize(army, rows, x => x.Id, (current, source) => current.UpdateFrom(source));
            ShowArmy();
        }

        private void ShowArmy()
        {
            var selected = SelectedUnit;
            IEnumerable<ArmyUnitDto> rows = army;
            switch (SortBy)
            {
                case "Name": rows = rows.OrderBy(x => x.Name); break;
                case "Level": rows = rows.OrderBy(x => x.Level); break;
                case "Yield": rows = rows.OrderBy(x => x.Yield); break;
                case "Price": rows = rows.OrderBy(x => x.Price); break;
            }
            if (Descending && SortBy != "No Sort") rows = rows.Reverse();

            DtoList.ReplaceRows(Units, rows.ToList());
            if (GroupBy != "No Group") UnitsView.Refresh();
            SelectedUnit = selected != null && Units.Contains(selected) ? selected : null;
        }

        private void OnGoldChanged(long value) => OnUi(() => Gold = value);
        private void OnStats(MainStatsDto stats) => OnUi(() => Stats.UpdateFrom(stats));
        private void OnWin() => OnUi(() => GameFinished?.Invoke("Win! You Got 250 Units!"));
        private void OnLose() => OnUi(() => GameFinished?.Invoke("Lose! Game Over"));

        private void Sell()
        {
            if (SelectedUnit == null) return;
            Status = logic.SellPlayerUnit(SelectedUnit.Id) ? "Unit Sold." : "Unit not found.";
        }

        private void Prestige()
        {
            if (logic.IsMaxPrestige)
            {
                Status = "Max prestige reached.";
                MessageBox.Show(Status, "Prestige", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!logic.CanPrestige)
            {
                Status = $"Income per tick: {logic.GoldPerTick}. Required: {logic.PrestigeIncomeRequirement}.";
                MessageBox.Show(Status, "Prestige", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (ConfirmRequested?.Invoke("Prestige will reset the army and catalog. Continue?") != true) return;
            Status = logic.Prestige() ? "Prestige level increased." : "Prestige not available.";
        }

        /// <summary>
        /// Останавливает таймер отображения прогресса, отписывается от событий модели и освобождает ViewModel.
        /// </summary>
        public override void Dispose()
        {
            timer.Stop();
            logic.UpdateArmyE -= OnArmy;
            logic.MainStatsInfo -= OnStats;
            logic.GoldChanged -= OnGoldChanged;
            logic.WinGame -= OnWin;
            logic.LoseGame -= OnLose;
            base.Dispose();
        }
    }
}
