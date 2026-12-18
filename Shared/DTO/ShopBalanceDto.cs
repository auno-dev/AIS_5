using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ShopBalanceDto : DtoBase
    {
        /// <summary>
        /// Текущий запас золота игрока.
        /// </summary>
        private long _gold;
        /// <summary>
        /// Текущее количество золота игрока.
        /// </summary>
        public long Gold { get => _gold; private set => SetProperty(ref _gold, value); }
        /// <summary>
        /// Текущая стоимость добавления случайного юнита в каталог, в золотых.
        /// </summary>
        private int _randomUnitCost;
        /// <summary>
        /// Текущая стоимость добавления случайного юнита в каталог.
        /// </summary>
        public int RandomUnitCost { get => _randomUnitCost; private set => SetProperty(ref _randomUnitCost, value); }

        /// <summary>
        /// Сохраняет баланс игрока и стоимость генерации для отображения в магазине.
        /// </summary>
        /// <param name="gold">Текущий запас золота игрока.</param>
        /// <param name="randomUnitCost">Текущая стоимость добавления случайного юнита, в золотых.</param>
        public ShopBalanceDto(long gold, int randomUnitCost) 
        {
            Gold = gold;
            RandomUnitCost = randomUnitCost;
        }
        /// <summary>
        /// Обновляет баланс игрока и стоимость добавления случайного юнита данными из переданного DTO.
        /// </summary>
        public void UpdateFrom(ShopBalanceDto source)
        {
            Gold = source.Gold;
            RandomUnitCost = source.RandomUnitCost;
        }
    }
}
