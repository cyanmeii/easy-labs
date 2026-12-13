using Ninject.Modules;
using NekoDAL;
using NekoModel;
using NekoBL.Services;

namespace NekoBL
{
    /// <summary>
    /// Модуль конфигурации
    /// </summary>
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Метод, ответственный за привязку интерфейсов к классам, их реализующим
        /// </summary>
        public override void Load()
        {
            Bind<DishContext>().ToSelf().InSingletonScope();
            Bind<IRepository<Dish>>().To<DapperRepository>().InSingletonScope();
            Bind<IDishService>().To<DishService>();
            Bind<IDishQueryService>().To<DishQueryService>();
            Bind<IBusinessLogic>().To<BusinessLogic>();
        }
    }
}