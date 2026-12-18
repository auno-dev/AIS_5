using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Класс инициализации базы данных.
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>
        /// Инициализирует базу данных Entity Framework при первом запуске приложения.
        /// </summary>
        public static void Initialize()
        {
            using (DataContext context = new DataContext())
            {
                context.Database.Initialize(false);
            }
        }
    }
}
