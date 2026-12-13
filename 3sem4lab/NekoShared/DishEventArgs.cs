namespace NekoShared
{
    /// <summary>
    /// DTO
    /// </summary>
    public class DishEventArgs : EventArgs
    {
        /// <summary>
        /// Уникальный идентификатор блюда
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// Наименование блюда
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Строка с ингредиентами блюда
        /// </summary>
        public string Ingredients { get; set; }

        /// <summary>
        /// Количество минут для приготовления блюда
        /// </summary>
        public int TimeForPreparing { get; set; }

        /// <summary>
        /// Калорийность блюда
        /// </summary>
        public int Calories { get; set; }

        /// <summary>
        /// Кодификатор наименования кухни (чтобы без перечислений)
        /// </summary>
        public int CuisineCode { get; set; }

        /// <summary>
        /// Цена за блюдо
        /// </summary>
        public decimal Price { get; set; }
    }
}