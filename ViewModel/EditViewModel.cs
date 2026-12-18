using Model.Interfaces;
using Shared;
using System;
using System.Net.NetworkInformation;

namespace ViewModel
{
    public sealed class EditViewModel : ViewModel
    {
        private readonly ILogic logic;
        private string yieldText, priceText;
        private readonly EditUnitDto changes;
        /// <summary>
        /// Имя юнита, выбранного для редактирования.
        /// </summary>
        public string UnitName { get; }
        /// <summary>
        /// Текстовое значение базового дохода, введённое пользователем.
        /// </summary>
        public string YieldText { get => yieldText; set => SetProperty(ref yieldText, value); }
        /// <summary>
        /// Текстовое значение цены, введённое пользователем.
        /// </summary>
        public string PriceText { get => priceText; set => SetProperty(ref priceText, value); }
        /// <summary>
        /// Команда проверки и сохранения изменений характеристик юнита.
        /// </summary>
        public RelayCommand ApplyCommand { get; }

        /// <summary>
        /// Создаёт ViewModel редактирования, заполняет поля данными выбранного юнита и инициализирует команду применения изменений.
        /// </summary>
        public EditViewModel(ILogic logic, ShopUnitDto unit)
        {
            this.logic = logic;
            UnitName = unit.Name;
            changes = new EditUnitDto(unit.Id, unit.BaseYield, unit.Price);
            YieldText = changes.BaseYield.ToString();
            PriceText = changes.Price.ToString();
            ApplyCommand = new RelayCommand(() => Run(Apply));
        }

        /// <summary>
        /// Уведомляет через метод обратного вызова о готовности ViewModel редактирования.
        /// </summary>
        public override void Initialize(Action<ViewModel> callback) => callback(this);
        private void Apply()
        {
            if (!int.TryParse(YieldText, out int income) || income < 0 || !int.TryParse(PriceText, out int price) || price < 1)
            {
                Status = "Yield must be a whole number ≥ 0, price — a whole number ≥ 1.";
                return;
            }

            changes.BaseYield = income;
            changes.Price = price;
            if (logic.EditCatalogUnit(changes.Id, changes.BaseYield, changes.Price))
            {
                Close();
            }
            else
            {
                Status = "Failed to edit unit: record not found.";
            }
        }
    }
}
