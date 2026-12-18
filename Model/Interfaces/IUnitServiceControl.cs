using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Interfaces
{
    /// <summary>
    /// Работа с юнитами: добавление, удаление и редактирование юнитов в каталоге и армии игрока. 
    /// </summary>
    public interface IUnitServiceControl
    {
        /// <summary>
        /// Добавляет нового юнита в общий каталог.
        /// </summary>
        /// <param name="name">Имя юнита.</param>
        /// <param name="race">Раса юнита.</param>
        /// <param name="rank">Ранг юнита.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        void AddUnitToCatalog(string name, Race race, Rank rank, int baseYield, int price);

        /// <summary>
        /// Удаляет юнита из армии игрока.
        /// </summary>
        /// <param name="id">Идентификатор купленного юнита в армии игрока.</param>
        /// <returns>true, если юнит найден в армии и удалён, иначе false.</returns>
        bool RemovePlayerUnit(Guid id);

        /// <summary>
        /// Удаляет юнита из каталога.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <returns>true, если запись каталога найдена и удалена, иначе false.</returns>
        bool RemoveCatalogUnit(Guid id);

        /// <summary>
        /// Редактирует характеристики юнита в каталоге.
        /// </summary>
        /// <param name="id">Идентификатор юнита в каталоге магазина.</param>
        /// <param name="baseYield">Базовый доход юнита до применения модификаторов уровня и ранга.</param>
        /// <param name="price">Цена покупки юнита в золотых.</param>
        /// <returns>true, если изменения сохранены для выбранной записи каталога, иначе false.</returns>
        bool EditCatalogUnit(Guid id, int baseYield, int price);
    }
}
