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
    /// Репозиторий Dapper для выполнения CRUD-операций над сущностями юнитов (<see cref="Entity"/>).
    /// </summary>
    public class DapperEntityRepository : IRepository<Entity>
    {
        private readonly IDbConnection _connection;
        private readonly IDbTransaction _transaction;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="DapperEntityRepository"/>.
        /// </summary>
        /// <param name="connection">Открытое подключение к базе данных.</param>
        /// <param name="transaction">Активная транзакция базы данных.</param>
        public DapperEntityRepository(IDbConnection connection, IDbTransaction transaction)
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
        /// Добавляет новую сущность юнита в базу данных.
        /// </summary>
        /// <param name="entity">Объект юнита для добавления.</param>
        public void Add(Entity entity)
        {
            string script = $"INSERT INTO Entities (Id, Name, Race, Rank, Price, Level, BaseYield, IsPlayerUnit) VALUES ('{entity.Id}', N'{entity.Name}', {(int)entity.Race}, {(int)entity.Rank}, {entity.Price}, {entity.Level}, {entity.BaseYield}, {(entity.IsPlayerUnit ? 1 : 0)})";

            UseScript(script);
        }

        /// <summary>
        /// Удаляет сущность юнита из базы данных по уникальному идентификатору.
        /// </summary>
        /// <param name="Id">Уникальный идентификатор юнита.</param>
        public void Delete(Guid Id)
        {
            string script = $"DELETE FROM Entities WHERE Id = '{Id}'";

            UseScript(script);
        }

        /// <summary>
        /// Возвращает полный список всех юнитов из базы данных.
        /// </summary>
        /// <returns>Коллекция сущностей <see cref="Entity"/>.</returns>
        public IEnumerable<Entity> ReadAll()
        {
            string script = "SELECT * FROM Entities";

            return _connection.Query<Entity>(script, transaction: _transaction).ToList();
        }

        /// <summary>
        /// Возвращает сущность юнита по уникальному идентификатору.
        /// </summary>
        /// <param name="Id">Уникальный идентификатор юнита.</param>
        /// <returns>Найденный объект <see cref="Entity"/> или <c>null</c>.</returns>
        public Entity ReadById(Guid Id)
        {
            string script = $"SELECT * FROM Entities WHERE Id = '{Id}'";

            return _connection.Query<Entity>(script, transaction: _transaction).FirstOrDefault();
        }

        /// <summary>
        /// Обновляет данные существующей сущности юнита в базе данных.
        /// </summary>
        /// <param name="entity">Объект юнита с обновленными данными.</param>
        public void Update(Entity entity)
        {
            string script = $"UPDATE Entities SET Name = N'{entity.Name}', Race = {(int)entity.Race}, Rank = {(int)entity.Rank}, Price = {entity.Price}, Level = {entity.Level}, BaseYield = {entity.BaseYield}, IsPlayerUnit = {(entity.IsPlayerUnit ? 1 : 0)} WHERE Id = '{entity.Id}'";

            UseScript(script);
        }
    }
}