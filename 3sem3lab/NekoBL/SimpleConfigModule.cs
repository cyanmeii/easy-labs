using Ninject.Modules;
using NekoDAL;
using NekoModel;

namespace NekoBL
{
    /// <summary>
    /// модуль конфигурации: выбирает, какую реализацию IRepository использовать
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// привязка интерфейсов IRepository к соответствующему виду реализации,
        /// а также привязка микросервисов IDishService, IDishQueryService,
        /// а также определения класса BusinessLogic как точки входа в бизнеслогику
        /// </summary>
        public override void Load()
        {
            Bind<IRepository<Dish>>().To<DapperRepository>().InSingletonScope(); ///Dapper
            ///Bind<IRepository<Dish>>().To<EntityRepository<Dish>>().InSingletonScope(); ///Entity Framework

            Bind<IDishService>().To<DishService>();
            Bind<IDishQueryService>().To<DishQueryService>();

            Bind<BusinessLogic>().ToSelf();
        }
    }
}