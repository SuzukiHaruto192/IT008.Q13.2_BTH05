namespace BTH05_NguyenTranLeTam_24521568
{
    partial class Form1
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
            FontLabel = new Label();
            FontComboBox = new ComboBox();
            SizeLabel = new Label();
            SizeComboBox = new ComboBox();
            BoldCheckBox = new CheckBox();
            ItalicCheckBox = new CheckBox();
            UnderlineCheckBox = new CheckBox();
            ColorLabel = new Label();
            ColorButton = new Button();
            groupBox1 = new GroupBox();
            CenterRadioButton = new RadioButton();
            RightRadioButton = new RadioButton();
            LeftRadioButton = new RadioButton();
            richTextBox1 = new RichTextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // FontLabel
            // 
            FontLabel.AutoSize = true;
            FontLabel.Font = new Font("Segoe UI", 11F);
            FontLabel.Location = new Point(26, 42);
            FontLabel.Name = "FontLabel";
            FontLabel.Size = new Size(49, 25);
            FontLabel.TabIndex = 0;
            FontLabel.Text = "Font";
            // 
            // FontComboBox
            // 
            FontComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FontComboBox.FormattingEnabled = true;
            FontComboBox.Location = new Point(90, 43);
            FontComboBox.Name = "FontComboBox";
            FontComboBox.Size = new Size(151, 28);
            FontComboBox.TabIndex = 1;
            FontComboBox.SelectedIndexChanged += FontComboBox_SelectedIndexChanged;
            // 
            // SizeLabel
            // 
            SizeLabel.AutoSize = true;
            SizeLabel.Font = new Font("Segoe UI", 11F);
            SizeLabel.Location = new Point(338, 46);
            SizeLabel.Name = "SizeLabel";
            SizeLabel.Size = new Size(46, 25);
            SizeLabel.TabIndex = 2;
            SizeLabel.Text = "Size";
            // 
            // SizeComboBox
            // 
            SizeComboBox.FormattingEnabled = true;
            SizeComboBox.Location = new Point(406, 43);
            SizeComboBox.Name = "SizeComboBox";
            SizeComboBox.Size = new Size(151, 28);
            SizeComboBox.TabIndex = 3;
            SizeComboBox.TextChanged += SizeComboBox_TextChanged;
            // 
            // BoldCheckBox
            // 
            BoldCheckBox.AutoSize = true;
            BoldCheckBox.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BoldCheckBox.Location = new Point(26, 100);
            BoldCheckBox.Name = "BoldCheckBox";
            BoldCheckBox.Size = new Size(46, 29);
            BoldCheckBox.TabIndex = 4;
            BoldCheckBox.Text = "B";
            BoldCheckBox.UseVisualStyleBackColor = true;
            BoldCheckBox.CheckedChanged += BoldCheckBox_CheckedChanged;
            // 
            // ItalicCheckBox
            // 
            ItalicCheckBox.AutoSize = true;
            ItalicCheckBox.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ItalicCheckBox.Location = new Point(90, 100);
            ItalicCheckBox.Name = "ItalicCheckBox";
            ItalicCheckBox.Size = new Size(40, 29);
            ItalicCheckBox.TabIndex = 5;
            ItalicCheckBox.Text = "I";
            ItalicCheckBox.UseVisualStyleBackColor = true;
            ItalicCheckBox.CheckedChanged += ItalicCheckBox_CheckedChanged;
            // 
            // UnderlineCheckBox
            // 
            UnderlineCheckBox.AutoSize = true;
            UnderlineCheckBox.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            UnderlineCheckBox.Location = new Point(154, 100);
            UnderlineCheckBox.Name = "UnderlineCheckBox";
            UnderlineCheckBox.Size = new Size(47, 29);
            UnderlineCheckBox.TabIndex = 6;
            UnderlineCheckBox.Text = "U";
            UnderlineCheckBox.UseVisualStyleBackColor = true;
            UnderlineCheckBox.CheckedChanged += UnderlineCheckBox_CheckedChanged;
            // 
            // ColorLabel
            // 
            ColorLabel.AutoSize = true;
            ColorLabel.Font = new Font("Segoe UI", 11F);
            ColorLabel.Location = new Point(338, 101);
            ColorLabel.Name = "ColorLabel";
            ColorLabel.Size = new Size(58, 25);
            ColorLabel.TabIndex = 7;
            ColorLabel.Text = "Color";
            // 
            // ColorButton
            // 
            ColorButton.BackColor = Color.Black;
            ColorButton.Location = new Point(406, 101);
            ColorButton.Name = "ColorButton";
            ColorButton.Size = new Size(36, 29);
            ColorButton.TabIndex = 8;
            ColorButton.UseVisualStyleBackColor = false;
            ColorButton.Click += ColorButton_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(CenterRadioButton);
            groupBox1.Controls.Add(RightRadioButton);
            groupBox1.Controls.Add(LeftRadioButton);
            groupBox1.Location = new Point(26, 163);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(145, 125);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Align Text";
            // 
            // CenterRadioButton
            // 
            CenterRadioButton.AutoSize = true;
            CenterRadioButton.Location = new Point(20, 62);
            CenterRadioButton.Name = "CenterRadioButton";
            CenterRadioButton.Size = new Size(73, 24);
            CenterRadioButton.TabIndex = 2;
            CenterRadioButton.Text = "Center";
            CenterRadioButton.UseVisualStyleBackColor = true;
            CenterRadioButton.CheckedChanged += CenterRadioButton_CheckedChanged;
            // 
            // RightRadioButton
            // 
            RightRadioButton.AutoSize = true;
            RightRadioButton.Location = new Point(20, 95);
            RightRadioButton.Name = "RightRadioButton";
            RightRadioButton.Size = new Size(65, 24);
            RightRadioButton.TabIndex = 1;
            RightRadioButton.Text = "Right";
            RightRadioButton.UseVisualStyleBackColor = true;
            RightRadioButton.CheckedChanged += RightRadioButton_CheckedChanged;
            // 
            // LeftRadioButton
            // 
            LeftRadioButton.AutoSize = true;
            LeftRadioButton.Checked = true;
            LeftRadioButton.Location = new Point(20, 32);
            LeftRadioButton.Name = "LeftRadioButton";
            LeftRadioButton.Size = new Size(55, 24);
            LeftRadioButton.TabIndex = 0;
            LeftRadioButton.TabStop = true;
            LeftRadioButton.Text = "Left";
            LeftRadioButton.UseVisualStyleBackColor = true;
            LeftRadioButton.CheckedChanged += LeftRadioButton_CheckedChanged;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(229, 182);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(328, 86);
            richTextBox1.TabIndex = 10;
            richTextBox1.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(589, 300);
            Controls.Add(richTextBox1);
            Controls.Add(groupBox1);
            Controls.Add(ColorButton);
            Controls.Add(ColorLabel);
            Controls.Add(UnderlineCheckBox);
            Controls.Add(ItalicCheckBox);
            Controls.Add(BoldCheckBox);
            Controls.Add(SizeComboBox);
            Controls.Add(SizeLabel);
            Controls.Add(FontComboBox);
            Controls.Add(FontLabel);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label FontLabel;
        private ComboBox FontComboBox;
        private Label SizeLabel;
        private ComboBox SizeComboBox;
        private CheckBox BoldCheckBox;
        private CheckBox ItalicCheckBox;
        private CheckBox UnderlineCheckBox;
        private Label ColorLabel;
        private Button ColorButton;
        private GroupBox groupBox1;
        private RadioButton CenterRadioButton;
        private RadioButton RightRadioButton;
        private RadioButton LeftRadioButton;
        private RichTextBox richTextBox1;
    }
}
