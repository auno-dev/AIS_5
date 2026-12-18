using Model;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Фабрика для создания экземпляров единицы работы <see cref="DapperUnitOfWork{TEntity, TGameState}"/> с использованием ORM Dapper.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности игрока или объекта каталога.</typeparam>
    /// <typeparam name="TGameState">Тип состояния игры.</typeparam>
    public class DapperUnitOfWorkCreate<TEntity, TGameState> : IUnitOfWorkCreate<Entity, GameState>
    {
        private readonly string connectionString;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="DapperUnitOfWorkCreate{TEntity, TGameState}"/>.
        /// </summary>
        /// <param name="connectionString">Строка подключения к базе данных SQL Server.</param>
        public DapperUnitOfWorkCreate(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// Создает новый экземпляр единицы работы Dapper.
        /// </summary>
        /// <returns>Новый объект <see cref="IUnitOfWork{Entity, GameState}"/>.</returns>
        public IUnitOfWork<Entity, GameState> Create()
        {
            return new DapperUnitOfWork<Entity, GameState>(connectionString);
        }
    }
}
