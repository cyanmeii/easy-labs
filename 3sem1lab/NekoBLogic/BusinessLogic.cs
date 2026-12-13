using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NekoLogic
{
    /// <summary>
    /// класс для работы с блюдами
    /// реализует CRUD-операции и две бизнес-функции:
    /// группировки и поиск ингредиентов
    /// </summary>
    public class BusinessLogic
    {
        private readonly List<Dish> _dishes = new List<Dish>();
        private int _nextId = 1;

        public BusinessLogic()
        {
            InitializeSampleDishes();
        }

        private void InitializeSampleDishes()
        {
            CreateDish("Суши «Филадельфия»", 419, "Лосось, сыр филадельфия, авокадо, рис, нори", 20, 288, Cuisine.Японская);
            CreateDish("Ролл «Калифорния»", 529, "Икра, сыр филадельфия, рис, нори", 25, 310, Cuisine.Японская);
            CreateDish("Тэмпура креветки", 449, "Креветки, панировочные сухари, растительное масло, соус таро", 15, 350, Cuisine.Японская);
            CreateDish("Рамэн свиной", 579, "Лапша, свинина, яйцо, зелень, соевый бульон", 30, 420, Cuisine.Японская);
            CreateDish("Сашими из тунца", 299, "Свежий тунец, имбирь, васаби, соевый соус", 10, 190, Cuisine.Японская);
            CreateDish("Паста Карбонара", 399, "Спагетти, яйцо, пармезан, бекон, чеснок", 20, 450, Cuisine.Итальянская);
            CreateDish("Пицца Маргарита", 899, "Тесто, томатный соус, моцарелла, базилик", 25, 520, Cuisine.Итальянская);
            CreateDish("Лазанья", 599, "Листы теста, мясной фарш, белый соус, сыр", 40, 600, Cuisine.Итальянская);
            CreateDish("Ризотто с грибами", 359, "Рис арборио, шампиньоны, лук, белое вино, пармезан", 35, 480, Cuisine.Итальянская);
            CreateDish("Гратен из картофеля", 249, "Картофель, сливки, сыр, чеснок", 45, 380, Cuisine.Итальянская);
            CreateDish("Курица по-французски", 690, "Куриное филе, белое вино, лук, чеснок, сливки, тимьян", 45, 480, Cuisine.Французская);
            CreateDish("Боэф Бургиньон", 850, "Говядина, красное вино, морковь, лук, грибы", 120, 520, Cuisine.Французская);
            CreateDish("Рататуй", 450, "Баклажан, цукини, перец, помидоры, лук, чеснок", 35, 290, Cuisine.Французская);
            CreateDish("Крепы с Nutella", 320, "Мука, яйца, молоко, сахар, Nutella", 20, 380, Cuisine.Французская);
            CreateDish("Фуа-гра с инжиром", 980, "Печень утки, инжир, бальзамический уксус, тосты", 75, 610, Cuisine.Французская);
            CreateDish("Молекулярный «Томатный суп» в шариках", 750, "Томатный сок, альгинат, хлорид кальция, базилик", 25, 180, Cuisine.Молекулярная);
            CreateDish("Пена из пармезана с трюфельным маслом", 610, "Пармезан, сливки, трюфельное масло, лецитин", 15, 310, Cuisine.Молекулярная);
            CreateDish("\"Капсула\" с лимонадом и мятой", 590, "Лимонад, мята, альгинат, хлорид кальция", 20, 120, Cuisine.Молекулярная);
        }


        /// <summary>
        /// создание блюда
        /// </summary>
        /// <param name="name">наименование</param>
        /// <param name="price">цена</param>
        /// <param name="ingredients">ингредиенты</param>
        /// <param name="timeForPreparing">время готовки</param>
        /// <param name="calories">калорийность</param>
        /// <param name="cuisine">вид кухни</param>
        /// <returns>блюдо</returns>
        /// <exception cref="ArgumentException">если вы дурашка, вам сюда</exception>
        public Dish CreateDish( string name, double price, string ingredients,
            int timeForPreparing, int calories, Cuisine cuisine)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ingredients))
                throw new ArgumentException("Строка не может быть пустой!");
            if (timeForPreparing <= 0)
                throw new ArgumentException("Время приготовления должно быть положительным целым числом!");
            if (calories < 0)
                throw new ArgumentException("Калорийность должна быть положительным целым числом!");

            var dish = new Dish
            {
                ID = _nextId++,
                Name = name,
                Price = price,
                Ingredients = ingredients,
                TimeForPreparing = timeForPreparing,
                Calories = calories,
                Cuisine = cuisine
            };

            _dishes.Add(dish);
            return dish;
        }

        /// <summary>
        /// удаление блюда по его идентификатору
        /// </summary>
        /// <param name="id">идентификатор блюда</param>
        /// <returns>успех или неудача операции</returns>
        public bool DeleteDish(int id)
        {
            var dish = _dishes.FirstOrDefault(d => d.ID == id);

            if (dish == null)
                return false;

            _dishes.Remove(dish);
            ReindexDishes();
            return true;
        }

        /// <summary>
        /// чтение всех блюд
        /// </summary>
        /// <returns>копия списка</returns>
        public List<Dish> GetAllDishes()
        {
            return new List<Dish>(_dishes);
        }

        /// <summary>
        /// чтение сущности (блюда) по ID
        /// </summary>
        /// <param name="id">id блюда</param>
        /// <returns>найденное по id блюдо</returns>
        public Dish GetDishById(int id)
        {
            return _dishes.FirstOrDefault(d => d.ID == id);
        }

        /// <summary>
        /// изменение сведений о блюде
        /// </summary>
        /// <param name="id">id блюда</param>
        /// <param name="name">наименование</param>
        /// <param name="price">цена</param>
        /// <param name="ingredients">ингредиенты</param>
        /// <param name="timeForPreparing">время готовки</param>
        /// <param name="calories">калорийность</param>
        /// <param name="cuisine">вид кухни</param>
        /// <returns></returns>
        public bool UpdateDish( int id, string name, string ingredients = null,
            int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null,
            double? price = null)
        {
            var dish = _dishes.FirstOrDefault(d => d.ID == id);
            if (dish == null)
                return false;

            if (!string.IsNullOrWhiteSpace(name))
                dish.Name = name;

            if (!string.IsNullOrWhiteSpace(ingredients))
                dish.Ingredients = ingredients;

            if (timeForPreparing.HasValue && timeForPreparing.Value > 0)
                dish.TimeForPreparing = timeForPreparing.Value;

            if (calories.HasValue && calories.Value >= 0)
                dish.Calories = calories.Value;

            if (cuisine.HasValue)
                dish.Cuisine = cuisine.Value;

            if (price.HasValue && price.Value >= 0)
                dish.Price = price.Value;

            return true;
        }

        /// <summary>
        /// обновляет все ID
        /// </summary>
        public void ReindexDishes()
        {
            var sorted = _dishes.OrderBy(d => d.ID).ToList();
            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].ID = i + 1;
            }
            _nextId = sorted.Count > 0 ? sorted[^1].ID + 1 : 1;
        }

        /// <summary>
        /// первая бизнес-функция:
        /// группировка блюд по категориям
        /// </summary>
        /// <returns>сгруппированные блюда по виду кухни</returns>
        public Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine()
        {
            return _dishes
                .GroupBy(d => d.Cuisine)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// все блюда, в ингредиентах которых содержится указанный фрагмент текста
        /// </summary>
        /// <param name="ingredientFragment">название ингредиента</param>
        /// <returns>список блюд, удовлетворяющих условию</returns>
        public List<Dish> FindDishesByIngredient(string ingredientFragment)
        {
            if (string.IsNullOrWhiteSpace(ingredientFragment))
                return new List<Dish>();

            string normalized = ingredientFragment.Trim().ToLowerInvariant();
            return _dishes
                .Where(d => d.Ingredients != null &&
                            d.Ingredients.ToLowerInvariant().Contains(normalized))
                .ToList();
        }
    }
}
