using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>
    /// Методы для работы с репозиторием объектов доменной модели.
    /// </summary>
    /// <typeparam name="T">Тип объекта доменной модели</typeparam>
    public interface IRepository<T> where T : class, IDomainObject, new()
    {
        /// <summary>
        /// Добавление нового объекта доменной модели в репозиторий.
        /// </summary>
        /// <param name="entity">Сущность доменной модели</param>
        void Add(T entity);
        /// <summary>
        /// Удаление объекта доменной модели из репозитория.
        /// </summary>
        /// <param name="Id">Уникальный идентификатор сущности</param>
        void Delete(Guid Id);
        /// <summary>
        /// Получение всех объектов доменной модели из репозитория.
        /// </summary>
        /// <returns>Перечисление объектов доменной модели</returns>
        IEnumerable<T> ReadAll();
        /// <summary>
        /// Получение сущности по ID
        /// </summary>
        /// <param name="Id">Уникальный идентификатор сущности</param>
        /// <returns>Сущность доменной модели</returns>
        T ReadById(Guid Id);
        /// <summary>
        /// Обновление объекта доменной модели в репозитории. Если объект с таким же Id не найден, то добавляет его.
        /// </summary>
        /// <param name="entity">Сущность доменной модели</param>
        void Update(T entity);
    }
}
