using NekoDAL;
using NekoModel;

namespace NekoBL
{
    /// <summary>
    /// микросервис для бизнес-функций (группировка по кухням и поиск по ингредиентам)
    /// </summary>
    public class DishQueryService : IDishQueryService
    {
        private readonly IRepository<Dish> _repository;

        /// <summary>
        /// инициализирует сущности (блюда)
        /// </summary>
        /// <param name="repository">Реализация репозитория для работы с данными</param>
        public DishQueryService(IRepository<Dish> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// словарь для группировки по кухням
        /// </summary>
        /// <returns>сгруппированные по конкретному типу кухонь блюда</returns>
        public Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine()
        {
            return _repository.ReadAll()
                .GroupBy(d => d.Cuisine)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// список блюд, в которых имеется определенный ингредиент
        /// (проверка - вхождение в строку)
        /// </summary>
        /// <param name="ingredientFragment">фрагмент ингредиента</param>
        /// <returns>список блюд с нужными ингредиентами</returns>
        public List<Dish> FindDishesByIngredient(string ingredientFragment)
        {
            if (string.IsNullOrWhiteSpace(ingredientFragment))
                return new List<Dish>();

            string normalized = ingredientFragment.Trim().ToLowerInvariant();
            return _repository.ReadAll()
                .Where(d => d.Ingredients != null &&
                            d.Ingredients.ToLowerInvariant().Contains(normalized))
                .ToList();
        }
    }
}
