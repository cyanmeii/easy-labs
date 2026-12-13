using NekoModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NekoBL
{
    /// <summary>
    /// интерфейс, необходимый для сервиса с бизнес-функциями
    /// </summary>
    public interface IDishQueryService
    {
        /// <summary>
        /// группирует блюда по типу кухни
        /// </summary>
        /// <returns>словарь: ключ — тип кухни, значение — список блюд</returns>
        Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine();

        /// <summary>
        /// находит все блюда, в ингредиентах которых содержится указанный фрагмент текста
        /// </summary>
        /// <param name="ingredientFragment">фрагмент ингредиента(-ов)</param>
        /// <returns>список подходящих блюд</returns>
        List<Dish> FindDishesByIngredient(string ingredientFragment);
    }
}
