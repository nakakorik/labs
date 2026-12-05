using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public class Building:GameObject
    {
        public Building() { id = 2;name = "Building"; }
        public bool isBuild = false;
        public Building(bool isBuild = false) {  this.isBuild = isBuild; }

    }
}
