namespace BTH05_NguyenTranLeTam_24521568
{
    partial class Form5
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
            Panel = new Panel();
            numWidth = new NumericUpDown();
            EndCapCbx = new ComboBox();
            StartCapCbx = new ComboBox();
            DashCapCbx = new ComboBox();
            LineJoinCbx = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            DashStyleCbx = new ComboBox();
            label1 = new Label();
            Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numWidth).BeginInit();
            SuspendLayout();
            // 
            // Panel
            // 
            Panel.BackColor = SystemColors.ControlLight;
            Panel.Controls.Add(numWidth);
            Panel.Controls.Add(EndCapCbx);
            Panel.Controls.Add(StartCapCbx);
            Panel.Controls.Add(DashCapCbx);
            Panel.Controls.Add(LineJoinCbx);
            Panel.Controls.Add(label6);
            Panel.Controls.Add(label5);
            Panel.Controls.Add(label4);
            Panel.Controls.Add(label3);
            Panel.Controls.Add(label2);
            Panel.Controls.Add(DashStyleCbx);
            Panel.Controls.Add(label1);
            Panel.Location = new Point(1, 1);
            Panel.Name = "Panel";
            Panel.Size = new Size(324, 350);
            Panel.TabIndex = 0;
            // 
            // numWidth
            // 
            numWidth.Location = new Point(120, 74);
            numWidth.Name = "numWidth";
            numWidth.Size = new Size(168, 27);
            numWidth.TabIndex = 1;
            numWidth.ValueChanged += Update;
            // 
            // EndCapCbx
            // 
            EndCapCbx.DropDownStyle = ComboBoxStyle.DropDownList;
            EndCapCbx.FormattingEnabled = true;
            EndCapCbx.Location = new Point(120, 295);
            EndCapCbx.Name = "EndCapCbx";
            EndCapCbx.Size = new Size(168, 28);
            EndCapCbx.TabIndex = 11;
            EndCapCbx.SelectedIndexChanged += Update;
            // 
            // StartCapCbx
            // 
            StartCapCbx.DropDownStyle = ComboBoxStyle.DropDownList;
            StartCapCbx.FormattingEnabled = true;
            StartCapCbx.Location = new Point(120, 235);
            StartCapCbx.Name = "StartCapCbx";
            StartCapCbx.Size = new Size(168, 28);
            StartCapCbx.TabIndex = 10;
            StartCapCbx.SelectedIndexChanged += Update;
            // 
            // DashCapCbx
            // 
            DashCapCbx.DropDownStyle = ComboBoxStyle.DropDownList;
            DashCapCbx.FormattingEnabled = true;
            DashCapCbx.Location = new Point(120, 177);
            DashCapCbx.Name = "DashCapCbx";
            DashCapCbx.Size = new Size(168, 28);
            DashCapCbx.TabIndex = 9;
            DashCapCbx.SelectedIndexChanged += Update;
            // 
            // LineJoinCbx
            // 
            LineJoinCbx.DropDownStyle = ComboBoxStyle.DropDownList;
            LineJoinCbx.FormattingEnabled = true;
            LineJoinCbx.Location = new Point(120, 123);
            LineJoinCbx.Name = "LineJoinCbx";
            LineJoinCbx.Size = new Size(168, 28);
            LineJoinCbx.TabIndex = 8;
            LineJoinCbx.SelectedIndexChanged += Update;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(22, 298);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 6;
            label6.Text = "End Cap:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(22, 238);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 5;
            label5.Text = "Start Cap:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 180);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 4;
            label4.Text = "Dash Cap:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(22, 126);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 3;
            label3.Text = "Line Join:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(22, 74);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 2;
            label2.Text = "Width:";
            // 
            // DashStyleCbx
            // 
            DashStyleCbx.DropDownStyle = ComboBoxStyle.DropDownList;
            DashStyleCbx.FormattingEnabled = true;
            DashStyleCbx.Location = new Point(120, 22);
            DashStyleCbx.Name = "DashStyleCbx";
            DashStyleCbx.Size = new Size(168, 28);
            DashStyleCbx.TabIndex = 1;
            DashStyleCbx.SelectedIndexChanged += Update;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 25);
            label1.Name = "label1";
            label1.Size = new Size(81, 20);
            label1.TabIndex = 0;
            label1.Text = "Dash Style:";
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(698, 351);
            Controls.Add(Panel);
            Name = "Form5";
            Text = "Form5";
            Paint += Form5_Paint;
            Panel.ResumeLayout(false);
            Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numWidth).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel Panel;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox DashStyleCbx;
        private Label label1;
        private ComboBox EndCapCbx;
        private ComboBox StartCapCbx;
        private ComboBox DashCapCbx;
        private ComboBox LineJoinCbx;
        private Label label6;
        private NumericUpDown numWidth;
    }
}