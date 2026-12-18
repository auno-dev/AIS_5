using System;
using System.Collections.Generic;
using System.Linq;
using Shared;

namespace DataAccessLayer
{
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject, new()
    {
        private readonly DataContext _context;
        /// <summary>
        /// Конструктор объекта репозитория
        /// </summary>
        /// <param name="context">DataContext для работы с базой данных</param>
        public EntityRepository(DataContext context) 
        {
            this._context = context;
        }
        /// <summary>
        /// Добавляет сущность в репозиторий.
        /// </summary>
        /// <param name="Entity">Сущность для добавления</param>
        public void Add(T Entity) 
        {
            _context.Set<T>().Add(Entity);  
        }
        /// <summary>
        /// Удаляет сущность из репозитория по её идентификатору.
        /// </summary>
        /// <param name="Id">Идентификатор сущности для удаления</param>
        public void Delete(Guid Id) 
        {
            T entity = ReadById(Id);

            if (entity == null) return;

            _context.Set<T>().Remove(entity);
        }
        /// <summary>
        /// Получает все сущности из репозитория.
        /// </summary>
        /// <returns>Список сущностей</returns>
        public IEnumerable<T> ReadAll() 
        {
            return _context.Set<T>().ToList();
        }
        /// <summary>
        /// Получает сущность по её идентификатору.
        /// </summary>
        /// <param name="Id">Идентификатор сущности</param>
        /// <returns>Сущность</returns>
        public T ReadById(Guid Id) 
        {
            return _context.Set<T>().Find(Id);
        }
        /// <summary>
        /// Обновляет сущности в DataContext. Если сущность с указанным идентификатором не найдена, метод не выполняет никаких действий.
        /// </summary>
        /// <param name="Entity">Сущность для обновления</param>
        public void Update(T Entity)
        {
            T old = ReadById(Entity.Id);
            
            if (old == null) return;

            _context.Entry(old).CurrentValues.SetValues(Entity);
        }
    }
}
