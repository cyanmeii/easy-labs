using NekoModel;

namespace NekoBL.Services
{
    /// <summary>
    /// Интерфейс для отдельного класса - CRUD-операции над конкретной сущностью (блюда)
    /// </summary>
    public interface IDishService
    {
        /// <summary>
        /// Метод, ответственный за создание блюда с заданными характеристиками
        /// </summary>
        /// <param name="name"> Наименование </param>
        /// <param name="price"> Цена </param>
        /// <param name="ingredients"> Ингредиенты </param>
        /// <param name="timeForPreparing"> Время приготовления </param>
        /// <param name="calories"> Калорийность </param>
        /// <param name="cuisine"> Тип кухни </param>
        /// <returns>новое блюдо с самостоятельно генерируемым ID</returns>
        Dish CreateDish(string name, decimal price, string ingredients, int timeForPreparing, int calories, Cuisine cuisine);

        /// <summary>
        /// Метод, который удаляет блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>Успех/неудача</returns>
        bool DeleteDish(int id);

        /// <summary>
        /// Метод, который возвращает информацию о всех блюдах
        /// </summary>
        /// <returns>Список всех блюд</returns>
        List<Dish> GetAllDishes();

        /// <summary>
        /// Метод, который возвращает блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>конкретное блюдо</returns>
        Dish GetDishById(int id);

        /// <summary>
        /// Метод, который обновляет данные об имеющемся блюде (опционально)
        /// </summary>
        /// <param name="id"> Уникальный идентификатор </param>
        /// <param name="name"> Наименование </param>
        /// <param name="price"> Цена </param>
        /// <param name="ingredients"> Ингредиенты </param>
        /// <param name="timeForPreparing"> Время приготовления </param>
        /// <param name="calories"> Калорийность </param>
        /// <param name="cuisine"> Тип кухни </param>
        /// <returns>Успех/неудача</returns>
        bool UpdateDish(int id, string? name, string? ingredients = null, int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null, decimal? price = null);
    }
}
