using Model;
using Shared;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализация паттерна Unit of Work на базе Entity Framework DbContext.
    /// </summary>
    /// <typeparam name="TEntity">Тип сущности юнитов.</typeparam>
    /// <typeparam name="TGameState">Тип состояния игры.</typeparam>
    public class EntityUnitOfWork<TEntity, TGameState> : IUnitOfWork<Entity, GameState>
    {
        private readonly DataContext _context;

        /// <summary>
        /// Получает репозиторий сущностей юнитов.
        /// </summary>
        public IRepository<Entity> Entities { get; private set; }

        /// <summary>
        /// Получает репозиторий состояний игры.
        /// </summary>
        public IRepository<GameState> GameStates { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="EntityUnitOfWork{TEntity, TGameState}"/> и создаёт соответствующие репозитории Entity Framework.
        /// </summary>
        public EntityUnitOfWork()
        {
            _context = new DataContext();

            Entities = new EntityRepository<Entity>(_context);

            GameStates = new EntityRepository<GameState>(_context);
        }

        /// <summary>
        /// Сохраняет все изменения, внесенные в контекст Entity Framework, в базу данных.
        /// </summary>
        public void Save()
        {
            _context.SaveChanges();
        }

        /// <summary>
        /// Освобождает ресурсы контекста данных Entity Framework.
        /// </summary>
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}