using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH05_NguyenTranLeTam_24521568
{
    internal class Line
    {
        public float penWidth { get; set; }
        public Color penColor { get; set; }
        public Point startPoint { get; set; }
        public Point endPoint { get; set; }
        public Line(float PenWidth, Color PenColor, Point StartPoint, Point EndPoint) {
            penWidth = PenWidth;
            penColor = PenColor;
            startPoint = StartPoint;
            endPoint = EndPoint;
        }
    }
}
