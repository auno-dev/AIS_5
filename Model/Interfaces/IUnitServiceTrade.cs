using Model.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Работа с юнитами: покупка и продажа
    /// </summary>
    public interface IUnitServiceTrade
    {
        /// <summary>
        /// Покупает юнита из каталога, если хватает золота.
        /// </summary>
        /// <param name="unitId">Идентификатор юнита в каталоге магазина.</param>
        /// <returns>Результат покупки с указанием успеха, нехватки золота, повторной покупки или отсутствия юнита.</returns>
        BuyResult BuyUnit(Guid unitId);

        /// <summary>
        /// Продаёт юнита из армии за половину цены.
        /// </summary>
        /// <param name="unitId">Идентификатор купленного юнита в армии игрока.</param>
        /// <returns>false, если юнит не найден.</returns>
        bool SellPlayerUnit(Guid unitId);

        /// <summary>
        /// Добавляет случайного юнита в каталог за золото.
        /// </summary>
        /// <param name="race">Раса юнита.</param>
        /// <returns>Результат генерации с указанием успеха, нехватки золота или исчерпания доступных имён.</returns>
        AddRandomResult AddRandomUnitToCatalog(Race race);
    }
}
