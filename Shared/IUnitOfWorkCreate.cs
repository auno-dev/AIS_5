namespace Shared
{
    /// <summary>
    /// Фабрика экземпляров единиц работы.
    /// </summary>
    /// <typeparam name="TEntity">Тип объекта доменной модели</typeparam>
    /// <typeparam name="TGameState">Тип состояния игры</typeparam>
    public interface IUnitOfWorkCreate<TEntity, TGameState> where TEntity : class, IDomainObject, new() where TGameState : class, IDomainObject, new()
    {
        /// <summary>
        /// Создаёт новый экземпляр единицы работы с базой данных, содержащий репозитории и методы сохранения изменений.
        /// </summary>
        /// <returns>Новый экземпляр единицы работы</returns>
        IUnitOfWork<TEntity, TGameState> Create();
    }
}
