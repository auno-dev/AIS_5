using System;

namespace Shared
{
    public class ShopUnitDto : DtoBase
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
        /// Имя юнита, отображаемое в каталоге магазина.
        /// </summary>
        public string Name { get => _name; private set => SetProperty(ref _name, value); }
        /// <summary>
        /// Название расы юнита.
        /// </summary>
        private string _race;
        /// <summary>
        /// Название расы юнита каталога.
        /// </summary>
        public string Race { get => _race; private set => SetProperty(ref _race, value); }
        /// <summary>
        /// Название ранга юнита.
        /// </summary>
        private string _rank;
        /// <summary>
        /// Название ранга юнита каталога.
        /// </summary>
        public string Rank { get => _rank; private set => SetProperty(ref _rank, value); }
        /// <summary>
        /// Текущий уровень юнита.
        /// </summary>
        private int _level;
        /// <summary>
        /// Текущий уровень юнита каталога.
        /// </summary>
        public int Level { get => _level; private set => SetProperty(ref _level, value); }
        /// <summary>
        /// Базовый доход юнита за тик до применения модификаторов уровня и ранга.
        /// </summary>
        private int _baseYield;
        /// <summary>
        /// Базовый доход юнита за тик до применения модификаторов уровня и ранга.
        /// </summary>
        public int BaseYield { get => _baseYield; private set => SetProperty(ref _baseYield, value); }
        /// <summary>
        /// Доход юнита за тик с учётом его уровня и ранга, до применения престижа.
        /// </summary>
        private int _yield;
        /// <summary>
        /// Рассчитанный доход юнита за тик с учётом уровня и ранга, без множителя престижа.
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
        /// Признак того, что в армии уже есть юнит с таким именем.
        /// </summary>
        private bool _isOwned;
        /// <summary>
        /// Признак того, что юнит с таким именем уже входит в армию игрока.
        /// </summary>
        public bool IsOwned { get => _isOwned; private set => SetProperty(ref _isOwned, value); }

        /// <summary>
        /// Сохраняет характеристики юнита каталога и признак его наличия в армии игрока.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <param name="name">Имя юнита.</param>
        /// <param name="race">Название расы юнита.</param>
        /// <param name="rank">Название ранга юнита.</param>
        /// <param name="level">Текущий уровень юнита.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="calculatedYield">Рассчитанный доход юнита за тик с учётом его уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        /// <param name="isOwned">Признак наличия юнита с таким именем в армии игрока.</param>
        public ShopUnitDto(Guid id, string name, string race, string rank, int level, int baseYield, int calculatedYield, int price, bool isOwned)
        {
            Id = id;
            Name = name;
            Race = race;
            Rank = rank;
            Level = level;
            BaseYield = baseYield;
            Yield = calculatedYield;
            Price = price;
            IsOwned = isOwned;
        }
        /// <summary>
        /// Обновляет характеристики юнита каталога и признак его наличия в армии данными из переданного DTO.
        /// </summary>
        public void UpdateFrom(ShopUnitDto source)
        {
            Name = source.Name;
            Race = source.Race;
            Rank = source.Rank;
            Level = source.Level;
            BaseYield = source.BaseYield;
            Yield = source.Yield;
            Price = source.Price;
            IsOwned = source.IsOwned;
        }
    }
}
