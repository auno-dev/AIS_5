namespace WindowsFormsApp
{
    partial class EditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBox_BaseYieldInput;
        private System.Windows.Forms.TextBox textBox_PriceInput;
        private System.Windows.Forms.Label label_Yield;
        private System.Windows.Forms.Label label_Price;
        private System.Windows.Forms.Button button_Apply;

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
            this.textBox_BaseYieldInput = new System.Windows.Forms.TextBox();
            this.textBox_PriceInput = new System.Windows.Forms.TextBox();
            this.label_Yield = new System.Windows.Forms.Label();
            this.label_Price = new System.Windows.Forms.Label();
            this.button_Apply = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox_YieldInput
            // 
            this.textBox_BaseYieldInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_BaseYieldInput.Location = new System.Drawing.Point(134, 82);
            this.textBox_BaseYieldInput.Name = "textBox_BaseYieldInput";
            this.textBox_BaseYieldInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_BaseYieldInput.TabIndex = 4;
            this.textBox_BaseYieldInput.TextChanged += new System.EventHandler(this.textBox_BaseYieldInput_TextChanged);
            // 
            // textBox_PriceInput
            // 
            this.textBox_PriceInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.textBox_PriceInput.Location = new System.Drawing.Point(134, 114);
            this.textBox_PriceInput.Name = "textBox_PriceInput";
            this.textBox_PriceInput.Size = new System.Drawing.Size(131, 26);
            this.textBox_PriceInput.TabIndex = 6;
            this.textBox_PriceInput.TextChanged += new System.EventHandler(this.textBox_PriceInput_TextChanged);
            // 
            // label_Yield
            // 
            this.label_Yield.AutoSize = true;
            this.label_Yield.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Yield.Location = new System.Drawing.Point(36, 82);
            this.label_Yield.Name = "label_Yield";
            this.label_Yield.Size = new System.Drawing.Size(43, 17);
            this.label_Yield.TabIndex = 11;
            this.label_Yield.Text = "Yield:";
            // 
            // label_Price
            // 
            this.label_Price.AutoSize = true;
            this.label_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_Price.Location = new System.Drawing.Point(36, 114);
            this.label_Price.Name = "label_Price";
            this.label_Price.Size = new System.Drawing.Size(44, 17);
            this.label_Price.TabIndex = 13;
            this.label_Price.Text = "Price:";
            // 
            // button_Apply
            // 
            this.button_Apply.Location = new System.Drawing.Point(306, 22);
            this.button_Apply.Name = "button_Apply";
            this.button_Apply.Size = new System.Drawing.Size(75, 34);
            this.button_Apply.TabIndex = 16;
            this.button_Apply.Text = "Apply";
            this.button_Apply.UseVisualStyleBackColor = true;
            this.button_Apply.Click += new System.EventHandler(this.button_Apply_Click);
            // 
            // EditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(414, 211);
            this.Controls.Add(this.button_Apply);
            this.Controls.Add(this.label_Price);
            this.Controls.Add(this.label_Yield);
            this.Controls.Add(this.textBox_PriceInput);
            this.Controls.Add(this.textBox_BaseYieldInput);
            this.MaximumSize = new System.Drawing.Size(430, 250);
            this.MinimumSize = new System.Drawing.Size(430, 250);
            this.Name = "EditForm";
            this.Text = "Info";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}