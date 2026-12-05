using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public class Fort:Building,Attacker
    {
        public Fort() { id = 4; name = "FOrt"; }
        public void Attack(Unit unit) { unit.receiveDamage(50); }
    }
}
