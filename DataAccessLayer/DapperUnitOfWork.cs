using System.Data;
using System.Data.SqlClient;
using Model;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализация паттерна Unit of Work с использованием подключения ADO.NET и транзакции Dapper.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности юнитов.</typeparam>
    /// <typeparam name="TGameState">Тип состояния игры.</typeparam>
    public class DapperUnitOfWork<TEntity, TGameState> : IUnitOfWork<Entity, GameState>
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        /// <summary>
        /// Получает репозиторий сущностей юнитов.
        /// </summary>
        public IRepository<Entity> Entities { get; private set; }

        /// <summary>
        /// Получает репозиторий состояний игры.
        /// </summary>
        public IRepository<GameState> GameStates { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="DapperUnitOfWork{TEntity, TGameState}"/>, открывает подключение и начинает транзакцию.
        /// </summary>
        /// <param name="connectionString">Строка подключения к базе данных.</param>
        public DapperUnitOfWork(string connectionString)
        {
            _connection = new SqlConnection(connectionString);

            try
            {
                _connection.Open();
                _transaction = _connection.BeginTransaction();

                Entities = new DapperEntityRepository(_connection, _transaction);
                GameStates = new DapperGameStateRepository(_connection, _transaction);
            }
            catch
            {
                _connection.Dispose();
                throw;
            }
        }

        /// <summary>
        /// Фиксирует (коммитит) текущую транзакцию базы данных.
        /// </summary>
        public void Save()
        {
            _transaction.Commit();
        }

        /// <summary>
        /// Освобождает ресурсы транзакции и подключения к базе данных.
        /// </summary>
        public void Dispose()
        {
            try
            {
                _transaction.Dispose();
            }
            finally
            {
                _connection.Dispose();
            }
        }
    }
}