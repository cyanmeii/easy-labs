using NekoShared;

namespace NekoConsole
{
    /// <summary>
    /// Пассивная консольная вьюха
    /// </summary>
    public class ConsoleView : IView
    {
        /// <summary>
        /// Перечень необходимых для MVP событий
        /// </summary>
        public event Action<DishEventArgs> AddDishEvent = delegate { };
        public event Action<DishEventArgs> EditDishEvent = delegate { };
        public event Action<int> DeleteDishEvent = delegate { };
        public event Action ShowInstructionEvent = delegate { };
        public event Action ShowReportEvent = delegate { };
        public event Action<int> FilterByCuisineEvent = delegate { };
        public event Action<string> SearchByIngredientEvent = delegate { };

        /// <summary>
        /// Текущий список блюд
        /// </summary>
        private List<DishEventArgs> _currentDishes = new();

        /// <summary>
        /// Запуск консоли через презентер
        /// </summary>
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                Console.OutputEncoding = System.Text.Encoding.UTF8;

                ChangeColor("Добро пожаловать в ресторан \"ネコタリア\"!", ConsoleColor.Green);
                ChangeColor("                            \"Nekotalia\"", ConsoleColor.DarkGray);
                ChangeColor("\nВыберите действие:", ConsoleColor.Green);

                Console.WriteLine("\n1. Посмотреть все блюда" +
                    "\n2. Добавить блюдо" +
                    "\n3. Удалить блюдо" +
                    "\n4. Изменить блюдо" +
                    "\n5. Сгруппированное меню" +
                    "\n6. Поиск по ингредиентам" +
                    "\n7. Инструкция" +
                    "\n8. Выход");

                int choice = ReadChoice();
                HandleChoice(choice);
            }
        }

        /// <summary>
        /// Метод для считывания выбора в меню (ограниченное количество попыток - ибо нефиг все время не туда тыкать)
        /// </summary>
        /// <returns> Или выбор пользователя, или конец рабочего процесса </returns>
        private int ReadChoice()
        {
            int MAX_ATTEMPTS = 5;

            while (MAX_ATTEMPTS != 0)
            {
                Console.Write("\nВаш выбор:");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int result) && result >= 1 && result <= 8)
                {
                    return result;
                }

                MAX_ATTEMPTS--;

                ChangeColor($"Ошибка! Скоро свернем лавочку, если не начнете вводить числа от 1 до 8!", ConsoleColor.Yellow);

                if (MAX_ATTEMPTS == 1)
                {
                    ChangeColor("Последний раз предупреждаю!", ConsoleColor.Red);
                }
            }

            Console.Clear();
            ChangeColor("Превышено количество попыток! Кчау!", ConsoleColor.Red);
            Environment.Exit(0);
            return 0;
        }

        /// <summary>
        /// Метод для обработки ввода пользователя
        /// </summary>
        /// <param name="choice"> Число, введенное пользователем </param>
        private void HandleChoice(int choice)
        {
            switch (choice)
            {
                case 1:
                    ShowAllDishes();
                    break;
                case 2:
                    AddDish();
                    break;
                case 3:
                    DeleteDish();
                    break;
                case 4:
                    UpdateDish();
                    break;
                case 5:
                    ShowGroupedMenu();
                    break;
                case 6:
                    SearchByIngredient();
                    break;
                case 7:
                    ShowInstructionEvent?.Invoke();
                    break;
                case 8:
                    Exit();
                    Environment.Exit(0);
                    break;
                default:
                    Exit();
                    Environment.Exit(0);
                    break;
            }
            WaitForEnter();
        }

        /// <summary>
        /// Метод для вывода прощания
        /// </summary>
        private void Exit()
        {
            Console.Clear();
            ChangeColor("さようなら!", ConsoleColor.Cyan);
            ChangeColor("До свидания!", ConsoleColor.DarkGray);
        }

        /// <summary>
        /// Метод для вывода подписи ожижания ввода (подсказка для пользователя)
        /// </summary>
        private void WaitForEnter()
        {
            ChangeColor("\nНажмите Enter для возврата в меню...", ConsoleColor.DarkGray);
            Console.ReadLine();
        }

        /// <summary>
        /// Метод для перерисовки содержимого списка блюд
        /// </summary>
        /// <param name="dishes"> Список блюд - используем ДТО </param>
        public void RedrawForm(IEnumerable<DishEventArgs> dishes)
        {
            _currentDishes = dishes.ToList();
        }

        /// <summary>
        /// Метод для показа всех блюд
        /// </summary>
        public void ShowAllDishes()
        {
            if (_currentDishes.Count == 0)
            {
                ChangeColor("Меню пусто", ConsoleColor.Yellow);
                return;
            }

            ChangeColor("Доступное меню:", ConsoleColor.Cyan);

            foreach (var d in _currentDishes)
            {
                ChangeColor($"ID: {d.ID}: {d.Name}", ConsoleColor.Blue);
                Console.WriteLine
                    ($"Кухня: {GetCuisineName(d.CuisineCode)}" +
                    $"\nЦена: {d.Price} ₽" +
                    $"\nИнгредиенты: {d.Ingredients}" +
                    $"\nВремя приготовления: {d.TimeForPreparing} мин" +
                    $"\nКалорийность: {d.Calories} ккал\n");
                Console.WriteLine(new string('-', 15));
            }
        }

        /// <summary>
        /// Метод для добавления блюда: сбор данных + триггер событие
        /// </summary>
        public void AddDish()
        {
            ChangeColor("Добавление нового блюда в меню:", ConsoleColor.Magenta);

            Console.Write("Название:");
            string name = InputSymbols(Console.ReadLine());

            Console.Write("Цена (₽):");
            decimal price = ConverterDecimal(Console.ReadLine());

            Console.Write("Ингредиенты:");
            string ingredients = InputSymbols(Console.ReadLine());

            Console.Write("Время приготовления (минуты, целое число):");
            int time = ConverterInt(Console.ReadLine());

            Console.Write("Калорийность (целое число):");
            int calories = ConverterInt(Console.ReadLine());

            Console.WriteLine("Выберите тип кухни:");
            Console.WriteLine("1. Японская\n2. Итальянская\n3. Французская\n4. Молекулярная\n5. Другое");
            int cuisineIndex = ConverterInt(Console.ReadLine());

            int cuisineCode = cuisineIndex switch
            {
                1 => 0,
                2 => 1,
                3 => 2,
                4 => 3,
                _ => 4
            };

            AddDishEvent?.Invoke(new DishEventArgs
            {
                Name = name,
                Price = price,
                Ingredients = ingredients,
                TimeForPreparing = time,
                Calories = calories,
                CuisineCode = cuisineCode
            });

            ChangeColor("Данные отправлены на обработку. Проверьте меню после обновления!", ConsoleColor.Green);
        }

        /// <summary>
        /// Метод для удаления блюда: логика представления + триггер события
        /// </summary>
        public void DeleteDish()
        {
            Console.Write("Введите ID блюда для удаления: ");
            int id = ConverterInt(Console.ReadLine());

            var dish = _currentDishes.FirstOrDefault(d => d.ID == id);

            if (dish == null)
            {
                ChangeColor("Блюдо с таким ID не существует", ConsoleColor.Red);
                return;
            }

            ChangeColor($"Вы уверены, что хотите удалить:\n  \"{dish.Name}\"? \n(1 - да\t2 - нет)", ConsoleColor.Red);

            string confirm = Console.ReadLine()?.Trim().ToLower();

            var validConfirmations = new[] { "1", "да", "yes", "y", "конечно", "ага" };

            if (validConfirmations.Contains(confirm))
            {
                DeleteDishEvent?.Invoke(id);
                ChangeColor("Запрос на удаление отправлен.", ConsoleColor.Green);
            }
            else ChangeColor("Операция отменена.", ConsoleColor.Yellow);
        }

        /// <summary>
        /// Метод обновления блюда: логика представления + триггер события
        /// </summary>
        public void UpdateDish()
        {
            Console.Write("Введите ID блюда для изменения:");
            int id = ConverterInt(Console.ReadLine());

            var dish = _currentDishes.FirstOrDefault(d => d.ID == id);

            if (dish == null)
            {
                ChangeColor("Блюдо не найдено", ConsoleColor.Red);
                return;
            }

            Console.WriteLine($"Текущее название: {dish.Name}\nНовое (оставьте пустым, чтобы не менять):");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = null;

            Console.Write($"Текущая цена: {dish.Price}₽.\nНовая (оставьте пустым, чтобы не менять):");
            string priceNew = Console.ReadLine();
            decimal? price = string.IsNullOrWhiteSpace(priceNew) ? null : (decimal?)ConverterDecimal(priceNew);

            Console.Write($"Текущие ингредиенты: {dish.Ingredients}.\nНовые (оставьте пустым, чтобы не менять):");
            string ingredients = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ingredients)) ingredients = null;

            Console.Write($"Текущее время: {dish.TimeForPreparing} мин.\nНовое (оставьте пустым, чтобы не менять):");
            string timeSNew = Console.ReadLine();
            int? time = string.IsNullOrWhiteSpace(timeSNew) ? null : (int?)ConverterInt(timeSNew);

            Console.Write($"Текущая калорийность: {dish.Calories} ккал.\nНовая (оставьте пустым, чтобы не менять):");
            string calNew = Console.ReadLine();
            int? calories = string.IsNullOrWhiteSpace(calNew) ? null : (int?)ConverterInt(calNew);

            Console.WriteLine($"Текущая кухня: {GetCuisineName(dish.CuisineCode)} \nНовая кухня (оставьте пустым, чтобы не менять):");
            string cuisineInput = Console.ReadLine();

            int? cuisineCode = null;
            if (!string.IsNullOrWhiteSpace(cuisineInput))
            {
                int choice = ConverterInt(cuisineInput);
                cuisineCode = choice switch
                {
                    1 => 0,
                    2 => 1,
                    3 => 2,
                    4 => 3,
                    _ => 4
                };
            }

            EditDishEvent?.Invoke(new DishEventArgs
            {
                ID = id,
                Name = name ?? dish.Name,
                Price = price ?? dish.Price,
                Ingredients = ingredients ?? dish.Ingredients,
                TimeForPreparing = time ?? dish.TimeForPreparing,
                Calories = calories ?? dish.Calories,
                CuisineCode = cuisineCode ?? dish.CuisineCode
            });

            ChangeColor("Данные отправлены на обновление. Проверьте меню после обновления.", ConsoleColor.Green);
        }

        /// <summary>
        /// Группировка по кухням
        /// </summary>
        public void ShowGroupedMenu()
        {
            Console.Clear();
            ChangeColor("Выберите тип кухни для фильтрации:", ConsoleColor.Cyan);
            Console.WriteLine(
                "0. Все кухни\n" +
                "1. Японская\n" +
                "2. Итальянская\n" +
                "3. Французская\n" +
                "4. Молекулярная\n" +
                "5. Другое\n" +
                "9. Вернуться в главное меню");

            int cuisineCode = ReadCuisineChoice();
            if (cuisineCode == 9) return;
            FilterByCuisineEvent?.Invoke(cuisineCode);

            ChangeColor("Фильтр применён. Данные обновлены.", ConsoleColor.Green);
            ChangeColor("(Если хотите вернуть полный список - выберите при повторной фильтрации 0)", ConsoleColor.Gray);
        }

        /// <summary>
        /// Метод, который считывает выбор кухни (без бесконечного цикла)
        /// </summary>
        /// <returns> Код кухни (0-5) или возврат в меню </returns>
        private int ReadCuisineChoice()
        {
            int MAX_ATTEMPTS = 3;

            while (MAX_ATTEMPTS != 0)
            {
                Console.Write("\nВаш выбор: ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    ChangeColor("Ввод не может быть пустым!", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                    continue;
                }
                if (input == "9") return 9; MAX_ATTEMPTS--;

                if (int.TryParse(input, out int choice))
                {
                    if (choice >= 0 && choice <= 5)
                        return choice;

                    ChangeColor("Введите число от 0 до 5!", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }
                else
                {
                    ChangeColor("Введите корректное число!", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }
            }

            ChangeColor("Слишком много ошибок. Возврат в главное меню...", ConsoleColor.Red);
            return 9;
        }

        /// <summary>
        /// Метод для поиска блюд по ингредиентам
        /// </summary>
        public void SearchByIngredient()
        {
            Console.Write("\nВведите ингредиент для поиска: ");
            string ingredient = InputSymbols(Console.ReadLine()).Trim();
            SearchByIngredientEvent?.Invoke(ingredient);
            ChangeColor("Поиск выполнен. Результаты обновлены.", ConsoleColor.Green);
        }

        /// <summary>
        /// Метод для проверки на пустоту
        /// </summary>
        /// <param name="input"> Введенная строка </param>
        /// <returns></returns>
        public string InputSymbols(string input)
        {
            int MAX_ATTEMPTS = 3;

            if (!string.IsNullOrWhiteSpace(input)) return input;

            while (MAX_ATTEMPTS != 0)
            {
                Console.Write("Ваш ввод: ");
                input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input)) return input;

                MAX_ATTEMPTS--;
            }

            Console.Clear();
            ChangeColor("Превышено количество попыток ввода!", ConsoleColor.Red);
            Console.ReadLine();
            return "бебебе";
        }

        /// <summary>
        /// Метод для проверки на ввод целочисленного значения с лимитом попыток
        /// </summary>
        /// <param name="input"> Строка, переводимая в число </param>
        /// <returns> Целое положительное число или 0 при превышении лимита попыток </returns>
        public int ConverterInt(string input)
        {
            int MAX_ATTEMPTS = 3;
            input = InputSymbols(input?.Trim() ?? string.Empty);

            while (MAX_ATTEMPTS != 0)
            {
                if (int.TryParse(input, out int number))
                {
                    if (number >= 0) return number;
                    ChangeColor("Число не может быть отрицательным!", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }
                else if (string.IsNullOrEmpty(input))
                {
                    ChangeColor("Поле не может быть пустым!", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }
                else
                {
                    ChangeColor("Ошибка формата! Введите целое число\n(пример: 15 или 120):", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }

                Console.Write($"Повторите ввод (внимательно: целочисленное значение): ");
                input = Console.ReadLine()?.Trim() ?? string.Empty;
            }

            Console.Clear();
            ChangeColor($"Превышено количество попыток ({MAX_ATTEMPTS}).", ConsoleColor.Red);
            return 1;
        }

        /// <summary>
        /// Метод для проверки ввода числа, переводимого в десятичный (int тоже принимается на вход)
        /// </summary>
        /// <param name="input"> Вводимая пользователем цена </param>
        /// <returns> Число в decimal </returns>
        public decimal ConverterDecimal(string input)
        {
            int MAX_ATTEMPTS = 3;

            input = InputSymbols(input?.Trim() ?? string.Empty);

            while (MAX_ATTEMPTS != 0)
            {
                if (decimal.TryParse(input, out decimal number))
                {
                    if (number >= 0) return number;
                    ChangeColor("Цена не может быть отрицательной!", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }
                else if (string.IsNullOrEmpty(input))
                {
                    ChangeColor("Поле не может быть пустым!", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }
                else
                {
                    ChangeColor("Ошибка формата! Используйте цифры и разделитель" +
                        "\n(пример: 120.50 или 120,50):", ConsoleColor.Red);
                    MAX_ATTEMPTS--;
                }

                Console.Write("Повторите ввод: ");
                input = Console.ReadLine()?.Trim() ?? string.Empty;
            }

            ChangeColor($"Превышено количество попыток ({MAX_ATTEMPTS})." +
                $"\nУстановлено значение по умолчанию: 0", ConsoleColor.Yellow);
            return 0;
        }

        /// <summary>
        /// Метод для цветного вывода текста определенной строки
        /// </summary>
        /// <param name="text"> Выводимый текст </param>
        /// <param name="color"> Заданный цвет </param>
        public void ChangeColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        /// <summary>
        /// Метод для конвертации кодификатора кухни в вид кухни
        /// </summary>
        /// <param name="code"> Введеный пользователем код кухни </param>
        /// <returns> Тип кухни (строковый) </returns>
        private string GetCuisineName(int code)
        {
            return code switch
            {
                0 => "Японская",
                1 => "Итальянская",
                2 => "Французская",
                3 => "Молекулярная",
                _ => "Другое"
            };
        }
    }
}