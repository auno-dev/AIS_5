using System;
using System.ComponentModel.DataAnnotations.Schema;
using Shared;

namespace Model
{
    [Table("GameStates")]
    public class GameState : IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор сохранённого состояния игры.
        /// </summary>
        public Guid Id { get; private set; }
        /// <summary>
        /// Текущий запас золота игрока.
        /// </summary>
        public long Gold { get; set; }

        /// <summary>
        /// Текущий уровень престижа игрока.
        /// </summary>
        public int PrestigeLevel { get; set; }

        /// <summary>
        /// Текущая стоимость добавления случайного юнита в каталог, в золотых.
        /// </summary>
        public int RandomUnitCost { get; set; }

        /// <summary>
        /// Создаёт начальное состояние с новым идентификатором, 500 золотыми, нулевым престижем и стоимостью генерации 200 золотых.
        /// </summary>
        public GameState() 
        {
            Id = Guid.NewGuid();
            Gold = 500;
            PrestigeLevel = 0;
            RandomUnitCost = 200;
        }
    }
}
