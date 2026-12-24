namespace Bible_Verse_Generator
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
            panel1 = new Panel();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            buttonExit = new Button();
            buttonVerse = new Button();
            textBox1 = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(buttonExit);
            panel1.Controls.Add(buttonVerse);
            panel1.Location = new Point(14, 240);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new Size(355, 230);
            panel1.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(131, 32);
            label7.Name = "label7";
            label7.Size = new Size(200, 100);
            label7.TabIndex = 8;
            label7.Text = "Welcome to the \r\nBible Verse Generator,\r\nclick the \"Verse\"\r\nbutton to generate.\r\n";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(126, 111);
            label6.Name = "label6";
            label6.Size = new Size(64, 25);
            label6.TabIndex = 7;
            label6.Text = "label6";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 111);
            label5.Name = "label5";
            label5.Size = new Size(68, 25);
            label5.TabIndex = 6;
            label5.Text = "Verse :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(126, 70);
            label4.Name = "label4";
            label4.Size = new Size(64, 25);
            label4.TabIndex = 5;
            label4.Text = "label4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 70);
            label3.Name = "label3";
            label3.Size = new Size(90, 25);
            label3.TabIndex = 4;
            label3.Text = "Chapter :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(126, 27);
            label2.Name = "label2";
            label2.Size = new Size(64, 25);
            label2.TabIndex = 3;
            label2.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 27);
            label1.Name = "label1";
            label1.Size = new Size(65, 25);
            label1.TabIndex = 2;
            label1.Text = "Book :";
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(195, 157);
            buttonExit.Margin = new Padding(5);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(119, 44);
            buttonExit.TabIndex = 1;
            buttonExit.Text = "Exit";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // buttonVerse
            // 
            buttonVerse.Location = new Point(38, 157);
            buttonVerse.Margin = new Padding(5);
            buttonVerse.Name = "buttonVerse";
            buttonVerse.Size = new Size(119, 44);
            buttonVerse.TabIndex = 0;
            buttonVerse.Text = "Verse";
            buttonVerse.UseVisualStyleBackColor = true;
            buttonVerse.Click += buttonVerse_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(14, 22);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(511, 121);
            textBox1.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.holy_spirit;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(763, 484);
            Controls.Add(textBox1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button buttonExit;
        private Button buttonVerse;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label7;
        private TextBox textBox1;
    }
}
