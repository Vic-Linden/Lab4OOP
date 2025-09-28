using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4OOP
{
    internal class Circle
    {   
        //jag har en privat variabel så att radius inte kan ändras utanför klassen.
        private int _radius;

        //konstruktorn sätter värdet på radius.
        public Circle(int radius)
        {
            _radius = radius;
        }

        //metod för att räkna ut area. jag satte en double som kan returnera decimaler.
        public double GetArea()
        {
            return _radius * _radius * Math.PI;
        }

    }
}
