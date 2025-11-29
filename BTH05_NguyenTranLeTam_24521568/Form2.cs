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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            foreach (FontFamily font in FontFamily.Families)
            {
                listBox1.Items.Add(font.Name);
            }

            this.DoubleBuffered = true;
        }

        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();
            Graphics g = e.Graphics;
            string fontName = listBox1.Items[e.Index].ToString();
            try         
            {
                Font font = new Font(fontName, 11);
                g.DrawString(fontName, font, new SolidBrush(Color.Black), e.Bounds);
            }
            catch 
            {
                g.DrawString(fontName, listBox1.Font, new SolidBrush(Color.Black), e.Bounds);
            }

            e.DrawFocusRectangle();
        }
    }
}
