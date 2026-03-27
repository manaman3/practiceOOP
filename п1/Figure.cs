namespace п1
{
    public abstract class Figure
    {
        private string _colorLine;
        public string publicColorLine
        {
            get
            {
                return _colorLine;
            }
        }
        
        public Figure(string ColorLine = "black")
        {
            this._colorLine = ColorLine;
        }
        
        public string ReturnColorLine()
        {

            return publicColorLine;

        }
        
        public abstract void Filling(string color);
        
    }
}