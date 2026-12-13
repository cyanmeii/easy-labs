using NekoModel;

namespace NekoBL
{
    /// <summary>
    /// интерфейс для отдельного класса - CRUD-операции над конкретной сущностью (блюда)
    /// </summary>
    public interface IDishService
    {
        /// <summary>
        /// создание блюда с заданными характеристиками
        /// </summary>
        /// <param name="name">наименование</param>
        /// <param name="price">цена (в рублях, double)</param>
        /// <param name="ingredients">список ингредиентов (единая строка с разделением по запятым)</param>
        /// <param name="timeForPreparing">время приготовления (целочисленно, в минутах)</param>
        /// <param name="calories">калорийность</param>
        /// <param name="cuisine">тип кухни</param>
        /// <returns>новое блюдо с самостоятельно генерируемым ID</returns>
        Dish CreateDish(string name, double price, string ingredients, int timeForPreparing, int calories, Cuisine cuisine);

        /// <summary>
        /// удаляет блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>Успех/неудача</returns>
        bool DeleteDish(int id);

        /// <summary>
        /// Возвращает информацию о всех блюдах
        /// </summary>
        /// <returns>Список всех блюд</returns>
        List<Dish> GetAllDishes();

        /// <summary>
        /// возвращает блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>конкретное блюдо</returns>
        Dish GetDishById(int id);

        /// <summary>
        /// Обновляет данные об имеющемся блюде
        /// </summary>
        /// <param name="id">уникальный идентификатор (самостоятельно генерируется)</param>
        /// <param name="name">новое наименование (или сохранение предыдущего)</param>
        /// <param name="ingredients">новые ингредиенты (или сохранение предыдущих)</param>
        /// <param name="timeForPreparing">новое время приготовления (или сохраненное предыдущее)</param>
        /// <param name="calories">новая калорийность (или сохраненная предыдущая)</param>
        /// <param name="cuisine">новая тип кухни (или сохранение предыдущего)</param>
        /// <param name="price">новая цена (или старая, ранее сохраненная)</param>
        /// <returns>Успех/неудача</returns>
        bool UpdateDish(int id, string name, string ingredients = null,
            int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null, double? price = null);
    }
}
