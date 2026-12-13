namespace NekoModel
{
    /// <summary>
    /// выбранная сущность - блюдо
    /// Из названий авто свойств следует их назначение
    /// Сущность обязательно имеет ID (т.к. наследует IDomainObject)
    /// </summary>
    public class Dish : IDomainObject
    {
        public int ID { get; set; } = 1;
        public string Name { get; set; } = "Имя";
        public string Ingredients { get; set; } = "Ингредиенты";
        public int TimeForPreparing { get; set; } = 5;
        public int Calories { get; set; } = 200;
        public Cuisine Cuisine { get; set; } = Cuisine.Другое;
        public double Price { get; set; } = 300.00;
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
