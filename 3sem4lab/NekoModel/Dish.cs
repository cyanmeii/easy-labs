namespace NekoModel
{
    /// <summary>
    /// выбранная сущность - блюдо
    /// Из названий авто свойств следует их назначение
    /// Сущность обязательно имеет ID (т.к. наследует IDomainObject)
    /// </summary>
    public class Dish : IDomainObject
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Ingredients { get; set; }
        public int TimeForPreparing { get; set; }
        public int Calories { get; set; }
        public Cuisine Cuisine { get; set; }
        public decimal Price { get; set; }
    }

    /// <summary>
    /// Перечисления разновидностей кухонь
    /// </summary>
    public enum Cuisine
    {
        Японская = 1,
        Итальянская,
        Французская,
        Молекулярная,
        Другое
    }
}
