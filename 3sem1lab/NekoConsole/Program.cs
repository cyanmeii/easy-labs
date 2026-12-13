using NekoLogic;

namespace NekoConsole
{
    internal class Program
    {
        /// <summary>
        /// использование функционала бизнес-логики, сведений о модели
        /// </summary>
        static void Main(string[] args)
        {
            var logic = new BusinessLogic();

            while (true)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                ChangeColor("🍽️ Добро пожаловать в ресторан \"ネコタリア\"! Желаете взглянуть на меню?", ConsoleColor.Cyan);
                ChangeColor("                                \"Nekotalia\"", ConsoleColor.DarkGray);

                ChangeColor("Выберите одно из действий ниже:", ConsoleColor.Green);
                Console.WriteLine("\n1.\tПосмотреть все блюда" +
                                  "\n2.\tДобавить блюдо" +
                                  "\n3.\tУдалить блюдо" +
                                  "\n4.\tИзменить блюдо" +
                                  "\n5.\tСгруппированное меню" +
                                  "\n6.\tПоиск блюд по ингредиентам" +
                                  "\n7.\tВыход");
                int clientAnswer = ConverterInt(Console.ReadLine());

                switch (clientAnswer)
                {
                    case 1:
                        Console.Clear();
                        ShowAllDishes(logic);
                        break;
                    case 2:
                        Console.Clear();
                        AddDish(logic);
                        break;
                    case 3:
                        Console.Clear();
                        DeleteDish(logic);
                        break;
                    case 4:
                        Console.Clear();
                        UpdateDish(logic);
                        break;
                    case 5:
                        Console.Clear();
                        ShowGroupedMenu(logic);
                        break;
                    case 6:
                        Console.Clear();
                        SearchByIngredient(logic);
                        break;
                    case 7:
                        Console.Clear();
                        ChangeColor("さようなら!", ConsoleColor.Cyan);
                        ChangeColor("До свидания!", ConsoleColor.DarkGray);
                        return;
                    default:
                        ChangeColor("Неверный ввод. Попробуйте ещё раз", ConsoleColor.Red);
                        break;
                }
                ReturningToMainMenu();
            }
        }

        /// <summary>
        /// показ всех блюд при помощи бизнес-логики
        /// </summary>
        /// <param name="logic">бизнес-логика и модель</param>
        static void ShowAllDishes(BusinessLogic logic)
        {
            var dishes = logic.GetAllDishes();

            if (dishes.Count == 0)
            {
                ChangeColor("Меню пусто", ConsoleColor.Yellow);
                return;
            }

            Console.Clear();
            ChangeColor("Доступное меню:", ConsoleColor.Cyan);
            foreach (var d in dishes)
            {
                ChangeColor($"ID: {d.ID}: {d.Name}", ConsoleColor.Blue);
                Console.WriteLine($"Кухня: {d.Cuisine}" + 
                    $"\nЦена: {d.Price} ₽" +
                    $"\nИнгредиенты: {d.Ingredients}" +
                    $"\nВремя приготовления: {d.TimeForPreparing} мин" + 
                    $"\nКалорийность: {d.Calories} ккал\n");
                Console.WriteLine(new string('-', 15));
            }
        }

        /// <summary>
        /// добавление блюда в общий список
        /// </summary>
        /// <param name="logic">бизнес-логика и модель</param>
        static void AddDish(BusinessLogic logic)
        {
            Console.Clear ();
            ChangeColor("Добавление параметров желаемого блюда в меню:", ConsoleColor.Magenta);
            try
            {
                Console.Write("Название:");
                string name = InputSymbols(Console.ReadLine());

                Console.Write("Цена (₽):");
                double price = ConverterDouble(Console.ReadLine());

                Console.Write("Ингредиенты:");
                string ingredients = InputSymbols(Console.ReadLine());

                Console.Write("Время приготовления (мин, целое число):");
                int time = ConverterInt(Console.ReadLine());

                Console.Write("Калорийность (ккал):");
                int calories = ConverterInt(Console.ReadLine());

                Console.WriteLine("Выберите тип кухни:");
                var cuisines = Enum.GetValues<Cuisine>();
                for (int i = 0; i < cuisines.Length; i++)
                {
                    Console.WriteLine($"{i+1}\t{cuisines[i]}");
                }
                int cuisineIndex = ConverterInt(Console.ReadLine());

                Cuisine cuisine;
                switch (cuisineIndex)
                {
                    case 1:
                        cuisine = Cuisine.Японская;
                        break;
                    case 2:
                        cuisine = Cuisine.Итальянская;
                        break;
                    case 3:
                        cuisine = Cuisine.Французская;
                        break;
                    case 4:
                        cuisine = Cuisine.Молекулярная;
                        break;
                    default:
                        cuisine = Cuisine.Другое;
                        break;
                }                    

                var dish = logic.CreateDish(name, price, ingredients, time, calories, cuisine);

                ChangeColor($"Блюдо \"{dish.Name}\" добавлено с ID {dish.ID}.", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                ChangeColor($"Ошибка, попробуйте ещё раз.", ConsoleColor.Red);
            }
        }

        /// <summary>
        /// удаление блюда при помощи бизнес-логики
        /// </summary>
        /// <param name="logic">бизнес-логика и модель</param>
        static void DeleteDish(BusinessLogic logic)
        {
            Console.Write("Введите ID блюда для удаления: ");
            int id = ConverterInt(Console.ReadLine());

            var dish = logic.GetDishById(id);

            if (dish == null)
            {
                ChangeColor("Блюдо с таким ID не существует", ConsoleColor.Red);
                return;
            }

            ChangeColor($"Вы уверены, что хотите удалить:\n  \"{dish.Name}\"? \n(1 - да\t2 - нет)", ConsoleColor.Red);
            string confirm = Console.ReadLine()?.Trim().ToLower();
            if (confirm == "y" || confirm == "yes" || confirm == "да" || confirm == "1")
            {
                if (logic.DeleteDish(id))
                {
                    ChangeColor("Блюдо успешно удалено", ConsoleColor.Green);
                }
                else
                {
                    ChangeColor("Операция по удалению прошла неуспешно", ConsoleColor.Red);
                }
            }
            else
            {
                ChangeColor("Операция отменена из-за некорректного ввода символов", ConsoleColor.Yellow);
            }
            
        }

        /// <summary>
        /// обновление информации о блюде при помощи бизнес-логики
        /// </summary>
        /// <param name="logic">бизнес-логика и модель</param>
        static void UpdateDish(BusinessLogic logic)
        {
            Console.Write("Введите ID блюда для изменения:");
            int id = ConverterInt(Console.ReadLine());

            var dish = logic.GetDishById(id);

            if (dish == null)
            {
                ChangeColor("Блюдо не найдено", ConsoleColor.Red);
                return;
            }

            Console.WriteLine($"Текущее название: {dish.Name}\nНовое название (оставьте пустым, чтобы не менять):");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = null;

            Console.Write($"Текущая цена: {dish.Price}₽. Новая цена:");
            string priceNew = Console.ReadLine();
            double? price = string.IsNullOrWhiteSpace(priceNew) ? null : ConverterDouble(priceNew);

            Console.Write($"Текущие ингредиенты: {dish.Ingredients}. Новые:");
            string ingredients = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ingredients)) ingredients = null;

            Console.Write($"Текущее время: {dish.TimeForPreparing} мин. Новое:");
            string timeSNew = Console.ReadLine();
            int? time = string.IsNullOrWhiteSpace(timeSNew) ? null : ConverterInt(timeSNew);

            Console.Write($"Текущая калорийность: {dish.Calories} ккал. Новая:");
            string calNew = Console.ReadLine();
            int? calories = string.IsNullOrWhiteSpace(calNew) ? null : ConverterInt(calNew);

            if (logic.UpdateDish(id, name, ingredients, time, calories, null, price))
                ChangeColor("Блюдо обновлено.\nМожете проверить в общем меню или поиске по блюдам.", ConsoleColor.Green);
            else
                ChangeColor("Не удалось обновить блюдо.\nПовторите попытку позднее", ConsoleColor.Red);
        }

        /// <summary>
        /// вывод меню с разделениями на кухни
        /// </summary>
        /// <param name="logic">бизнес-логика и модель</param>
        static void ShowGroupedMenu(BusinessLogic logic)
        {
            var groups = logic.GroupDishesByCuisine();
            if (groups.Count == 0)
            {
                ChangeColor("Меню пусто.", ConsoleColor.Yellow);
                return;
            }

            ChangeColor("Меню, отобранное по кухням:", ConsoleColor.Cyan);
            foreach (var group in groups)
            {
                Console.WriteLine($"\n--- {group.Key} ---");
                foreach (var dish in group.Value)
                {
                    Console.WriteLine($"-\t{dish.Name}\t—\t{dish.Price}₽");
                }
            }
        }

        /// <summary>
        /// Поиск по совпадению слов из меню
        /// </summary>
        /// <param name="logic">бизнес-логика и модель</param>
        static void SearchByIngredient(BusinessLogic logic)
        {
            Console.Write("Введите ингредиент для поиска: ");
            string ingredient = InputSymbols(Console.ReadLine());

            var results = logic.FindDishesByIngredient(ingredient);
            if (results.Count == 0)
            {
                ChangeColor("Ничего не найдено, попробуйте ещё раз", ConsoleColor.Red);
                return;
            }

            ChangeColor($"Найдено {results.Count} блюд:", ConsoleColor.Green);
            foreach (var dish in results)
            {
                Console.WriteLine($"{dish.ID} - {dish.Name} ({dish.Cuisine} кухня) — {dish.Price} ₽");
            }
        }

        /// <summary>
        /// метод для проверки строки на пустоту
        /// </summary>
        /// <param name="s">введенная пользователем строка</param>
        public static string InputSymbols(string s)
            {
                while (true)
                {
                    if (!string.IsNullOrEmpty(s)) return s;
                    else
                    {
                        Console.Clear();
                        ChangeColor("Введите хоть что-то, пожалуйста:", ConsoleColor.Red);
                        s = Console.ReadLine();
                    }
                }
            }

        /// <summary>
            /// Метод, переводящий string в int
            /// </summary>
            /// <param name="input">Строка, переводимая в число</param>
            /// <returns>int-число</returns>
        public static int ConverterInt(string input)
            {
                input = InputSymbols(input);
                while (true)
                {
                    if (int.TryParse(input, out int number))
                    {
                        try
                        {
                            int newNumber = number;
                            return newNumber;
                        }
                        catch
                        {
                        ChangeColor("Введите корректное целое положительное число:", ConsoleColor.Red);
                        input = Console.ReadLine();
                        }
                    }
                    else
                    {
                        ChangeColor("Введите корректное целое положительное число:", ConsoleColor.Red);
                        input = Console.ReadLine();
                    }
            }
            }

        /// <summary>
            /// метод, переводящий string в double
            /// </summary>
            /// <param name="input">строка, переводимая в число</param>
            /// <returns>double-число</returns>
        public static double ConverterDouble(string input)
            {
                input = InputSymbols(input);
                while (true)
                {
                    if (double.TryParse(input, out double number))
                    {
                        try
                        {
                            double newNumber = number;
                            return newNumber;
                        }
                        catch
                        {
                            ChangeColor("Введите корректную неотрицательную десятичную величину:", ConsoleColor.Red);
                            input = Console.ReadLine();
                        }
                    }
                    else
                    {
                        ChangeColor("Введите корректную неотрицательную десятичную величину:", ConsoleColor.Red);
                        input = Console.ReadLine();
                    }
                }
            }

        /// <summary>
            /// Метод для вывода строки с указанным цветом текста
            /// </summary>
            /// <param name="text">Текст для вывода</param>
            /// <param name="color">Цвет текста</param>
        public static void ChangeColor(string text, ConsoleColor color)
            {
                Console.ForegroundColor = color;
                Console.WriteLine(text);
                Console.ResetColor();
            }

        /// <summary>
        /// метод, возвращающий в основное меню
        /// </summary>
        public static void ReturningToMainMenu()
        {
            ChangeColor("Введите enter, чтобы вернуться на главный экран...", ConsoleColor.DarkGray);
            Console.ReadKey();
            Console.Clear();
        }
    }
}
