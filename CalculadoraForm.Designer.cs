namespace Calculadora
{
    partial class CalculadoraForm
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
            txtDisplay = new TextBox();
            panel2 = new Panel();
            btnLimpiar = new Button();
            btnDecimal = new Button();
            btn0 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            panel3 = new Panel();
            btnIgual = new Button();
            btnDivision = new Button();
            btnMultiplicacion = new Button();
            btnResta = new Button();
            btnSuma = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(txtDisplay);
            panel1.Location = new Point(31, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(735, 133);
            panel1.TabIndex = 0;
            // 
            // txtDisplay
            // 
            txtDisplay.Location = new Point(3, 3);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(729, 23);
            txtDisplay.TabIndex = 0;
            //txtDisplay.TextChanged += textBox1_TextChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(btnDecimal);
            panel2.Controls.Add(btn0);
            panel2.Controls.Add(btn3);
            panel2.Controls.Add(btn2);
            panel2.Controls.Add(btn1);
            panel2.Controls.Add(btn6);
            panel2.Controls.Add(btn5);
            panel2.Controls.Add(btn4);
            panel2.Controls.Add(btn9);
            panel2.Controls.Add(btn8);
            panel2.Controls.Add(btn7);
            panel2.Location = new Point(31, 151);
            panel2.Name = "panel2";
            panel2.Size = new Size(392, 195);
            panel2.TabIndex = 1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(291, 169);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "borrar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnDecimal
            // 
            btnDecimal.Location = new Point(15, 169);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(75, 23);
            btnDecimal.TabIndex = 10;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = true;
            // 
            // btn0
            // 
            btn0.Location = new Point(150, 169);
            btn0.Name = "btn0";
            btn0.Size = new Size(75, 23);
            btn0.TabIndex = 9;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            // 
            // btn3
            // 
            btn3.Location = new Point(291, 122);
            btn3.Name = "btn3";
            btn3.Size = new Size(75, 23);
            btn3.TabIndex = 8;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            // 
            // btn2
            // 
            btn2.Location = new Point(150, 122);
            btn2.Name = "btn2";
            btn2.Size = new Size(75, 23);
            btn2.TabIndex = 7;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            // 
            // btn1
            // 
            btn1.Location = new Point(15, 122);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 23);
            btn1.TabIndex = 6;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            // 
            // btn6
            // 
            btn6.Location = new Point(291, 66);
            btn6.Name = "btn6";
            btn6.Size = new Size(75, 23);
            btn6.TabIndex = 5;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            // 
            // btn5
            // 
            btn5.Location = new Point(150, 65);
            btn5.Name = "btn5";
            btn5.Size = new Size(75, 23);
            btn5.TabIndex = 4;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            // 
            // btn4
            // 
            btn4.Location = new Point(15, 65);
            btn4.Name = "btn4";
            btn4.Size = new Size(75, 23);
            btn4.TabIndex = 3;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            // 
            // btn9
            // 
            btn9.Location = new Point(291, 11);
            btn9.Name = "btn9";
            btn9.Size = new Size(75, 23);
            btn9.TabIndex = 2;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            //btn9.Click += button3_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(150, 11);
            btn8.Name = "btn8";
            btn8.Size = new Size(75, 23);
            btn8.TabIndex = 1;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            // 
            // btn7
            // 
            btn7.Location = new Point(15, 11);
            btn7.Name = "btn7";
            btn7.Size = new Size(75, 23);
            btn7.TabIndex = 0;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnIgual);
            panel3.Controls.Add(btnDivision);
            panel3.Controls.Add(btnMultiplicacion);
            panel3.Controls.Add(btnResta);
            panel3.Controls.Add(btnSuma);
            panel3.Location = new Point(429, 151);
            panel3.Name = "panel3";
            panel3.Size = new Size(337, 195);
            panel3.TabIndex = 2;
            // 
            // btnIgual
            // 
            btnIgual.Location = new Point(115, 158);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(75, 23);
            btnIgual.TabIndex = 4;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            // 
            // btnDivision
            // 
            btnDivision.Location = new Point(115, 122);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(75, 23);
            btnDivision.TabIndex = 3;
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = true;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.Location = new Point(115, 83);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(75, 23);
            btnMultiplicacion.TabIndex = 2;
            btnMultiplicacion.Text = "*";
            btnMultiplicacion.UseVisualStyleBackColor = true;
            // 
            // btnResta
            // 
            btnResta.Location = new Point(115, 44);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(75, 23);
            btnResta.TabIndex = 1;
            btnResta.Text = "-";
            btnResta.UseVisualStyleBackColor = true;
            // 
            // btnSuma
            // 
            btnSuma.Location = new Point(115, 11);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(75, 23);
            btnSuma.TabIndex = 0;
            btnSuma.Text = "+";
            btnSuma.UseVisualStyleBackColor = true;
            //btnSuma.Click += this.btnSuma_Click;
            // 
            // CalculadoraForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "CalculadoraForm";
            Text = "Form1";
            //Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private TextBox txtDisplay;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btn0;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnIgual;
        private Button btnDivision;
        private Button btnMultiplicacion;
        private Button btnResta;
        private Button btnSuma;
        private Button btnLimpiar;
        private Button btnDecimal;
    }
}
