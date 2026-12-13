using NekoModel;
using NekoDAL;

namespace NekoBL
{
    /// <summary>
    /// Класс бизнес-логики для работы с блюдами.
    /// Реализует CRUD-операции и две бизнес-функции:
    /// группировку по типу кухни и поиск по ингредиентам.
    /// </summary>
    public class BusinessLogic
    {
        /// <summary>
        /// заменено со списка на репозиторий
        /// </summary>
        private readonly IRepository<Dish> _repository;

        /// <summary>
        /// Инициализирует экземпляр бизнес-логики с внедрённым репозиторием.
        /// </summary>
        /// <param name="repository">Реализация репозитория для работы с данными</param>
        public BusinessLogic(IRepository<Dish> repository)
        {
            _repository = repository;
            InitializeSampleDishes();
        }

        /// <summary>
        /// Заполняет хранилище тестовыми данными, если все пусто
        /// Необязательна к использованию, но желательна
        /// </summary>
        private void InitializeSampleDishes()
        {
            if (_repository.ReadAll().Count == 0)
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
                CreateDish("'Капсула' с лимонадом и мятой", 590, "Лимонад, мята, альгинат, хлорид кальция", 20, 120, Cuisine.Молекулярная);
            }
        }

        /// <summary>
        /// Создаёт блюдо и сохраняет его
        /// </summary>
        /// <param name="name">Название блюда</param>
        /// <param name="price">Цена в рублях</param>
        /// <param name="ingredients">Список ингредиентов через запятую</param>
        /// <param name="timeForPreparing">Время приготовления в минутах</param>
        /// <param name="calories">Калорийность на порцию</param>
        /// <param name="cuisine">Тип кухни</param>
        /// <returns>Новое блюдо с самостоятельно генерируемым ID</returns>
        public Dish CreateDish(string name, double price, string ingredients,
            int timeForPreparing, int calories, Cuisine cuisine)
        {
            ///проверки "на дурака"
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(ingredients))
                throw new ArgumentException("Сведения о блюде не могут быть пустыми!");
            if (timeForPreparing <= 0)
                throw new ArgumentException("Время приготовления должно быть положительным целым числом!");
            if (calories < 0)
                throw new ArgumentException("Калорийность должна быть положительным целым числом!");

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
        /// Удаляет блюдо по его id
        /// </summary>
        /// <param name="id">Идентификатор блюда</param>
        /// <returns>успех/неудача</returns>
        public bool DeleteDish(int id)
        {
            return _repository.Delete(id);
        }

        /// <summary>
        /// Возвращает все блюда
        /// </summary>
        /// <returns>Список всех блюд</returns>
        public List<Dish> GetAllDishes()
        {
            return _repository.ReadAll();
        }

        /// <summary>
        /// Возвращает блюдо по его id
        /// </summary>
        /// <param name="id">Идентификатор блюда</param>
        /// <returns>Найденное блюдо</returns>
        public Dish GetDishById(int id)
        {
            return _repository.ReadById(id);
        }

        /// <summary>
        /// Обновляет данные о блюде
        /// </summary>
        /// <param name="id">Идентификатор обновляемого блюда</param>
        /// <param name="name">Новое наименование (опционально)</param>
        /// <param name="ingredients">Новые ингредиенты (опционально)</param>
        /// <param name="timeForPreparing">Новое время приготовления (опционально)</param>
        /// <param name="calories">Новая калорийность (опционально)</param>
        /// <param name="cuisine">Новый тип кухни (опционально)</param>
        /// <param name="price">Новая цена (опционально)</param>
        /// <returns>успех/неудача</returns>
        public bool UpdateDish(int id, string name, string ingredients = null,
            int? timeForPreparing = null, int? calories = null, Cuisine? cuisine = null,
            double? price = null)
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

        /// <summary>
        /// Словарь значений для видов кухонь: используется для бизнес-функции из 1-ой лабубы
        /// </summary>
        /// <returns>Словарь для группировки/returns>
        public Dictionary<Cuisine, List<Dish>> GroupDishesByCuisine()
        {
            return _repository.ReadAll()
                .GroupBy(d => d.Cuisine)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        /// <summary>
        /// Находит все блюда, в ингредиентах которых содержится указанный фрагмент текста
        /// (Совпадения в строке => выводит блюдо)
        /// </summary>
        /// <param name="ingredientFragment">Фрагмент названия ингредиента</param>
        /// <returns>Список подходящих блюд</returns>
        public List<Dish> FindDishesByIngredient(string ingredientFragment)
        {
            if (string.IsNullOrWhiteSpace(ingredientFragment))
                return [];

            string normalized = ingredientFragment.Trim().ToLowerInvariant();
            return _repository.ReadAll()
                .Where(d => d.Ingredients != null &&
                            d.Ingredients.ToLowerInvariant().Contains(normalized))
                .ToList();
        }
    }
}