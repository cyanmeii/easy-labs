using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NekoLogic
{
    public class Dish : IDomainObject
    {
        public int ID { get; set; } = 1;
        public string Name { get; set; } = "Имя";
        public string Ingredients { get; set; } = "Ингредиенты";
        public int TimeForPreparing { get; set; } = 5;
        public int Calories { get; set; } = 200;
        public Cuisine Cuisine { get; set; } = Cuisine.Другое;
        public double Price { get; set; } = 300;
    }

    public enum Cuisine
    {
        Японская = 1,
        Итальянская,
        Французская,
        Молекулярная,
        Другое
    }
}
