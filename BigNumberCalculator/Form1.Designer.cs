namespace BigNumberCalculator
{
    partial class Form1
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
            this.No1TextBox = new System.Windows.Forms.TextBox();
            this.No2TextBox = new System.Windows.Forms.TextBox();
            this.resultTextBox = new System.Windows.Forms.TextBox();
            this.number1Label = new System.Windows.Forms.Label();
            this.number2Label = new System.Windows.Forms.Label();
            this.resultLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.operationTextBox = new System.Windows.Forms.TextBox();
            this.compute = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // No1TextBox
            // 
            this.No1TextBox.Location = new System.Drawing.Point(31, 89);
            this.No1TextBox.Name = "No1TextBox";
            this.No1TextBox.Size = new System.Drawing.Size(481, 20);
            this.No1TextBox.TabIndex = 0;
            // 
            // No2TextBox
            // 
            this.No2TextBox.Location = new System.Drawing.Point(31, 168);
            this.No2TextBox.Name = "No2TextBox";
            this.No2TextBox.Size = new System.Drawing.Size(481, 20);
            this.No2TextBox.TabIndex = 1;
            // 
            // resultTextBox
            // 
            this.resultTextBox.Location = new System.Drawing.Point(31, 254);
            this.resultTextBox.Name = "resultTextBox";
            this.resultTextBox.Size = new System.Drawing.Size(481, 20);
            this.resultTextBox.TabIndex = 2;
            // 
            // number1Label
            // 
            this.number1Label.AutoSize = true;
            this.number1Label.Location = new System.Drawing.Point(28, 73);
            this.number1Label.Name = "number1Label";
            this.number1Label.Size = new System.Drawing.Size(61, 13);
            this.number1Label.TabIndex = 3;
            this.number1Label.Text = "first number";
            // 
            // number2Label
            // 
            this.number2Label.AutoSize = true;
            this.number2Label.Location = new System.Drawing.Point(31, 149);
            this.number2Label.Name = "number2Label";
            this.number2Label.Size = new System.Drawing.Size(80, 13);
            this.number2Label.TabIndex = 4;
            this.number2Label.Text = "second number";
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Location = new System.Drawing.Point(31, 238);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(32, 13);
            this.resultLabel.TabIndex = 5;
            this.resultLabel.Text = "result";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(583, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(51, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "operation";
            // 
            // operationTextBox
            // 
            this.operationTextBox.Location = new System.Drawing.Point(586, 142);
            this.operationTextBox.Name = "operationTextBox";
            this.operationTextBox.Size = new System.Drawing.Size(100, 20);
            this.operationTextBox.TabIndex = 6;
            // 
            // compute
            // 
            this.compute.Location = new System.Drawing.Point(31, 203);
            this.compute.Name = "compute";
            this.compute.Size = new System.Drawing.Size(75, 23);
            this.compute.TabIndex = 8;
            this.compute.Text = "Calculate";
            this.compute.UseVisualStyleBackColor = true;
            this.compute.Click += new System.EventHandler(this.compute_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.compute);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.operationTextBox);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.number2Label);
            this.Controls.Add(this.number1Label);
            this.Controls.Add(this.resultTextBox);
            this.Controls.Add(this.No2TextBox);
            this.Controls.Add(this.No1TextBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox No1TextBox;
        private System.Windows.Forms.TextBox No2TextBox;
        private System.Windows.Forms.TextBox resultTextBox;
        private System.Windows.Forms.Label number1Label;
        private System.Windows.Forms.Label number2Label;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox operationTextBox;
        private System.Windows.Forms.Button compute;
    }
}

