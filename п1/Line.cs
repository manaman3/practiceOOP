using System;

namespace п1
{
    public class Line : Figure
    {
        public Line(string colorLine="black") : base(colorLine){}
        public override void Filling(string color)
        {
            throw new NotSupportedException("Линии не поддерживают заливку");
        }

    }
}