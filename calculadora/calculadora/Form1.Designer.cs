namespace calculadora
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
            txtDisplay = new TextBox();
            button2 = new Button();
            button1 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            button20 = new Button();
            button21 = new Button();
            button22 = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // txtDisplay
            // 
            txtDisplay.Location = new Point(21, 48);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.ReadOnly = true;
            txtDisplay.Size = new Size(251, 23);
            txtDisplay.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ButtonShadow;
            button2.Location = new Point(21, 122);
            button2.Name = "button2";
            button2.Size = new Size(45, 31);
            button2.TabIndex = 2;
            button2.Text = "7";
            button2.UseVisualStyleBackColor = false;
            button2.Click += buttonNumeroClick;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ButtonShadow;
            button1.Location = new Point(72, 122);
            button1.Name = "button1";
            button1.Size = new Size(45, 31);
            button1.TabIndex = 3;
            button1.Text = "8";
            button1.UseVisualStyleBackColor = false;
            button1.Click += buttonNumeroClick;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ButtonShadow;
            button3.Location = new Point(123, 122);
            button3.Name = "button3";
            button3.Size = new Size(45, 31);
            button3.TabIndex = 4;
            button3.Text = "9";
            button3.UseVisualStyleBackColor = false;
            button3.Click += buttonNumeroClick;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(255, 192, 192);
            button4.Location = new Point(123, 159);
            button4.Name = "button4";
            button4.Size = new Size(45, 31);
            button4.TabIndex = 7;
            button4.Text = "6";
            button4.UseVisualStyleBackColor = false;
            button4.Click += buttonNumeroClick;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(255, 192, 192);
            button5.Location = new Point(72, 159);
            button5.Name = "button5";
            button5.Size = new Size(45, 31);
            button5.TabIndex = 6;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = false;
            button5.Click += buttonNumeroClick;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(255, 192, 192);
            button6.Location = new Point(21, 159);
            button6.Name = "button6";
            button6.Size = new Size(45, 31);
            button6.TabIndex = 5;
            button6.Text = "4";
            button6.UseVisualStyleBackColor = false;
            button6.Click += buttonNumeroClick;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.ButtonShadow;
            button7.Location = new Point(123, 196);
            button7.Name = "button7";
            button7.Size = new Size(45, 31);
            button7.TabIndex = 10;
            button7.Text = "3";
            button7.UseVisualStyleBackColor = false;
            button7.Click += buttonNumeroClick;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.ButtonShadow;
            button8.Location = new Point(72, 196);
            button8.Name = "button8";
            button8.Size = new Size(45, 31);
            button8.TabIndex = 9;
            button8.Text = "2";
            button8.UseVisualStyleBackColor = false;
            button8.Click += buttonNumeroClick;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.ButtonShadow;
            button9.Location = new Point(21, 196);
            button9.Name = "button9";
            button9.Size = new Size(45, 31);
            button9.TabIndex = 8;
            button9.Text = "1";
            button9.UseVisualStyleBackColor = false;
            button9.Click += buttonNumeroClick;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(255, 192, 192);
            button10.Location = new Point(123, 233);
            button10.Name = "button10";
            button10.Size = new Size(45, 31);
            button10.TabIndex = 13;
            button10.Text = "c";
            button10.UseVisualStyleBackColor = false;
            button10.Click += buttonLimparClick;
            // 
            // button11
            // 
            button11.BackColor = Color.FromArgb(255, 192, 192);
            button11.Location = new Point(21, 233);
            button11.Name = "button11";
            button11.Size = new Size(45, 31);
            button11.TabIndex = 12;
            button11.Text = ".";
            button11.UseVisualStyleBackColor = false;
            button11.Click += buttonPontoClick;
            // 
            // button12
            // 
            button12.BackColor = Color.FromArgb(255, 192, 192);
            button12.Location = new Point(72, 233);
            button12.Name = "button12";
            button12.Size = new Size(45, 31);
            button12.TabIndex = 11;
            button12.Text = "0";
            button12.UseVisualStyleBackColor = false;
            button12.Click += buttonNumeroClick;
            // 
            // button13
            // 
            button13.BackColor = Color.FromArgb(255, 192, 192);
            button13.Location = new Point(176, 159);
            button13.Name = "button13";
            button13.Size = new Size(45, 31);
            button13.TabIndex = 16;
            button13.Text = "-";
            button13.UseVisualStyleBackColor = false;
            button13.Click += buttonOperador_Click;
            // 
            // button14
            // 
            button14.BackColor = SystemColors.ButtonShadow;
            button14.Location = new Point(176, 122);
            button14.Name = "button14";
            button14.Size = new Size(44, 31);
            button14.TabIndex = 15;
            button14.Text = "*";
            button14.UseVisualStyleBackColor = false;
            button14.Click += buttonOperador_Click;
            // 
            // button15
            // 
            button15.BackColor = Color.FromArgb(255, 192, 192);
            button15.Location = new Point(176, 85);
            button15.Name = "button15";
            button15.Size = new Size(45, 31);
            button15.TabIndex = 14;
            button15.Text = "÷";
            button15.UseVisualStyleBackColor = false;
            button15.Click += buttonOperador_Click;
            // 
            // button16
            // 
            button16.BackColor = SystemColors.ButtonShadow;
            button16.Location = new Point(174, 196);
            button16.Name = "button16";
            button16.Size = new Size(45, 31);
            button16.TabIndex = 17;
            button16.Text = "+";
            button16.UseVisualStyleBackColor = false;
            button16.Click += buttonOperador_Click;
            // 
            // button17
            // 
            button17.BackColor = Color.FromArgb(255, 192, 192);
            button17.Location = new Point(174, 233);
            button17.Name = "button17";
            button17.Size = new Size(98, 31);
            button17.TabIndex = 18;
            button17.Text = "=";
            button17.UseVisualStyleBackColor = false;
            button17.Click += buttonResultado;
            // 
            // button18
            // 
            button18.BackColor = Color.FromArgb(255, 192, 192);
            button18.Location = new Point(227, 159);
            button18.Name = "button18";
            button18.Size = new Size(45, 31);
            button18.TabIndex = 19;
            button18.Text = "tan";
            button18.UseVisualStyleBackColor = false;
            button18.Click += buttonTanClick;
            // 
            // button19
            // 
            button19.BackColor = SystemColors.ButtonShadow;
            button19.Location = new Point(227, 196);
            button19.Name = "button19";
            button19.Size = new Size(45, 31);
            button19.TabIndex = 20;
            button19.Text = "cos";
            button19.UseVisualStyleBackColor = false;
            button19.Click += buttonCosClick;
            // 
            // button20
            // 
            button20.BackColor = SystemColors.ButtonShadow;
            button20.Location = new Point(227, 122);
            button20.Name = "button20";
            button20.Size = new Size(45, 31);
            button20.TabIndex = 21;
            button20.Text = "sin";
            button20.UseVisualStyleBackColor = false;
            button20.Click += buttonSinClick;
            // 
            // button21
            // 
            button21.BackColor = Color.FromArgb(255, 192, 192);
            button21.Location = new Point(227, 85);
            button21.Name = "button21";
            button21.Size = new Size(45, 31);
            button21.TabIndex = 22;
            button21.Text = "x!";
            button21.UseVisualStyleBackColor = false;
            button21.Click += buttonFatorialClick;
            // 
            // button22
            // 
            button22.BackColor = Color.FromArgb(255, 192, 192);
            button22.Location = new Point(21, 77);
            button22.Name = "button22";
            button22.Size = new Size(147, 39);
            button22.TabIndex = 23;
            button22.Text = "Converter para binário";
            button22.UseVisualStyleBackColor = false;
            button22.Click += buttonConverterBinarioClick;
            // 
            // textBox1
            // 
            textBox1.Enabled = false;
            textBox1.Location = new Point(21, 19);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(95, 23);
            textBox1.TabIndex = 24;
            textBox1.Text = "Calculadora Top:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(290, 287);
            Controls.Add(textBox1);
            Controls.Add(button22);
            Controls.Add(button21);
            Controls.Add(button20);
            Controls.Add(button19);
            Controls.Add(button18);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(button13);
            Controls.Add(button14);
            Controls.Add(button15);
            Controls.Add(button10);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(txtDisplay);
            Name = "Form1";
            Text = "Calculadora";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDisplay;
        private Button button2;
        private Button button1;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
        private Button button20;
        private Button button21;
        private Button button22;
        private TextBox textBox1;
    }
}
