namespace NekoShared
{
    /// <summary>
    /// Интерфейс представления в архитектуре MVP
    /// определяет взаимодействие вьюхи и презентера,
    /// помогает избежать циклических ссылок
    /// </summary>
    public interface IView
    {
        /// <summary>
        /// Событие добавления блюда
        /// </summary>
        event Action<DishEventArgs> AddDishEvent;

        /// <summary>
        /// Событие редактирования блюда
        /// </summary>
        event Action<DishEventArgs> EditDishEvent;

        /// <summary>
        /// Событие удаления блюда (по айди)
        /// </summary>
        event Action<int> DeleteDishEvent;

        /// <summary>
        /// Событие для фильтрации по выбранной кухне (айди кухни)
        /// </summary>
        event Action<int> FilterByCuisineEvent;

        /// <summary>
        /// Событие для поиска по ингредиенту (фрагмент = введенная строка)
        /// </summary>
        event Action<string> SearchByIngredientEvent;

        /// <summary>
        /// Событие открытия формы инструкции
        /// </summary>
        event Action ShowInstructionEvent;

        /// <summary>
        /// Событие открытия формы вспомогательной
        /// </summary>
        event Action ShowReportEvent;

        /// <summary>
        /// Метод перерисовки формы
        /// </summary>
        /// <param name="dishes"> Список блюд в виде DTO для отображения </param>
        void RedrawForm(IEnumerable<DishEventArgs> dishes);
    }
}