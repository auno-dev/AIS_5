using System;
using System.ComponentModel;

namespace Shared.DTO
{
    public class ArmyUnitDto : DtoBase
    {
        /// <summary>
        /// Уникальный идентификатор юнита.
        /// </summary>
        public Guid Id { get; }
        /// <summary>
        /// Имя юнита для отображения игроку.
        /// </summary>
        private string _name;
        /// <summary>
        /// Имя юнита, отображаемое в составе армии.
        /// </summary>
        public string Name { get => _name; private set => SetProperty(ref _name, value); }
        /// <summary>
        /// Название расы юнита.
        /// </summary>
        private string _race;
        /// <summary>
        /// Название расы юнита.
        /// </summary>
        public string Race { get => _race; private set => SetProperty(ref _race, value); }
        /// <summary>
        /// Название ранга юнита.
        /// </summary>
        private string _rank;
        /// <summary>
        /// Название ранга юнита.
        /// </summary>
        public string Rank { get => _rank; private set => SetProperty(ref _rank, value); }
        /// <summary>
        /// Текущий уровень юнита.
        /// </summary>
        private int _level;
        /// <summary>
        /// Текущий уровень юнита.
        /// </summary>
        public int Level { get => _level; private set => SetProperty(ref _level, value); }
        /// <summary>
        /// Доход юнита за тик с учётом его уровня и ранга, до применения престижа.
        /// </summary>
        private int _yield;
        /// <summary>
        /// Доход юнита за игровой тик с учётом уровня и ранга, без множителя престижа.
        /// </summary>
        public int Yield { get => _yield; private set => SetProperty(ref _yield, value); }
        /// <summary>
        /// Цена покупки юнита в золотых.
        /// </summary>
        private int _price;
        /// <summary>
        /// Цена покупки юнита в золотых.
        /// </summary>
        public int Price { get => _price; private set => SetProperty(ref _price, value); }
        /// <summary>
        /// Сумма золота за продажу юнита, равная половине цены покупки с округлением вниз.
        /// </summary>
        private int _salePrice;
        /// <summary>
        /// Количество золота, получаемое при продаже юнита.
        /// </summary>
        public int SalePrice { get => _salePrice; private set => SetProperty(ref _salePrice, value); }

        /// <summary>
        /// Сохраняет характеристики купленного юнита для отображения в составе армии.
        /// </summary>
        /// <param name="id">Идентификатор купленного юнита в армии игрока.</param>
        /// <param name="name">Имя юнита.</param>
        /// <param name="race">Название расы юнита.</param>
        /// <param name="rank">Название ранга юнита.</param>
        /// <param name="level">Текущий уровень юнита.</param>
        /// <param name="yieldValue">Доход юнита за тик с учётом его уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        /// <param name="salePrice">Количество золота, которое игрок получит при продаже юнита.</param>
        public ArmyUnitDto(Guid id, string name, string race, string rank, int level, int yieldValue, int price, int salePrice)
        {
            Id = id;
            Name = name;
            Race = race;
            Rank = rank;
            Level = level;
            Yield = yieldValue;
            Price = price;
            SalePrice = salePrice;
        }

        /// <summary>
        /// Обновляет характеристики текущего юнита данными из переданного DTO и уведомляет об изменениях свойств.
        /// </summary>
        public void UpdateFrom(ArmyUnitDto source)
        {
            Name = source.Name;
            Race = source.Race;
            Rank = source.Rank;
            Level = source.Level;
            Yield = source.Yield;
            Price = source.Price;
            SalePrice = source.SalePrice;
        }
    }
}
