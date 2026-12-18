using System;
using System.ComponentModel.DataAnnotations.Schema;
using Shared;

namespace Model
{
    internal class NameListAttribute : Attribute 
    {
        /// <summary>
        /// Возможные имена юнитов расы, помеченной этим атрибутом.
        /// </summary>
        public string[] Names { get; }
        /// <summary>
        /// Связывает расу со списком имён для генерации юнитов.
        /// </summary>
        /// <param name="names">Возможные имена юнитов этой расы.</param>
        public NameListAttribute(params string[] names) => Names = names;
    }
    internal class TierAttribute : Attribute
    {
        /// <summary>
        /// Числовая ступень расы, используемая при расчёте вероятности повышения уровня.
        /// </summary>
        public int Tier { get; }
        /// <summary>
        /// Задаёт ступень расы для расчёта вероятности повышения уровня юнита.
        /// </summary>
        /// <param name="tier">Числовая ступень расы для расчёта шанса повышения уровня.</param>
        public TierAttribute(int tier) => Tier = tier;
    }
    public enum Race
    {
        /// <summary>
        /// Раса людей с первой ступенью при расчёте шанса повышения уровня.
        /// </summary>
        [Tier(1)]
        [NameList("Крестьянин", "Пехотинец", "Рыцарь", "Ополченец", "Аристократ")]
        Человек,

        /// <summary>
        /// Раса эльфов со второй ступенью при расчёте шанса повышения уровня.
        /// </summary>
        [Tier(2)]
        [NameList("Альва", "Высший эльф", "Ночной эльф", "Ваньяр", "Нандор")]
        Эльф,

        /// <summary>
        /// Раса нежити с третьей ступенью при расчёте шанса повышения уровня.
        /// </summary>
        [Tier(3)]
        [NameList("Скелет", "Зомби", "Призрак", "Вампир", "Вурдалак")]
        Нежить,
        
        /// <summary>
        /// Раса небожителей с четвёртой ступенью при расчёте шанса повышения уровня.
        /// </summary>
        [Tier(4)]   
        [NameList("Ангел", "Серафим", "Архонт", "Архангел", "Вестник")]
        Небожитель,
        
        /// <summary>
        /// Раса демонов с пятой ступенью при расчёте шанса повышения уровня.
        /// </summary>
        [Tier(5)]
        [NameList("Дьявол", "Ифрит", "Жнец", "Истязатель", "Лорд Демон")]
        Демон
    }
    public enum Rank 
    {
        /// <summary>
        /// Ранг без дополнительного множителя дохода.
        /// </summary>
        Обычный,
        /// <summary>
        /// Ранг, увеличивающий доход юнита в полтора раза с округлением.
        /// </summary>
        Опытный,
        /// <summary>
        /// Ранг, удваивающий доход юнита.
        /// </summary>
        Ветеран
    }
    [Table("Entities")]
    public class Entity : IDomainObject
    {
        private int _level;
        private int _baseYield;

        /// <summary>
        /// Уникальный идентификатор сущности.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// Раса сущности
        /// </summary>
        public Race Race { get; set; }
        /// <summary>
        /// Ранг сущности
        /// </summary>
        public Rank Rank { get; set; }
        /// <summary>
        /// Имя сущности.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Цена покупки юнита.
        /// </summary>
        public int Price { get; set; }
        /// <summary>
        /// Сумма золота за продажу юнита, равная половине цены покупки с округлением вниз.
        /// </summary>
        [NotMapped]
        public int SalePrice => Price / 2;
        /// <summary>
        /// Признак принадлежности записи армии игрока. У записи каталога значение равно false.
        /// </summary>
        public bool IsPlayerUnit { get; set; } = false;
        /// <summary>
        /// Текущий уровень юнита (от 1 до 99).
        /// </summary>
        public int Level
        {
            get { return _level; }
            set
            {
                if (value < 1)
                {
                    _level = 1;
                }
                else if (value > 99)
                {
                    _level = 99;
                }
                else
                {
                    _level = value;
                }
            }
        }
        /// <summary>
        /// Базовый доход юнита за тик до применения модификаторов уровня и ранга.
        /// </summary>
        public int BaseYield
        {
            get => _baseYield;
            set => _baseYield = value < 0 ? 0 : value;
        }
        /// <summary>
        /// Доходность юнита с учетом уровня и ранга.
        /// </summary>
        [NotMapped]
        public int Yield
        {
            get
            {
                if (Level <= 0)
                    return 0;

                int impact = (int)Math.Round(_baseYield * (((Level - 1) * 2 / 100.0) + 1));

                if (Rank == Rank.Опытный)
                    impact = (int)Math.Round(impact * 1.5);
                else if (Rank == Rank.Ветеран)
                    impact = impact * 2;

                return impact;
            }
            set
            {
                _baseYield = value < 0 ? 0 : value;
            }
        }

        /// <summary>
        /// Создаёт юнита первого уровня с новым идентификатором.
        /// </summary>
        public Entity() { Id = Guid.NewGuid(); Level = 1; }
        /// <summary>
        /// Создаёт нового юнита с указанными характеристиками. Уровень устанавливается в 1.
        /// </summary>
        /// <param name="name">Имя юнита. Не может быть пустым.</param>
        /// <param name="race">Раса юнита.</param>
        /// <param name="rank">Ранг юнита.</param>
        /// <param name="baseYield">Базовый доход.</param>
        /// <param name="price">Цена. Должна быть не меньше 1.</param>
        public Entity(string name, Race race, Rank rank, int baseYield, int price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым");
            if (price < 1)
                throw new ArgumentException("Цена должна быть >= 1");

            Id = Guid.NewGuid();
            Name = name;
            Race = race;
            Rank = rank;
            Yield = baseYield;
            Price = price;
            Level = 1;
        }
        /// <summary>
        /// Создаёт копию существующего юнита с новым идентификатором.
        /// Используется при покупке, чтобы копия в армии не ссылалась на шаблон каталога.
        /// </summary>
        /// <param name="entity">Сущность Entity</param>
        public Entity(Entity entity)
        {
            Id = Guid.NewGuid();
            Name = entity.Name;
            Race = entity.Race;
            Rank = entity.Rank;
            Yield = entity.GetBaseYield();
            Price = entity.Price;
            Level = entity.Level;
        }

        /// <summary>
        /// Возвращает базовый доход юнита без учета модификаторов уровня и ранга.
        /// </summary>
        /// <returns>Базовое значение дохода.</returns>
        public int GetBaseYield() => _baseYield;

        /// <summary>
        /// Возвращает независимую копию юнита с новым id.
        /// Изменения копии не влияют на оригинал.
        /// </summary>
        /// <returns>Копия с характеристиками исходного юнита и новым идентификатором.</returns>
        public Entity Clone()
        {
            return new Entity(this);
        }
        /// <summary>
        /// Возвращает строку с краткой информацией о юните для отображения в консоли.
        /// </summary>
        /// <returns>Строка с информацией</returns>
        public string Info() { return $"{Enum.GetName(typeof(Race), Race)}: {Name}, Уровень: {Level}, Ранг: {Enum.GetName(typeof(Rank), Rank)}, Цена: {Price}"; }
    }
}