using NekoDAL;
using NekoModel;

namespace NekoBL
{
    /// <summary>
    /// реализация микросервиса для управления информацией о блюдах
    /// </summary>
    public class DishService : IDishService
    {
        private readonly IRepository<Dish> _repository;

        /// <summary>
        /// инициализирует объект (репозиторий)
        /// </summary>
        /// <param name="repository">репозиторий для работы с данными</param>
        public DishService(IRepository<Dish> repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// создание блюда с заданными характеристиками
        /// </summary>
        /// <param name="name">наименование</param>
        /// <param name="price">цена</param>
        /// <param name="ingredients">игредиенты</param>
        /// <param name="timeForPreparing">время приготовления</param>
        /// <param name="calories">калорийность</param>
        /// <param name="cuisine">тип кухни</param>
        /// <returns>новое блюдо</returns>
        /// <exception cref="ArgumentException">проверка на дурака</exception>
        public Dish CreateDish(string name, double price, string ingredients,
            int timeForPreparing, int calories, Cuisine cuisine)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ingredients))
                throw new ArgumentException("Сведения о блюде не могут быть пустыми!");

            if (timeForPreparing <= 0)
                throw new ArgumentException("Время приготовления должно быть положительным целым числом!");

            if (calories < 0)
                throw new ArgumentException("Калорийность должна быть неотрицательным целым числом!");

            var dish = new Dish
            {
                Name = name,
                Price = price,
                Ingredients = ingredients,
                TimeForPreparing = timeForPreparing,
                Calories = calories,
                Cuisine = cuisine
            };

            return _repository.Add(dish);
        }

        /// <summary>
        /// удаление блюда по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>успех/неудача</returns>
        public bool DeleteDish(int id)
        {
            return _repository.Delete(id);
        }

        /// <summary>
        /// получение информации по всем блюдам
        /// </summary>
        /// <returns>список блюд</returns>
        public List<Dish> GetAllDishes()
        {
            return _repository.ReadAll();
        }

        /// <summary>
        /// получение информации о блюде по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>блюдо</returns>
        public Dish GetDishById(int id)
        {
            return _repository.ReadById(id);
        }

        /// <summary>
        /// обновление информации о блюде (возможно частями)
        /// </summary>
        /// <param name="id">уникальный id (однозначное обращение)</param>
        /// <param name="name">наименование</param>
        /// <param name="ingredients">ингредиенты</param>
        /// <param name="timeForPreparing">время готовки (в минутах)</param>
        /// <param name="calories">калорийность</param>
        /// <param name="cuisine">тип кухня</param>
        /// <param name="price">цена</param>
        /// <returns></returns>
        public bool UpdateDish(int id, string name, string ingredients = null,
            int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null, double? price = null)
        {
            var dish = _repository.ReadById(id);
            if (dish == null) return false;

            if (!string.IsNullOrWhiteSpace(name)) dish.Name = name;
            if (!string.IsNullOrWhiteSpace(ingredients)) dish.Ingredients = ingredients;
            if (timeForPreparing.HasValue && timeForPreparing.Value > 0) dish.TimeForPreparing = timeForPreparing.Value;
            if (calories.HasValue && calories.Value >= 0) dish.Calories = calories.Value;
            if (cuisine.HasValue) dish.Cuisine = cuisine.Value;
            if (price.HasValue && price.Value >= 0) dish.Price = price.Value;

            return _repository.Update(dish);
        }
    }
}
