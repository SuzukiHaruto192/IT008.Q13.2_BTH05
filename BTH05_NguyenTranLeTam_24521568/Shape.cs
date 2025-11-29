using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH05_NguyenTranLeTam_24521568
{
    internal class Shape
    {
        public bool isRectangle { get; set; }
        public Brush brush { get; set; }
        public Rectangle rectangle { get; set; }
        public Shape(Brush Brush, Rectangle Rectangle, bool IsRectangle) 
        {
            brush = Brush;
            rectangle = Rectangle;
            isRectangle = IsRectangle;
        }
    }
}
