namespace BTH05_NguyenTranLeTam_24521568
{
    public partial class Form1 : Form
    {
        private Font currentFont;
        public Form1()
        {
            InitializeComponent();

            foreach (FontFamily font in FontFamily.Families)
            {
                FontComboBox.Items.Add(font.Name);
            }

            for (int i = 2; i <= 64; i *= 2)
            {
                SizeComboBox.Items.Add(i);
            }

            FontComboBox.SelectedItem = "Tahoma";
            SizeComboBox.SelectedIndex = 3;

            richTextBox1.SelectionFont = new Font("Tahoma", 16);
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ColorButton.BackColor = dlg.Color;
            }

            richTextBox1.SelectionColor = dlg.Color;
        }

        private void FontComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentFont = richTextBox1.SelectionFont;

            richTextBox1.SelectionFont = new Font(FontComboBox.Text, currentFont.Size, currentFont.Style);
        }

        private void SizeComboBox_TextChanged(object sender, EventArgs e)
        {
            currentFont = richTextBox1.SelectionFont;

            float size;
            if (!float.TryParse(SizeComboBox.Text, out size))
            {
                MessageBox.Show("Vui long nhap lai size hop le!");
                return;
            }

            richTextBox1.SelectionFont = new Font(currentFont.FontFamily, size, currentFont.Style);
        }
        private void BoldCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            currentFont = richTextBox1.SelectionFont;

            FontStyle style;
            if (BoldCheckBox.Checked)
                style = FontStyle.Bold ^ currentFont.Style;
            else
                style = currentFont.Style & ~FontStyle.Bold;

            richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, style);
        }

        private void ItalicCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            currentFont = richTextBox1.SelectionFont;

            FontStyle style;
            if (ItalicCheckBox.Checked)
                style = FontStyle.Italic ^ currentFont.Style;
            else
                style = currentFont.Style & ~FontStyle.Italic;

            richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, style);
        }

        private void UnderlineCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            currentFont = richTextBox1.SelectionFont;

            FontStyle style;
            if (UnderlineCheckBox.Checked)
                style = FontStyle.Underline ^ currentFont.Style;
            else
                style = currentFont.Style & ~FontStyle.Underline;

            richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, style);
        }

        private void LeftRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (LeftRadioButton.Checked)
                richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void CenterRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (CenterRadioButton.Checked)
                richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void RightRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (RightRadioButton.Checked)
                richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
        }
    }
}
