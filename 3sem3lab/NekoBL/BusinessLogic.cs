using NekoModel;
using NekoDAL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NekoBL
{
    /// <summary>
    /// бизнес-логика приложения: при помощи микросервисов, реализует CRUD-операции и две бизнес-функции:
    /// группировку по типу кухни и поиск по ингредиентам (см. 1-ая лаба)
    /// </summary>
    public class BusinessLogic
    {
        private readonly IDishService _dishService;
        private readonly IDishQueryService _queryService;

        /// <summary>
        /// инициализирует бизнес-логику с внедрёнными сервисами (для CRUD и для бизнес-функций)
        /// </summary>
        /// <param name="dishService">микросервис для управления блюдами</param>
        /// <param name="queryService">микросервис для выполнения бизнес-запросов</param>
        public BusinessLogic(IDishService dishService, IDishQueryService queryService)
        {
            _dishService = dishService;
            _queryService = queryService;
            SampleDataInitializer.InitializeSampleDishes(_dishService);
        }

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
        public Dish CreateDish(string name, double price, string ingredients,
            int timeForPreparing, int calories, Cuisine cuisine)
        {
            return _dishService.CreateDish(name, price, ingredients, timeForPreparing, calories, cuisine);
        }

        /// <summary>
        /// удаляет блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>успех/неудача</returns>
        public bool DeleteDish(int id)
        {
            return _dishService.DeleteDish(id);
        }

        /// <summary>
        /// возвращает все блюда
        /// </summary>
        /// <returns>список всех блюд</returns>
        public List<Dish> GetAllDishes()
        {
            return _dishService.GetAllDishes();
        }

        /// <summary>
        /// возвращает блюдо по его id
        /// </summary>
        /// <param name="id">уникальный идентификатор</param>
        /// <returns>конкретное блюдо</returns>
        public Dish GetDishById(int id)
        {
            return _dishService.GetDishById(id);
        }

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
            double? price = null)
        {
            return _dishService.UpdateDish(id, name, ingredients, timeForPreparing, calories, cuisine, price);
        }

        /// <summary>
        /// словарь значений для видов кухонь:
        /// используется для бизнес-функции из 1-ой лабубы
        /// </summary>
        /// <returns>Словарь для группировки</returns>
        public Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine()
        {
            return _queryService.GroupDishesByCuisine();
        }

        /// <summary>
        /// находит все блюда, в ингредиентах которых содержится указанный фрагмент текста
        /// </summary>
        /// <param name="ingredientFragment">фрагмент названия ингредиента</param>
        /// <returns>список подходящих блюд</returns>
        public List<Dish> FindDishesByIngredient(string ingredientFragment)
        {
            return _queryService.FindDishesByIngredient(ingredientFragment);
        }
    }
}