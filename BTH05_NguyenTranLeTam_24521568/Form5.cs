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
    public partial class Form5 : Form
    {
        private Bitmap frame;
        public Form5()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            frame = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);

            DashStyleCbx.DataSource = Enum.GetValues(typeof(DashStyle));
            LineJoinCbx.DataSource = Enum.GetValues(typeof(LineJoin));
            DashCapCbx.DataSource = Enum.GetValues(typeof(DashCap));
            StartCapCbx.DataSource = Enum.GetValues(typeof(LineCap));
            EndCapCbx.DataSource = Enum.GetValues(typeof(LineCap));
            numWidth.Value = 9;
        }

        private void Form5_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float width = (float)numWidth.Value;
            Pen pen = new Pen(Color.Red, width);

            pen.DashStyle = (DashStyle)DashStyleCbx.SelectedItem;
            pen.LineJoin = (LineJoin)LineJoinCbx.SelectedItem;
            pen.DashCap = (DashCap)DashCapCbx.SelectedItem;
            pen.StartCap = (LineCap)StartCapCbx.SelectedItem;
            pen.EndCap = (LineCap)EndCapCbx.SelectedItem;

            g.DrawLine(pen, new Point(340, 10), new Point(440, 120));
            Point[] points = new Point[]
             {
                 new Point(440, 200),
                 new Point(500, ClientSize.Height - 20),
                 new Point(570, 200)
             };
            g.DrawLines(pen, points);
        }

        private void Update(object sender, EventArgs e)
        {
            this.Invalidate();
        }
    }
}
