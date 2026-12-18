using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Services
{
    /// <summary>
    /// Работа с каталогом юнитов: добавление, удаление, редактирование и получение списка.
    /// </summary>
    public interface IUnitCatalog
    {
        /// <summary>
        /// Список юнитов
        /// </summary>
        IReadOnlyList<Entity> Units { get; }
        /// <summary>
        /// Добавляет юнит в каталог. Если юнит с таким же Id уже существует, то обновляет его.
        /// </summary>
        /// <param name="entity">Сущность юнита</param>
        void AddUnit(Entity entity);
        /// <summary>
        /// Добавляет случайного юнита в каталог.
        /// </summary>
        /// <param name="race">Раса юнита</param>
        /// <returns>true, если юнит успешно добавлен, иначе false</returns>
        bool AddUnitRandomized(Race race);
        /// <summary>
        /// Обновляет свойства юнита в соответствии со входящим экземпляром.
        /// </summary>
        /// <param name="updated">Экземпляр юнита</param>
        /// <returns>true, если юнит успешно изменен, иначе false</returns>
        bool UpdateUnit(Entity updated);
        /// <summary>
        /// Удаляет юнита из каталога.
        /// </summary>
        /// <param name="id">ID юнита для удаления</param>
        void RemoveUnit(Guid id);
        /// <summary>
        /// Получает юнита по ID. Если юнит не найден, возвращает null.
        /// </summary>
        /// <param name="id">ID юнита</param>
        /// <returns>Экземпляр юнита или null</returns>
        Entity GetUnitById(Guid id);
        /// <summary>
        /// Очищает каталог юнитов.
        /// </summary>
        void Clear();
    }
}
