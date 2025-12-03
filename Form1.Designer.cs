namespace WinForms.HelloWindows
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button2 = new Button();
            textBox2 = new TextBox();
            groupBox1 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            txtRadius = new TextBox();
            lblResult = new Label();
            btnGo = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(400, 62);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(129, 41);
            button1.TabIndex = 2;
            button1.Text = "ทดสอบ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            button1.MouseHover += button1_MouseHover;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(35, 62);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(289, 34);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 31);
            label1.Name = "label1";
            label1.Size = new Size(158, 28);
            label1.TabIndex = 2;
            label1.Text = "โปรดกรอกข้อความ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 111);
            label2.Name = "label2";
            label2.Size = new Size(65, 28);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.BackColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(35, 186);
            label3.Name = "label3";
            label3.Size = new Size(171, 103);
            label3.TabIndex = 4;
            label3.Text = "หลอดไฟ";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button2
            // 
            button2.Location = new Point(38, 307);
            button2.Name = "button2";
            button2.Size = new Size(163, 52);
            button2.TabIndex = 3;
            button2.Text = "เปิด / ปิด";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(250, 144);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.Size = new Size(311, 215);
            textBox2.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 255, 192);
            groupBox1.Controls.Add(btnGo);
            groupBox1.Controls.Add(lblResult);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtRadius);
            groupBox1.Location = new Point(606, 46);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(483, 221);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "คำนวณพื้นที่วงกลม และเส้นรอบวง";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(271, 53);
            label5.Name = "label5";
            label5.Size = new Size(90, 28);
            label5.TabIndex = 2;
            label5.Text = "เซนติเมตร";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 53);
            label4.Name = "label4";
            label4.Size = new Size(94, 28);
            label4.TabIndex = 1;
            label4.Text = "รัศมีวงกลม";
            // 
            // txtRadius
            // 
            txtRadius.Location = new Point(140, 50);
            txtRadius.Name = "txtRadius";
            txtRadius.Size = new Size(125, 34);
            txtRadius.TabIndex = 0;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(192, 255, 192);
            lblResult.Location = new Point(60, 101);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(278, 86);
            lblResult.TabIndex = 3;
            lblResult.Text = "label7";
            // 
            // btnGo
            // 
            btnGo.BackColor = Color.Gray;
            btnGo.Location = new Point(376, 45);
            btnGo.Name = "btnGo";
            btnGo.Size = new Size(83, 69);
            btnGo.TabIndex = 4;
            btnGo.Text = "Go";
            btnGo.UseVisualStyleBackColor = false;
            btnGo.Click += btnGo_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 462);
            Controls.Add(groupBox1);
            Controls.Add(textBox2);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Hello Windows Application";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            MouseClick += Form1_MouseClick;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button2;
        private TextBox textBox2;
        private GroupBox groupBox1;
        private Button button3;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtRadius;
        private Button btnGo;
        private Label lblResult;
    }
}
