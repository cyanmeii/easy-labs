using NekoModel;

namespace NekoBL
{
    /// <summary>
    /// Интерфейс для класса бизнес-логики (все по SOLID)
    /// </summary>
    public interface IBusinessLogic
    {
        /// <summary>
        /// Событие для уведомления об изменении
        /// </summary>
        event Action<List<Dish>> DataChanged;

        /// <summary>
        /// создаёт блюдо и сохраняет его
        /// </summary>
        /// <param name="name">название</param>
        /// <param name="price">цена</param>
        /// <param name="ingredients">ингредиенты</param>
        /// <param name="timeForPreparing">время приготовления</param>
        /// <param name="calories">калорийность</param>
        /// <param name="cuisine">тип кухни</param>
        /// <returns>новое блюдо (с самостоятельно генерируемым id)</returns>
        public Dish CreateDish(string name, decimal price, string ingredients,
            int timeForPreparing, int calories, Cuisine cuisine);

        /// <summary>
        /// удаляет блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>успех/неудача</returns>
        public bool DeleteDish(int id);

        /// <summary>
        /// возвращает все блюда
        /// </summary>
        /// <returns>список всех блюд</returns>
        public List<Dish> GetAllDishes();

        /// <summary>
        /// возвращает блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>конкретное блюдо</returns>
        public Dish GetDishById(int id);

        /// <summary>
        /// обновляет данные о блюде (возможно частичное обновление)
        /// </summary>
        /// <param name="id">Идентификатор обновляемого блюда (для обращения)</param>
        /// <param name="name">наименование</param>
        /// <param name="ingredients">ингредиенты</param>
        /// <param name="timeForPreparing">время приготовления</param>
        /// <param name="calories">калорийность</param>
        /// <param name="cuisine">тип кухни</param>
        /// <param name="price">цена</param>
        /// <returns>успех/неудача</returns>
        public bool UpdateDish(int id, string name, string ingredients = null,
            int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null,
            decimal? price = null);

        /// <summary>
        /// словарь значений для видов кухонь:
        /// используется для бизнес-функции из 1-ой лабубы
        /// </summary>
        /// <returns>Словарь для группировки</returns>
        public Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine();

        /// <summary>
        /// находит все блюда, в ингредиентах которых содержится указанный фрагмент текста
        /// </summary>
        /// <param name="ingredientFragment">фрагмент названия ингредиента</param>
        /// <returns>список подходящих блюд</returns>
        public List<Dish> FindDishesByIngredient(string ingredientFragment);
    }
}