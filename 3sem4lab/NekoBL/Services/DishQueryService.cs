using NekoDAL;
using NekoModel;

namespace NekoBL.Services
{
    /// <summary>
    /// Класс-микросервис для бизнес-функций (группировка по кухням и поиск по ингредиентам)
    /// </summary>
    public class DishQueryService : IDishQueryService
    {
        private readonly IRepository<Dish> _repository;

        /// <summary>
        /// Конструктор, который инициализирует сущности (блюда)
        /// </summary>
        /// <param name="repository"> Реализация репозитория для работы с данными </param>
        public DishQueryService(IRepository<Dish> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Метод, вощзвращающий словарь для группировки (фильтрации) по кухням
        /// </summary>
        /// <returns> Сгруппированные по конкретному типу кухонь блюда </returns>
        public Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine()
        {
            return _repository.ReadAll().GroupBy(d => d.Cuisine).ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Метод, который возвращает список блюд, содержащих искомый ингредиент
        /// </summary>
        /// <param name="ingredientFragment"> Фрагмент ингредиента </param>
        /// <returns> Список найденных блюд </returns>
        public List<Dish> FindDishesByIngredient(string ingredientFragment)
        {
            if (string.IsNullOrWhiteSpace(ingredientFragment))
            {
                return new List<Dish>();
            }

            string normalized = ingredientFragment.Trim().ToLowerInvariant();

            return _repository.ReadAll().Where(d => d.Ingredients != null && d.Ingredients.ToLowerInvariant().Contains(normalized)).ToList();
        }
    }
}
