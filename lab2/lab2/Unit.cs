using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public class Unit : GameObject
    {
        public bool isAlive = true;
        float hp;
        
        public Unit(float hp = 100)
        {
            this.hp = hp;
            id = 0;
            name = "Unit";
        }

        public float getHp() { return hp; }

        public void receiveDamage(float damage)
        {
            hp -= damage;
            if (hp <= 0) isAlive = false;
        }


    }
}
