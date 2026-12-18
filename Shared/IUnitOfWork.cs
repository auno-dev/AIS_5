using System;

namespace Shared
{
    /// <summary>
    /// Единица работы с базой данных: репозитории и сохранение изменений.
    /// </summary>
    /// <typeparam name="TEntity">Тип объекта доменной модели</typeparam>
    /// <typeparam name="TGameState">Тип состояния игры</typeparam>
    public interface IUnitOfWork<TEntity, TGameState> : IDisposable where TEntity : class, IDomainObject, new() where TGameState : class, IDomainObject, new()
    {
        /// <summary>
        /// Объект репозитория для работы с объектами доменной модели.
        /// </summary>
        IRepository<TEntity> Entities { get; }
        /// <summary>
        /// Объект репозитория для работы с состоянием игры.
        /// </summary>
        IRepository<TGameState> GameStates { get; }
        /// <summary>
        /// Сохраняет изменения в базе данных.
        /// </summary>
        void Save();
    }

}
