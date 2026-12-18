using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;
using Model;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Репозиторий Dapper для выполнения CRUD-операций над состоянием игры (<see cref="GameState"/>).
    /// </summary>
    public class DapperGameStateRepository : IRepository<GameState>
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="DapperGameStateRepository"/>.
        /// </summary>
        /// <param name="connection">Открытое подключение к базе данных.</param>
        /// <param name="transaction">Активная транзакция базы данных.</param>
        public DapperGameStateRepository(IDbConnection connection, IDbTransaction transaction)
        {
            this._connection = connection;
            this._transaction = transaction;
        }

        /// <summary>
        /// Выполняет SQL-скрипт в контексте текущей транзакции.
        /// </summary>
        /// <param name="script">Текст SQL-запроса.</param>
        private void UseScript(string script)
        {
            if (!string.IsNullOrEmpty(script))
            {
                _connection.Execute(script, transaction: _transaction);
            }
        }

        /// <summary>
        /// Добавляет запись состояния игры в базу данных.
        /// </summary>
        /// <param name="entity">Объект состояния игры для добавления.</param>
        public void Add(GameState entity)
        {
            string script = $"INSERT INTO GameStates (Id, Gold, PrestigeLevel, RandomUnitCost) VALUES ('{entity.Id}', {entity.Gold}, {entity.PrestigeLevel}, {entity.RandomUnitCost})";

            UseScript(script);
        }

        /// <summary>
        /// Удаляет запись состояния игры из базы данных по идентификатору.
        /// </summary>
        /// <param name="Id">Уникальный идентификатор состояния игры.</param>
        public void Delete(Guid Id)
        {
            string script = $"DELETE FROM GameStates WHERE Id = '{Id}'";

            UseScript(script);
        }

        /// <summary>
        /// Возвращает список всех записей состояний игры из базы данных.
        /// </summary>
        /// <returns>Коллекция объектов <see cref="GameState"/>.</returns>
        public IEnumerable<GameState> ReadAll()
        {
            string script = "SELECT * FROM GameStates";

            return _connection.Query<GameState>(script, transaction: _transaction).ToList();
        }

        /// <summary>
        /// Возвращает запись состояния игры по уникальному идентификатору.
        /// </summary>
        /// <param name="Id">Уникальный идентификатор состояния игры.</param>
        /// <returns>Найденный объект <see cref="GameState"/> или <c>null</c>.</returns>
        public GameState ReadById(Guid Id)
        {
            string script = $"SELECT * FROM GameStates WHERE Id = '{Id}'";

            return _connection.Query<GameState>(script, transaction: _transaction).FirstOrDefault();
        }

        /// <summary>
        /// Обновляет параметры записи состояния игры в базе данных.
        /// </summary>
        /// <param name="entity">Объект состояния игры с обновленными данными.</param>
        public void Update(GameState entity)
        {
            string script = $"UPDATE GameStates SET Gold = {entity.Gold}, PrestigeLevel = {entity.PrestigeLevel}, RandomUnitCost = {entity.RandomUnitCost} WHERE Id = '{entity.Id}'";

            UseScript(script);
        }
    }
}