using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public class Archer:Unit,Attacker,moveable
    {

        public Archer() { id = 1; name = "Archer"; }
        public void Attack(Unit unit) { unit.receiveDamage(10); }
        public void Move(int x, int y) { this.x = x;this.y = y; }
        

    }
}
