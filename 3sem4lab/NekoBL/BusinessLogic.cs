using NekoBL.Services;
using NekoModel;

namespace NekoBL
{
    /// <summary>
    /// Бизнес-логика приложения: при помощи микросервисов, реализует весь необходимый функционал
    /// (Паттерн Фасад)
    /// </summary>
    public class BusinessLogic : IBusinessLogic
    {
        /// <summary>
        /// Экземпляры классов-микросервисов
        /// </summary>
        private readonly IDishService _dishService;
        private readonly IDishQueryService _queryService;

        /// <summary>
        /// Привет из четвертой лабы
        /// </summary>
        public event Action<List<Dish>> DataChanged;

        /// <summary>
        /// Метод, триггерящий событие изменения данных
        /// </summary>
        private void OnDataChanged()
        {
            DataChanged?.Invoke(GetAllDishes());
        }

        /// <summary>
        /// Конструктор, который инициализирует бизнес-логику с внедрёнными сервисами (для CRUD и для бизнес-функций)
        /// </summary>
        /// <param name="dishService"> Микросервис для управления блюдами </param>
        /// <param name="queryService"> Микросервис для выполнения бизнес-запросов </param>
        public BusinessLogic(IDishService dishService, IDishQueryService queryService)
        {
            _dishService = dishService;
            _queryService = queryService;
            SampleDataInitializer.InitializeSampleDishes(_dishService);
            OnDataChanged();
        }

        /// <summary>
        /// Метод для создания блюда с заданными характеристиками
        /// </summary>
        /// <param name="name"> Наименование </param>
        /// <param name="price"> Цена </param>
        /// <param name="ingredients"> Ингредиенты </param>
        /// <param name="timeForPreparing"> Время приготовления </param>
        /// <param name="calories"> Калорийность </param>
        /// <param name="cuisine"> Тип кухни </param>
        /// <returns> Новое блюдо </returns>
        public Dish CreateDish(string name, decimal price, string ingredients, int timeForPreparing, int calories, Cuisine cuisine)
        {
            var dish = _dishService.CreateDish(name, price, ingredients, timeForPreparing, calories, cuisine);
            OnDataChanged();
            return dish;
        }

        /// <summary>
        /// Метод для удаления блюда по его id
        /// </summary>
        /// <param name="id"> Уникальный идентификатор </param>
        /// <returns> Успешное или неудачное выполнение операции </returns>
        public bool DeleteDish(int id)
        {
            var result = _dishService.DeleteDish(id);
            if (result) OnDataChanged();
            return result;
        }

        /// <summary>
        /// Метод для получения информации по всем блюдам
        /// </summary>
        /// <returns> Список блюд </returns>
        public List<Dish> GetAllDishes()
        {
            return _dishService.GetAllDishes();
        }

        /// <summary>
        /// Метод лля получения информации о блюде по его id
        /// </summary>
        /// <param name="id"> Уникальный идентификатор </param>
        /// <returns> Блюдо </returns>
        public Dish GetDishById(int id)
        {
            return _dishService.GetDishById(id);
        }

        /// <summary>
        /// Метод для обновления информации о блюде (оПцИоНаЛьНо)
        /// </summary>
        /// <param name="id"> Уникальный идентификатор (для однозначности) </param>
        /// <param name="name"> Наименование </param>
        /// <param name="price"> Цена </param>
        /// <param name="ingredients"> Ингредиенты </param>
        /// <param name="timeForPreparing"> Время приготовления </param>
        /// <param name="calories"> Калорийность </param>
        /// <param name="cuisine"> Тип кухни </param>
        /// <returns> Успешный или неудачный результат выполнения операции </returns>
        public bool UpdateDish(int id, string name, string ingredients = null,
            int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null,
            decimal? price = null)
        {
            var result = _dishService.UpdateDish(id, name, ingredients, timeForPreparing, calories, cuisine, price);
            if (result) OnDataChanged();
            return result;
        }

        /// <summary>
        /// Метод, вощзвращающий словарь для группировки (фильтрации) по кухням
        /// </summary>
        /// <returns> Сгруппированные по конкретному типу кухонь блюда </returns>
        public Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine()
        {
            var result = _queryService.GroupDishesByCuisine();
            return result;
        }

        /// <summary>
        /// Метод, который возвращает список блюд, содержащих искомый ингредиент
        /// </summary>
        /// <param name="ingredientFragment"> Фрагмент ингредиента </param>
        /// <returns> Список найденных блюд </returns>
        public List<Dish> FindDishesByIngredient(string ingredientFragment)
        {
            var result = _queryService.FindDishesByIngredient(ingredientFragment);
            return result;
        }
    }
}