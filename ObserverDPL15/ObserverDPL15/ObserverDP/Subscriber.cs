using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ObserverDP
{
    internal class Subscriber : IObserver
    {
        private string name;

        public Subscriber(string name)
        {
            this.name = name;
        }
        public void Update(string video)
        {
            Console.WriteLine(
            name + " received notification: " + video
            );
        }
    }
}

