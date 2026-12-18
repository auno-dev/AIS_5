using Model;
using Ninject.Modules;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    /// <summary>
    /// Конструктор модуля Ninject для связывания интерфейсов с реализациями в слое доступа к данным.
    /// </summary>
    public class DataAccessModule : NinjectModule
    {
        /// <summary>
        /// Загрузка модуля Ninject для связывания интерфейсов с реализациями.
        /// </summary>
        public override void Load()
        {
            Bind<IUnitOfWorkCreate<Entity, GameState>>().To<EntityUnitOfWorkCreate<Entity, GameState>>().InSingletonScope();
        }
    }
}
