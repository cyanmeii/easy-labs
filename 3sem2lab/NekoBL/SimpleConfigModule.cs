using Ninject.Modules;
using NekoDAL;
using NekoModel;

namespace NekoBL
{
    /// <summary>
    /// Модуль конфигурации
    /// Выбирает, какую реализацию IRepository использовать
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        public override void Load()
        {
            //Dapper
            Bind<IRepository<Dish>>().To<DapperRepository>().InSingletonScope();

            //Entity Framework
            //Bind<IRepository<Dish>>().To<EntityRepository<Dish>>().InSingletonScope();
        }
    }
}