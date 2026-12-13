using NekoBL;
using NekoModel;
using NekoShared;
using NekoTaliaRemake_WinForms;

namespace NekoPresenter
{
    /// <summary>
    /// Presenter — связующее звено между View и Model
    /// </summary>
    public class ViewPresenter
    {
        private readonly IView _view;
        private readonly IBusinessLogic _model;
        private List<Dish> _allDishesCache;

        /// <summary>
        /// Инициализирует Presenter с заданными View и Model
        /// </summary>
        /// <param name="view"> Представление (реализует IView) </param>
        /// <param name="model"> Бизнес-логика (реализует IBusinessLogic) </param>
        public ViewPresenter(IView view, IBusinessLogic model)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _model = model ?? throw new ArgumentNullException(nameof(model));

            _view.AddDishEvent += OnAddDish;
            _view.EditDishEvent += OnEditDish;
            _view.DeleteDishEvent += OnDeleteDish;
            _view.ShowInstructionEvent += () => new InstructionForm().ShowDialog();
            _view.FilterByCuisineEvent += OnFilterByCuisine;
            _view.SearchByIngredientEvent += OnSearchByIngredient;

            _model.DataChanged += dishes =>
            {
                _allDishesCache = dishes.ToList();
                RedrawFiltered();
            };

            RedrawFiltered();
        }

        private string _currentSearch = "";
        private int _currentCuisineFilter = 0;

        /// <summary>
        /// Метод для отрисовки сведений от модели
        /// </summary>
        /// 
        private void RedrawFiltered()
        {
            IEnumerable<Dish> result = _allDishesCache ?? _model.GetAllDishes();

            if (!string.IsNullOrWhiteSpace(_currentSearch))
            {
                result = _model.FindDishesByIngredient(_currentSearch);
            }

            if (_currentCuisineFilter > 0)
            {
                var targetCuisine = (Cuisine)_currentCuisineFilter;
                result = result.Where(d => d.Cuisine == targetCuisine);
            }

            var dtos = result.Select(d => new DishEventArgs
            {
                ID = d.ID,
                Name = d.Name,
                Ingredients = d.Ingredients,
                TimeForPreparing = d.TimeForPreparing,
                Calories = d.Calories,
                CuisineCode = d.Cuisine switch
                {
                    Cuisine.Японская => 0,
                    Cuisine.Итальянская => 1,
                    Cuisine.Французская => 2,
                    Cuisine.Молекулярная => 3,
                    Cuisine.Другое => 4,
                    _ => 4,
                },
                Price = d.Price
            }).ToList();

            _view.RedrawForm(dtos);
        }

        /// <summary>
        /// Метод для обновления списка блюд в соответствии с фильтром по кухне
        /// </summary>
        /// <param name="cuisineCode"> Введенный код кухни </param>
        private void OnFilterByCuisine(int cuisineCode)
        {
            _currentCuisineFilter = cuisineCode;
            RedrawFiltered();
        }

        /// <summary>
        /// Метод для поиска по ингредиентам
        /// </summary>
        /// <param name="ingredient"> Строка, вводимая пользователем </param>
        private void OnSearchByIngredient(string ingredient)
        {
            _currentSearch = ingredient?.Trim() ?? "";
            RedrawFiltered();
        }

        /// <summary>
        /// Обработчик события добавления блюда
        /// </summary>
        /// <param name="dto"></param>
        private void OnAddDish(DishEventArgs dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Ingredients)) return;
            

            var cuisine = dto.CuisineCode switch
            {
                0 => Cuisine.Японская,
                1 => Cuisine.Итальянская,
                2 => Cuisine.Французская,
                3 => Cuisine.Молекулярная,
                4 => Cuisine.Другое,
                _ => Cuisine.Другое,
            };

            if (dto.Price < 0 || dto.TimeForPreparing <= 0 || dto.Calories < 0) return;

            _model.CreateDish(dto.Name, dto.Price, dto.Ingredients,
                dto.TimeForPreparing, dto.Calories, cuisine);
        }

        /// <summary>
        /// Обработчик события редактирования блюда
        /// </summary>
        /// <param name="dto"></param>
        private void OnEditDish(DishEventArgs dto)
        {
            var cuisine = dto.CuisineCode switch
            {
                0 => Cuisine.Японская,
                1 => Cuisine.Итальянская,
                2 => Cuisine.Французская,
                3 => Cuisine.Молекулярная,
                4 => Cuisine.Другое,
                _ => Cuisine.Другое,
            };

            _model.UpdateDish(dto.ID, dto.Name, dto.Ingredients,
                dto.TimeForPreparing, dto.Calories, cuisine, dto.Price);
        }

        /// <summary>
        /// Обработчик события удаления блюда по айди
        /// </summary>
        /// <param name="id"> Уникальный идентификатор </param>
        private void OnDeleteDish(int id) => _model.DeleteDish(id);
    }
}