using NekoBL;
using NekoConsole;
using NekoDAL;
using NekoModel;
using NekoPresenter;
using NekoTaliaRemake_WinForms;
using Ninject;
using System.Text;

namespace NekoApp
{
    /// <summary>
    /// Точка входа в решение
    /// </summary>
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "NekoTalia Remake";
            EnsureDatabaseInitialized();

            while (true)
            {
                ShowMainMenu();
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        RunWinForms();
                        break;
                    case "2":
                        RunConsole();
                        break;
                    case "3":
                        Environment.Exit(0);
                        break;
                    default:
                        ShowErrorMessage("Неверно!");
                        break;
                }
            }

        }


        /// <summary>
        /// Отображает главное меню
        /// </summary>
        private static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("NekoTalia - Выберите представление\n\n1. WinForms (графическое)\n2. Консоль (текстовое)\n3. Выход\n\nВведите номер: ");
            Console.ResetColor();
        }

        /// <summary>
        /// Метод, который запускает графическое представление
        /// </summary>
        private static void RunWinForms()
        {
            Console.Clear();
            Console.WriteLine("Инициализация WinForms...");

            try
            {
                IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
                IBusinessLogic model = ninjectKernel.Get<IBusinessLogic>();

                var view = new NekoDishes();
                var presenter = new ViewPresenter(view, model);
                Starter.StartForm(view);
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Ошибка запуска WinForms!");
                WaitForUser();
            }
        }

        /// <summary>
        /// Метод, который запускает текстовое представление
        /// </summary>
        private static void RunConsole()
        {
            Console.Clear();
            Console.WriteLine("Инициализация консоли...");

            try
            {
                IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
                IBusinessLogic model = ninjectKernel.Get<IBusinessLogic>();

                var consoleView = new ConsoleView();
                var consolePresenter = new ViewPresenter(consoleView, model);
                consoleView.Run();
            }
            catch (Exception ex)
            {
                ShowErrorMessage("Ошибка запуска консоли!");
                WaitForUser();
            }
        }

        /// <summary>
        /// Метод, который сообщение об ошибке красным цветом
        /// </summary>
        /// <param name="message">Текст ошибки</param>
        private static void ShowErrorMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nОшибка: {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Метод, выводящий возврат в меню красиво
        /// </summary>
        private static void WaitForUser()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nНажмите Enter для возврата в меню..");
            Console.ResetColor();
            Console.ReadLine();
        }

        private static void EnsureDatabaseInitialized()
        {
            try
            {
                IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
                IBusinessLogic model = ninjectKernel.Get<IBusinessLogic>();

                Console.WriteLine("База данных успешно инициализирована");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nОшибка инициализации БД: {ex.Message}");
                Console.WriteLine($"   Внутреннее исключение: {ex.InnerException?.Message}");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nПопробуйте:");
                Console.WriteLine("1. Закройте все экземпляры Visual Studio");
                Console.WriteLine("2. Удалите папку appdata в проекте");
                Console.WriteLine("3. Запустите приложение заново");
                Console.ResetColor();

                Environment.Exit(1);
            }
        }
    }
}