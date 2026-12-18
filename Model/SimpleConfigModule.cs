using Model.Interfaces;
using Model.Services;
using Ninject.Modules;

namespace Model
{
    /// <summary>
    /// Конструктор модуля Ninject для связывания интерфейсов с реализациями в слое конфигурации.
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Загрузка модуля Ninject для связывания интерфейсов с реализациями.
        /// </summary>
        public override void Load()
        {
            Bind<IUnitCatalog>().To<UnitCatalog>().InSingletonScope();
            Bind<ILogic>().To<Logic>().InSingletonScope();
        }
    }
}
