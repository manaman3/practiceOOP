using System;

namespace п1
{
    public class Circle : Figure

    {
        public Circle(string colorLine="black") : base(colorLine){}
        public override void Filling(string color)
        {
            
        Console.Write($"Color is {color}.\n");
        }
        
    }
}