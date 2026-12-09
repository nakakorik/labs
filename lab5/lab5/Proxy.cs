using System;
using System.Collections.Generic;
using System.Text;

namespace lab5
{
    public class bdActions
    {
        List<String> items;
        public bdActions()
        {
            items = new List<String>();
        }
        public void addItem(String item)
        {
            items.Add(item);
        }
        public void removeItem(String item)
        {
            items.Remove(item);
        }
        public void ReadItems()
        {
            foreach (var item in items)
            {
                Console.WriteLine(item);
            }
        }
    }


    public class bdActionsProtected
    {
        public bool isAdmin;
        bdActions Source;
        public bdActionsProtected(bool isAdmin, bdActions Source)
        {
            this.isAdmin = isAdmin;
            this.Source = Source;
        }
        public void addItem(String item)
        {
            if (!isAdmin && item.Length > 10)
            {
                Console.WriteLine($"not allowed {item}");
                return;
            }
            Source.addItem(item);
        }
        public void removeItem(String item)
        {
            if (!isAdmin)
            {
                Console.WriteLine($"not allowed {item}");
                return;
            }
            Source.removeItem(item);
        }
        public void ReadItems()
        {
            Source.ReadItems();
        }
    }
    internal class Proxy
    {
    }
}
