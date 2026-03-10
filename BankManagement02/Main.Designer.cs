namespace BankManagement02
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            Bank = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 255);
            panel1.Controls.Add(Bank);
            panel1.Location = new Point(0, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1004, 112);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 224, 192);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(5, 117);
            panel2.Name = "panel2";
            panel2.Size = new Size(276, 500);
            panel2.TabIndex = 1;
            // 
            // Bank
            // 
            Bank.AutoSize = true;
            Bank.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Bank.ForeColor = SystemColors.ButtonFace;
            Bank.Location = new Point(0, 0);
            Bank.Name = "Bank";
            Bank.Size = new Size(527, 54);
            Bank.TabIndex = 0;
            Bank.Text = "Bank Management System";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Fuchsia;
            pictureBox1.Location = new Point(7, 42);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(209, 131);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Text", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 0);
            label1.Name = "label1";
            label1.Size = new Size(183, 40);
            label1.TabIndex = 1;
            label1.Text = "Teema Bank";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Fuchsia;
            label2.Font = new Font("Impact", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 0, 0);
            label2.Location = new Point(64, 51);
            label2.Name = "label2";
            label2.Size = new Size(96, 35);
            label2.TabIndex = 2;
            label2.Text = "Teema";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Fuchsia;
            label3.Font = new Font("Impact", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(59, 107);
            label3.Name = "label3";
            label3.Size = new Size(117, 54);
            label3.TabIndex = 2;
            label3.Text = "Bank";
            // 
            // button1
            // 
            button1.Font = new Font("Candara", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(33, 185);
            button1.Name = "button1";
            button1.Size = new Size(164, 43);
            button1.TabIndex = 2;
            button1.Text = "Customer";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Candara", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(36, 234);
            button2.Name = "button2";
            button2.Size = new Size(164, 43);
            button2.TabIndex = 3;
            button2.Text = "Account";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Candara", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button3.Location = new Point(33, 283);
            button3.Name = "button3";
            button3.Size = new Size(164, 43);
            button3.TabIndex = 4;
            button3.Text = "Transation";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Candara", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button4.Location = new Point(36, 332);
            button4.Name = "button4";
            button4.Size = new Size(164, 43);
            button4.TabIndex = 5;
            button4.Text = "Loan";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Font = new Font("Candara", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button5.Location = new Point(36, 430);
            button5.Name = "button5";
            button5.Size = new Size(164, 43);
            button5.TabIndex = 6;
            button5.Text = "Dashboard";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Candara", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button6.Location = new Point(36, 381);
            button6.Name = "button6";
            button6.Size = new Size(164, 43);
            button6.TabIndex = 5;
            button6.Text = "Employee";
            button6.UseVisualStyleBackColor = true;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot_2026_03_09_153110;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1003, 618);
            Controls.Add(panel2);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Name = "Main";
            Text = "Main";
            WindowState = FormWindowState.Maximized;
            Load += Main_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label Bank;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Button button3;
        private Button button2;
        private Button button4;
        private Button button6;
        private Button button5;
    }
}