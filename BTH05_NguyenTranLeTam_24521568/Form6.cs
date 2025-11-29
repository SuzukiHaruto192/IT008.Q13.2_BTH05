using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH05_NguyenTranLeTam_24521568
{
    public partial class Form6 : Form
    {
        private List<Line> listLine = new List<Line>(); //Luu danh sach cac line duoc ve truoc do
        private List<Shape> listShape = new List<Shape>(); // Luu danh sach cac shape duoc ve truoc do

        private bool IsDrawing = false;
        private Pen pen;
        private Brush brush;
        private float width;
        private Point startPoint;
        private Point endPoint;
        private Bitmap image;

        public Form6()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            pen = new Pen(Color.Black);
            brush = new SolidBrush(Color.Green);
            width = 1;
            image = new Bitmap(@"Images\Hinh.png");
        }

        //Ham ve rectangle khi biet diem dau va diem cuoi
        private Rectangle GetRectangle(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);

            int width = Math.Abs(p1.X - p2.X);
            int height = Math.Abs(p1.Y - p2.Y);

            return new Rectangle(x, y, width, height);
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
                pen.Color = dlg.Color;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!float.TryParse(textBox1.Text, out width))
            {
                MessageBox.Show("Width khong hop le!");
                return;
            }
            pen.Width = width;
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            //Ve lai cac hinh truoc do
            foreach (var line in listLine)
            {
                g.DrawLine(new Pen(line.penColor, line.penWidth), line.startPoint, line.endPoint);
            }
            foreach (var shape in listShape)
            {
                if (shape.isRectangle)
                    g.FillRectangle(shape.brush, shape.rectangle);
                else
                    g.FillEllipse(shape.brush, shape.rectangle);
            }


            //Ve hinh moi
            if (LineButton.Checked)
            {
                g.DrawLine(pen, startPoint, endPoint);
            }
            else
            {
                Rectangle rect = GetRectangle(startPoint, endPoint);

                //Chon brush
                if (SolidBrushButton.Checked)
                    brush = new SolidBrush(Color.Green);
                else if (HatchBrushButton.Checked)
                    brush = new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green);
                else if (TextureBrushButton.Checked)
                    brush = new TextureBrush(image);
                else if (LinearGBButton.Checked && rect.Width > 0 && rect.Height > 0)
                    brush = new LinearGradientBrush(rect,Color.Red, Color.Green,LinearGradientMode.Vertical);

                //Chon rectangle hay ellispe
                if (RectButton.Checked)
                    g.FillRectangle(brush, rect);
                else if (EllipseButton.Checked)
                    g.FillEllipse(brush, rect);                    
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            IsDrawing = true;
            startPoint = e.Location;
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            endPoint = e.Location;
            IsDrawing = false;
            pictureBox1.Invalidate();

            if (LineButton.Checked)
                listLine.Add(new Line(pen.Width, pen.Color, startPoint, endPoint));
            else
                listShape.Add(new Shape(brush, GetRectangle(startPoint, endPoint), RectButton.Checked));
        }
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (IsDrawing)
            {
                endPoint = e.Location;
                pictureBox1.Invalidate();
            }
        }
    }
}
