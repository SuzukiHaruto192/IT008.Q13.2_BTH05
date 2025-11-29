namespace BTH05_NguyenTranLeTam_24521568
{
    partial class Form6
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            EllipseButton = new RadioButton();
            RectButton = new RadioButton();
            LineButton = new RadioButton();
            groupBox2 = new GroupBox();
            LinearGBButton = new RadioButton();
            TextureBrushButton = new RadioButton();
            HatchBrushButton = new RadioButton();
            SolidBrushButton = new RadioButton();
            groupBox3 = new GroupBox();
            ColorButton = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(280, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(588, 552);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(EllipseButton);
            groupBox1.Controls.Add(RectButton);
            groupBox1.Controls.Add(LineButton);
            groupBox1.ForeColor = Color.Blue;
            groupBox1.Location = new Point(21, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(233, 124);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Shapes";
            // 
            // EllipseButton
            // 
            EllipseButton.AutoSize = true;
            EllipseButton.ForeColor = Color.Black;
            EllipseButton.Location = new Point(17, 86);
            EllipseButton.Name = "EllipseButton";
            EllipseButton.Size = new Size(73, 24);
            EllipseButton.TabIndex = 2;
            EllipseButton.Text = "Ellipse";
            EllipseButton.UseVisualStyleBackColor = true;
            // 
            // RectButton
            // 
            RectButton.AutoSize = true;
            RectButton.ForeColor = Color.Black;
            RectButton.Location = new Point(17, 56);
            RectButton.Name = "RectButton";
            RectButton.Size = new Size(96, 24);
            RectButton.TabIndex = 1;
            RectButton.Text = "Rectangle";
            RectButton.UseVisualStyleBackColor = true;
            // 
            // LineButton
            // 
            LineButton.AutoSize = true;
            LineButton.Checked = true;
            LineButton.ForeColor = Color.Black;
            LineButton.Location = new Point(17, 26);
            LineButton.Name = "LineButton";
            LineButton.Size = new Size(57, 24);
            LineButton.TabIndex = 0;
            LineButton.TabStop = true;
            LineButton.Text = "Line";
            LineButton.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(LinearGBButton);
            groupBox2.Controls.Add(TextureBrushButton);
            groupBox2.Controls.Add(HatchBrushButton);
            groupBox2.Controls.Add(SolidBrushButton);
            groupBox2.ForeColor = Color.Blue;
            groupBox2.Location = new Point(21, 334);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(233, 203);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Brushes";
            // 
            // LinearGBButton
            // 
            LinearGBButton.AutoSize = true;
            LinearGBButton.ForeColor = Color.Black;
            LinearGBButton.Location = new Point(17, 150);
            LinearGBButton.Name = "LinearGBButton";
            LinearGBButton.Size = new Size(163, 24);
            LinearGBButton.TabIndex = 3;
            LinearGBButton.Text = "LinearGradientBrush";
            LinearGBButton.UseVisualStyleBackColor = true;
            // 
            // TextureBrushButton
            // 
            TextureBrushButton.AutoSize = true;
            TextureBrushButton.ForeColor = Color.Black;
            TextureBrushButton.Location = new Point(17, 107);
            TextureBrushButton.Name = "TextureBrushButton";
            TextureBrushButton.Size = new Size(114, 24);
            TextureBrushButton.TabIndex = 2;
            TextureBrushButton.Text = "TextureBrush";
            TextureBrushButton.UseVisualStyleBackColor = true;
            // 
            // HatchBrushButton
            // 
            HatchBrushButton.AutoSize = true;
            HatchBrushButton.ForeColor = Color.Black;
            HatchBrushButton.Location = new Point(17, 65);
            HatchBrushButton.Name = "HatchBrushButton";
            HatchBrushButton.Size = new Size(105, 24);
            HatchBrushButton.TabIndex = 1;
            HatchBrushButton.Text = "HatchBrush";
            HatchBrushButton.UseVisualStyleBackColor = true;
            // 
            // SolidBrushButton
            // 
            SolidBrushButton.AutoSize = true;
            SolidBrushButton.Checked = true;
            SolidBrushButton.ForeColor = Color.Black;
            SolidBrushButton.Location = new Point(17, 26);
            SolidBrushButton.Name = "SolidBrushButton";
            SolidBrushButton.Size = new Size(100, 24);
            SolidBrushButton.TabIndex = 0;
            SolidBrushButton.TabStop = true;
            SolidBrushButton.Text = "SolidBrush";
            SolidBrushButton.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(ColorButton);
            groupBox3.Controls.Add(textBox1);
            groupBox3.Controls.Add(label1);
            groupBox3.ForeColor = Color.Blue;
            groupBox3.Location = new Point(24, 156);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(230, 149);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Pen";
            // 
            // ColorButton
            // 
            ColorButton.ForeColor = Color.Black;
            ColorButton.Location = new Point(61, 93);
            ColorButton.Name = "ColorButton";
            ColorButton.Size = new Size(94, 29);
            ColorButton.TabIndex = 2;
            ColorButton.Text = "Color...";
            ColorButton.UseVisualStyleBackColor = true;
            ColorButton.Click += ColorButton_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(83, 32);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 1;
            textBox1.Text = "1";
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(14, 35);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Width";
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 549);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(pictureBox1);
            Name = "Form6";
            Text = "Form6";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private GroupBox groupBox1;
        private RadioButton EllipseButton;
        private RadioButton RectButton;
        private RadioButton LineButton;
        private GroupBox groupBox2;
        private RadioButton TextureBrushButton;
        private RadioButton HatchBrushButton;
        private RadioButton SolidBrushButton;
        private RadioButton LinearGBButton;
        private GroupBox groupBox3;
        private Button ColorButton;
        private TextBox textBox1;
        private Label label1;
    }
}