namespace BigNumberCalculator
{
    partial class CalculatorForm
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
            this.no1TextBox = new System.Windows.Forms.TextBox();
            this.no2TextBox = new System.Windows.Forms.TextBox();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.number1Label = new System.Windows.Forms.Label();
            this.number2Label = new System.Windows.Forms.Label();
            this.resultLabel = new System.Windows.Forms.Label();
            this.digit1_btn = new System.Windows.Forms.Button();
            this.digit2_btn = new System.Windows.Forms.Button();
            this.digit3_btn = new System.Windows.Forms.Button();
            this.digit6_btn = new System.Windows.Forms.Button();
            this.digit5_btn = new System.Windows.Forms.Button();
            this.digit4_btn = new System.Windows.Forms.Button();
            this.digit9_btn = new System.Windows.Forms.Button();
            this.digit8_btn = new System.Windows.Forms.Button();
            this.digit7_btn = new System.Windows.Forms.Button();
            this.digit0_btn = new System.Windows.Forms.Button();
            this.plus_btn = new System.Windows.Forms.Button();
            this.minus_btn = new System.Windows.Forms.Button();
            this.multiply_btn = new System.Windows.Forms.Button();
            this.divide_btn = new System.Windows.Forms.Button();
            this.equal_btn = new System.Windows.Forms.Button();
            this.sqrt_btn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // no1TextBox
            // 
            this.no1TextBox.Location = new System.Drawing.Point(12, 25);
            this.no1TextBox.Name = "no1TextBox";
            this.no1TextBox.ReadOnly = true;
            this.no1TextBox.Size = new System.Drawing.Size(481, 20);
            this.no1TextBox.TabIndex = 0;
            // 
            // no2TextBox
            // 
            this.no2TextBox.Location = new System.Drawing.Point(12, 64);
            this.no2TextBox.Name = "no2TextBox";
            this.no2TextBox.ReadOnly = true;
            this.no2TextBox.Size = new System.Drawing.Size(481, 20);
            this.no2TextBox.TabIndex = 1;
            // 
            // resultTextBox
            // 
            this.resultTextBox.Location = new System.Drawing.Point(12, 104);
            this.resultTextBox.Name = "resultTextBox";
            this.resultTextBox.ReadOnly = true;
            this.resultTextBox.Size = new System.Drawing.Size(481, 20);
            this.resultTextBox.TabIndex = 2;
            // 
            // number1Label
            // 
            this.number1Label.AutoSize = true;
            this.number1Label.Location = new System.Drawing.Point(9, 9);
            this.number1Label.Name = "number1Label";
            this.number1Label.Size = new System.Drawing.Size(61, 13);
            this.number1Label.TabIndex = 3;
            this.number1Label.Text = "first number";
            // 
            // number2Label
            // 
            this.number2Label.AutoSize = true;
            this.number2Label.Location = new System.Drawing.Point(9, 48);
            this.number2Label.Name = "number2Label";
            this.number2Label.Size = new System.Drawing.Size(80, 13);
            this.number2Label.TabIndex = 4;
            this.number2Label.Text = "second number";
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Location = new System.Drawing.Point(12, 87);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(32, 13);
            this.resultLabel.TabIndex = 5;
            this.resultLabel.Text = "result";
            // 
            // digit1_btn
            // 
            this.digit1_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit1_btn.Location = new System.Drawing.Point(28, 151);
            this.digit1_btn.Name = "digit1_btn";
            this.digit1_btn.Size = new System.Drawing.Size(40, 40);
            this.digit1_btn.TabIndex = 9;
            this.digit1_btn.Text = "1";
            this.digit1_btn.UseVisualStyleBackColor = true;
            this.digit1_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit2_btn
            // 
            this.digit2_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit2_btn.Location = new System.Drawing.Point(74, 151);
            this.digit2_btn.Name = "digit2_btn";
            this.digit2_btn.Size = new System.Drawing.Size(40, 40);
            this.digit2_btn.TabIndex = 10;
            this.digit2_btn.Text = "2";
            this.digit2_btn.UseVisualStyleBackColor = true;
            this.digit2_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit3_btn
            // 
            this.digit3_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit3_btn.Location = new System.Drawing.Point(120, 151);
            this.digit3_btn.Name = "digit3_btn";
            this.digit3_btn.Size = new System.Drawing.Size(40, 40);
            this.digit3_btn.TabIndex = 11;
            this.digit3_btn.Text = "3";
            this.digit3_btn.UseVisualStyleBackColor = true;
            this.digit3_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit6_btn
            // 
            this.digit6_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit6_btn.Location = new System.Drawing.Point(120, 197);
            this.digit6_btn.Name = "digit6_btn";
            this.digit6_btn.Size = new System.Drawing.Size(40, 40);
            this.digit6_btn.TabIndex = 14;
            this.digit6_btn.Text = "6";
            this.digit6_btn.UseVisualStyleBackColor = true;
            this.digit6_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit5_btn
            // 
            this.digit5_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit5_btn.Location = new System.Drawing.Point(74, 197);
            this.digit5_btn.Name = "digit5_btn";
            this.digit5_btn.Size = new System.Drawing.Size(40, 40);
            this.digit5_btn.TabIndex = 13;
            this.digit5_btn.Text = "5";
            this.digit5_btn.UseVisualStyleBackColor = true;
            this.digit5_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit4_btn
            // 
            this.digit4_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit4_btn.Location = new System.Drawing.Point(28, 197);
            this.digit4_btn.Name = "digit4_btn";
            this.digit4_btn.Size = new System.Drawing.Size(40, 40);
            this.digit4_btn.TabIndex = 12;
            this.digit4_btn.Text = "4";
            this.digit4_btn.UseVisualStyleBackColor = true;
            this.digit4_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit9_btn
            // 
            this.digit9_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit9_btn.Location = new System.Drawing.Point(120, 243);
            this.digit9_btn.Name = "digit9_btn";
            this.digit9_btn.Size = new System.Drawing.Size(40, 40);
            this.digit9_btn.TabIndex = 17;
            this.digit9_btn.Text = "9";
            this.digit9_btn.UseVisualStyleBackColor = true;
            this.digit9_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit8_btn
            // 
            this.digit8_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit8_btn.Location = new System.Drawing.Point(74, 243);
            this.digit8_btn.Name = "digit8_btn";
            this.digit8_btn.Size = new System.Drawing.Size(40, 40);
            this.digit8_btn.TabIndex = 16;
            this.digit8_btn.Text = "8";
            this.digit8_btn.UseVisualStyleBackColor = true;
            this.digit8_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit7_btn
            // 
            this.digit7_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit7_btn.Location = new System.Drawing.Point(28, 243);
            this.digit7_btn.Name = "digit7_btn";
            this.digit7_btn.Size = new System.Drawing.Size(40, 40);
            this.digit7_btn.TabIndex = 15;
            this.digit7_btn.Text = "7";
            this.digit7_btn.UseVisualStyleBackColor = true;
            this.digit7_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // digit0_btn
            // 
            this.digit0_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit0_btn.Location = new System.Drawing.Point(28, 289);
            this.digit0_btn.Name = "digit0_btn";
            this.digit0_btn.Size = new System.Drawing.Size(40, 40);
            this.digit0_btn.TabIndex = 18;
            this.digit0_btn.Text = "0";
            this.digit0_btn.UseVisualStyleBackColor = true;
            this.digit0_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // plus_btn
            // 
            this.plus_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plus_btn.Location = new System.Drawing.Point(166, 151);
            this.plus_btn.Name = "plus_btn";
            this.plus_btn.Size = new System.Drawing.Size(40, 40);
            this.plus_btn.TabIndex = 19;
            this.plus_btn.Text = "+";
            this.plus_btn.UseVisualStyleBackColor = true;
            this.plus_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // minus_btn
            // 
            this.minus_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minus_btn.Location = new System.Drawing.Point(166, 197);
            this.minus_btn.Name = "minus_btn";
            this.minus_btn.Size = new System.Drawing.Size(40, 40);
            this.minus_btn.TabIndex = 20;
            this.minus_btn.Text = "-";
            this.minus_btn.UseVisualStyleBackColor = true;
            this.minus_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // multiply_btn
            // 
            this.multiply_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.multiply_btn.Location = new System.Drawing.Point(166, 243);
            this.multiply_btn.Name = "multiply_btn";
            this.multiply_btn.Size = new System.Drawing.Size(40, 40);
            this.multiply_btn.TabIndex = 21;
            this.multiply_btn.Text = "*";
            this.multiply_btn.UseVisualStyleBackColor = true;
            this.multiply_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // divide_btn
            // 
            this.divide_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.divide_btn.Location = new System.Drawing.Point(166, 289);
            this.divide_btn.Name = "divide_btn";
            this.divide_btn.Size = new System.Drawing.Size(40, 40);
            this.divide_btn.TabIndex = 22;
            this.divide_btn.Text = "/";
            this.divide_btn.UseVisualStyleBackColor = true;
            this.divide_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // equal_btn
            // 
            this.equal_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.equal_btn.Location = new System.Drawing.Point(74, 289);
            this.equal_btn.Name = "equal_btn";
            this.equal_btn.Size = new System.Drawing.Size(40, 40);
            this.equal_btn.TabIndex = 23;
            this.equal_btn.Text = "=";
            this.equal_btn.UseVisualStyleBackColor = true;
            this.equal_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // sqrt_btn
            // 
            this.sqrt_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sqrt_btn.Location = new System.Drawing.Point(120, 289);
            this.sqrt_btn.Name = "sqrt_btn";
            this.sqrt_btn.Size = new System.Drawing.Size(40, 40);
            this.sqrt_btn.TabIndex = 24;
            this.sqrt_btn.Text = "√";
            this.sqrt_btn.UseVisualStyleBackColor = true;
            this.sqrt_btn.Click += new System.EventHandler(this.CalculatorButton_Click);
            // 
            // CalculatorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.sqrt_btn);
            this.Controls.Add(this.equal_btn);
            this.Controls.Add(this.divide_btn);
            this.Controls.Add(this.multiply_btn);
            this.Controls.Add(this.minus_btn);
            this.Controls.Add(this.plus_btn);
            this.Controls.Add(this.digit0_btn);
            this.Controls.Add(this.digit9_btn);
            this.Controls.Add(this.digit8_btn);
            this.Controls.Add(this.digit7_btn);
            this.Controls.Add(this.digit6_btn);
            this.Controls.Add(this.digit5_btn);
            this.Controls.Add(this.digit4_btn);
            this.Controls.Add(this.digit3_btn);
            this.Controls.Add(this.digit2_btn);
            this.Controls.Add(this.digit1_btn);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.number2Label);
            this.Controls.Add(this.number1Label);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(this.no2TextBox);
            this.Controls.Add(this.no1TextBox);
            this.Name = "CalculatorForm";
            this.Text = "Calculator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox no1TextBox;
        private System.Windows.Forms.TextBox no2TextBox;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.Label number1Label;
        private System.Windows.Forms.Label number2Label;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Button digit1_btn;
        private System.Windows.Forms.Button digit2_btn;
        private System.Windows.Forms.Button digit3_btn;
        private System.Windows.Forms.Button digit6_btn;
        private System.Windows.Forms.Button digit5_btn;
        private System.Windows.Forms.Button digit4_btn;
        private System.Windows.Forms.Button digit9_btn;
        private System.Windows.Forms.Button digit8_btn;
        private System.Windows.Forms.Button digit7_btn;
        private System.Windows.Forms.Button digit0_btn;
        private System.Windows.Forms.Button plus_btn;
        private System.Windows.Forms.Button minus_btn;
        private System.Windows.Forms.Button multiply_btn;
        private System.Windows.Forms.Button divide_btn;
        private System.Windows.Forms.Button equal_btn;
        private System.Windows.Forms.Button sqrt_btn;
    }
}

