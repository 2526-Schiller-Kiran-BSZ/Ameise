using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ameise
{
    public class FoodSource
    {
        public Point Location { get; set; }
        public int Amount { get; set; }

        public FoodSource(int x, int y, int amount)
        {
            Location = new Point(x, y);
            Amount = amount;
        }
    }
}
