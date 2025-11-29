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
using Timer = System.Windows.Forms.Timer;

namespace BTH05_NguyenTranLeTam_24521568
{
    public partial class Form3 : Form
    {
        private Timer timer;
        private float cx;
        private float cy;
        private float banKinh;
        public Form3()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            this.Width = 800;
            this.Height = 800;

            cx = ClientSize.Width / 2;
            cy = ClientSize.Height / 2;
            banKinh = ClientSize.Height / 2 - 50;

            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += (s, e) => { this.Invalidate(); };
            timer.Start();
        }

        private void Form3_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            SolidBrush brush = new SolidBrush(Color.White);

            for (int i = 0; i < 60; i++) {
                float angle = i * 6;
                double angleRad = Math.PI * angle / 180;

                float x = cx + (float) (Math.Cos(angleRad - Math.PI / 2) * banKinh);
                float y = cy + (float)(Math.Sin(angleRad - Math.PI / 2) * banKinh);

                int size = (i % 5 == 0) ? 20 : 4;

                g.FillEllipse(brush, x - size / 2, y - size / 2, size, size);
            }

            DateTime now = DateTime.Now;
            float hourAngle = (now.Hour % 12 + now.Minute / 60) * 30;
            float minuteAngle = (now.Minute + now.Second / 60) * 6;
            float secondAngle = now.Second * 6;
            Pen pen = new Pen (Color.White);

            DrawHand(g, hourAngle, 250, 50, pen);
            DrawHand(g, minuteAngle, 300, 25, pen);
            DrawHand(g, secondAngle, 300, 0, pen);

        }

        private void DrawHand(Graphics g, float angle, float length, float width, Pen pen)
        { 
            GraphicsState state = g.Save();

            g.TranslateTransform(cx, cy);
            g.RotateTransform(angle);

            PointF[] points = new PointF[]
            {
                new PointF(0, -length),
                new PointF(width, 0),
                new PointF(0, length * 0.2f),
                new PointF(-width, 0),
            };
            g.DrawPolygon(pen, points);

            g.Restore(state);
        }
    }
}
