using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NekoDAL
{
    public class Dish : IDomainObject
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Ingredients { get; set; } = string.Empty;
        public int TimeForPreparing { get; set; }
        public int Calories { get; set; }
        public Cuisine Cuisine { get; set; }
        public int Price { get; set; }
    }

    public enum Cuisine
    {
        Японская = 0,
        Итальянская,
        Французская,
        Молекулярная
    }
}
