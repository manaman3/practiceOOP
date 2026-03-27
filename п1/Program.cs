using System;

namespace п1
{
    internal class Program
    {
        public static void Main(string[] args)
        {

            Circle myfirstCircle = new Circle();
            myfirstCircle.Filling(color:"blue");
            string ConsoleColor;
            ConsoleColor = Console.ReadLine(); 
            myfirstCircle.Filling(color:ConsoleColor);


            Line myfirstLine = new Line();
            Console.Write("Цвет линии {0}\n",myfirstLine.ReturnColorLine());
            
            
            Line mysecondLine = new Line("red");
            Console.Write("Цвет линии {0}\n",mysecondLine.ReturnColorLine());
            
            
            mysecondLine.Filling(color: "sdtfgef");
            

        }
    }
}