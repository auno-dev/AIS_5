using Model;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Фабрика для создания экземпляров единицы работы <see cref="EntityUnitOfWork{TEntity, TGameState}"/> с использованием Entity Framework.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности юнита.</typeparam>
    /// <typeparam name="TGameState">Тип состояния игры.</typeparam>
    public class EntityUnitOfWorkCreate<TEntity, TGameState> : IUnitOfWorkCreate<Entity, GameState>
    {
        /// <summary>
        /// Создает новый экземпляр единицы работы Entity Framework.
        /// </summary>
        /// <returns>Новый объект <see cref="IUnitOfWork{Entity, GameState}"/>.</returns>
        public IUnitOfWork<Entity, GameState> Create()
        {
            return new EntityUnitOfWork<TEntity, TGameState>();
        }
    }
}