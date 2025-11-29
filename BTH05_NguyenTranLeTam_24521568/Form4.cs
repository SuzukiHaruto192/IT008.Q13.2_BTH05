using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH05_NguyenTranLeTam_24521568
{
    public partial class Form4 : Form
    {
        private PointF point;
        private Bitmap bitmap;
        private RectangleF frame;
        private RectangleF squareFrame;
        public Form4()
        {
            InitializeComponent();

            point = new PointF(100, 100);
            bitmap = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            frame = new RectangleF(point, new SizeF(300, 200));
            squareFrame = new RectangleF(point, new SizeF(300, 300));
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Form4_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen pen = new Pen(Color.Red);
            Brush brush = new SolidBrush(Color.DarkRed);

            int index = comboBox1.SelectedIndex;

            switch (index)
            {
                case 0:
                    g.DrawEllipse(pen, squareFrame); break;
                case 1:
                    g.DrawRectangle(pen, squareFrame); break;
                case 2:
                    g.DrawEllipse(pen, frame); break;
                case 3:
                    g.DrawPie(pen, squareFrame, -30, -60); break;
                case 4:
                    g.FillEllipse(brush, squareFrame); break;
                case 5:
                    g.FillRectangle(brush, squareFrame); break;
                case 6:
                    g.FillEllipse(brush, frame); break;
                case 7:
                    g.FillPie(brush, squareFrame, -30, -60); break;
            }
        }
    }
}
