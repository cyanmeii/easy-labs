using NekoDAL;
using NekoModel;

namespace NekoBL.Services
{
    /// <summary>
    /// Класс-микросервис для управления информацией о блюдах
    /// </summary>
    public class DishService : IDishService
    {
        private readonly IRepository<Dish> _repository;

        /// <summary>
        /// Контруктор, который инициализирует объект
        /// </summary>
        /// <param name="repository"> Репозиторий для работы с данными </param>
        public DishService(IRepository<Dish> repository)
        {
            _repository = repository;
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
        /// <exception cref="ArgumentException"> Проверка на дурака </exception>
        public Dish CreateDish(string name, decimal price, string ingredients, int timeForPreparing, int calories, Cuisine cuisine)
        {
            const int MaxNameLength = 100;
            const int MaxIngredientsLength = 1000;

            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название блюда не может быть пустым.", nameof(name));
            if (name.Length > MaxNameLength) throw new ArgumentException($"Название блюда не может превышать {MaxNameLength} символов.", nameof(name));
            if (string.IsNullOrWhiteSpace(ingredients)) throw new ArgumentException("Список ингредиентов не может быть пустым.", nameof(ingredients));
            if (ingredients.Length > MaxIngredientsLength) throw new ArgumentException($"Список ингредиентов слишком длинный (максимум {MaxIngredientsLength} символов).", nameof(ingredients));
            if (timeForPreparing <= 0) throw new ArgumentException("Время приготовления должно быть положительным.", nameof(timeForPreparing));
            if (calories < 0) throw new ArgumentException("Калорийность не может быть отрицательной.", nameof(calories));
            if (price < 0) throw new ArgumentException("Цена не может быть отрицательной.", nameof(price));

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
        /// Метод для удаления блюда по его id
        /// </summary>
        /// <param name="id"> Уникальный идентификатор </param>
        /// <returns> Успешное или неудачное выполнение операции </returns>
        public bool DeleteDish(int id)
        {
            return _repository.Delete(id);
        }

        /// <summary>
        /// Метод для получения информации по всем блюдам
        /// </summary>
        /// <returns> Список блюд </returns>
        public List<Dish> GetAllDishes()
        {
            return _repository.ReadAll();
        }

        /// <summary>
        /// Метод лля получения информации о блюде по его id
        /// </summary>
        /// <param name="id"> Уникальный идентификатор </param>
        /// <returns> Блюдо </returns>
        public Dish GetDishById(int id)
        {
            return _repository.ReadById(id);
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
        public bool UpdateDish(int id, string? name, string? ingredients = null, int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null, decimal? price = null)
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
