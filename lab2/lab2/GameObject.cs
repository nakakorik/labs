using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public class GameObject
    {
        protected int id;
        protected string name ;
        public int x = 0;
        public int y = 0;
        public GameObject(int id = -1, string name = "DefaultObj", int x = 0,int y = 0) 
        { 
            this.id = id;
            this.name = name;  
            this.x = x;
            this.y = y;
        }
        public int getId() { return id; }
        public string getName() { return name; }
        public int getX() { return x; }
        public int getY() { return y; }



    }
}
