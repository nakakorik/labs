using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public class MovingHouse:Building,moveable
    { 
        public MovingHouse() { id = 3; name = "MovingHouse"; }
        public void Move(int x, int y) { this.x = x; this.y = y; }
    }
}
