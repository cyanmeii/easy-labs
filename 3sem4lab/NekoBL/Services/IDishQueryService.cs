using NekoModel;

namespace NekoBL.Services
{
    /// <summary>
    /// Интерфейс, необходимый для сервиса с бизнес-функциями
    /// </summary>
    public interface IDishQueryService
    {
        /// <summary>
        /// группирует блюда по типу кухни
        /// </summary>
        /// <returns> Словарь: ключ — тип кухни, значение — список блюд </returns>
        Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine();

        /// <summary>
        /// Метод, который находит все блюда, в ингредиентах которых содержится указанный фрагмент текста
        /// </summary>
        /// <param name="ingredientFragment"> Содержимое строки поиска </param>
        /// <returns> Список подходящих блюд </returns>
        List<Dish> FindDishesByIngredient(string ingredientFragment);
    }
}
