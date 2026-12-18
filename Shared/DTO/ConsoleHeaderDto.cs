using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTO
{
    public class ConsoleHeaderDto
    {
        /// <summary>
        /// Текущий запас золота игрока.
        /// </summary>
        public long Gold { get; }
        /// <summary>
        /// Количество золота, начисляемое за один игровой тик с учётом престижа.
        /// </summary>
        public int GoldPerTick { get; }
        /// <summary>
        /// Текущая стоимость добавления случайного юнита в каталог, в золотых.
        /// </summary>
        public int RandomUnitCost { get; }

        /// <summary>
        /// Сохраняет баланс, доход за тик и стоимость генерации для заголовка консоли.
        /// </summary>
        /// <param name="gold">Текущий запас золота игрока.</param>
        /// <param name="goldPerTick">Доход игрока за один тик с учётом престижа.</param>
        /// <param name="randomUnitCost">Текущая стоимость добавления случайного юнита, в золотых.</param>
        public ConsoleHeaderDto(long gold, int goldPerTick, int randomUnitCost)
        {
            Gold = gold;
            GoldPerTick = goldPerTick;
            RandomUnitCost = randomUnitCost;
        }
    }
}
