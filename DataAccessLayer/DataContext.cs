using System.Data.Entity;
using Model;

namespace DataAccessLayer
{
    public class DataContext : DbContext
    {
        /// <summary>
        /// Набор записей юнитов каталога и армии в контексте Entity Framework.
        /// </summary>
        public DbSet<Entity> Entities { get; set; }
        /// <summary>
        /// Набор записей игрового состояния в контексте Entity Framework.
        /// </summary>
        public DbSet<GameState> GameStates { get; set; }

        /// <summary>
        /// Создаёт контекст Entity Framework с настроенной строкой подключения к игровой базе LocalDB.
        /// </summary>
        public DataContext() : base (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\Files\Just Files\Работы по вузу\Архитектура\AIS_1\Database\Database1.mdf;Integrated Security=True") {}
    }
}
