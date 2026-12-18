namespace WindowsFormsApp
{
    partial class ShopForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListView listView_main;

        private System.Windows.Forms.ColumnHeader column_Name;
        private System.Windows.Forms.Button button_Info;
        private System.Windows.Forms.Button button_Remove;
        private System.Windows.Forms.Label label_Gold;
        private System.Windows.Forms.Button button_Buy;
        private System.Windows.Forms.ColumnHeader column_Yield;
        private System.Windows.Forms.HelpProvider helpProvider1;
        private System.Windows.Forms.ComboBox comboBox_GroupBy;
        private System.Windows.Forms.ComboBox comboBox_SortBy;
        private System.Windows.Forms.CheckBox checkBox_SortedInverse;
        private System.Windows.Forms.CheckBox checkBox_Group;
        private System.Windows.Forms.CheckBox checkBox_Sort;
        private System.Windows.Forms.ColumnHeader column_Price;
        private System.Windows.Forms.Button button_AddRandom;
        private System.Windows.Forms.ComboBox comboBox_AddRandom;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.CheckBox checkBox_HideB;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.listView_main = new System.Windows.Forms.ListView();
            this.column_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Yield = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Price = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button_Info = new System.Windows.Forms.Button();
            this.button_Remove = new System.Windows.Forms.Button();
            this.label_Gold = new System.Windows.Forms.Label();
            this.button_Buy = new System.Windows.Forms.Button();
            this.helpProvider1 = new System.Windows.Forms.HelpProvider();
            this.comboBox_GroupBy = new System.Windows.Forms.ComboBox();
            this.comboBox_SortBy = new System.Windows.Forms.ComboBox();
            this.checkBox_SortedInverse = new System.Windows.Forms.CheckBox();
            this.checkBox_Group = new System.Windows.Forms.CheckBox();
            this.checkBox_Sort = new System.Windows.Forms.CheckBox();
            this.button_AddRandom = new System.Windows.Forms.Button();
            this.comboBox_AddRandom = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.checkBox_HideB = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // listView_main
            // 
            this.listView_main.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_Name,
            this.column_Yield,
            this.column_Price});
            this.listView_main.HideSelection = false;
            this.listView_main.Location = new System.Drawing.Point(125, 93);
            this.listView_main.Name = "listView_main";
            this.listView_main.Size = new System.Drawing.Size(406, 324);
            this.listView_main.TabIndex = 0;
            this.listView_main.UseCompatibleStateImageBehavior = false;
            this.listView_main.View = System.Windows.Forms.View.Details;
            // 
            // column_Name
            // 
            this.column_Name.Text = "Name";
            this.column_Name.Width = 132;
            // 
            // column_Yield
            // 
            this.column_Yield.Text = "Yield";
            this.column_Yield.Width = 132;
            // 
            // column_Price
            // 
            this.column_Price.Text = "Price";
            this.column_Price.Width = 132;
            // 
            // button_Info
            // 
            this.button_Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Info.Location = new System.Drawing.Point(28, 304);
            this.button_Info.Name = "button_Info";
            this.button_Info.Size = new System.Drawing.Size(80, 34);
            this.button_Info.TabIndex = 1;
            this.button_Info.Text = "Info";
            this.button_Info.UseVisualStyleBackColor = true;
            this.button_Info.Visible = false;
            this.button_Info.Click += new System.EventHandler(this.button_Info_Click);
            // 
            // button_Remove
            // 
            this.button_Remove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Remove.Location = new System.Drawing.Point(28, 345);
            this.button_Remove.Name = "button_Remove";
            this.button_Remove.Size = new System.Drawing.Size(80, 34);
            this.button_Remove.TabIndex = 3;
            this.button_Remove.Text = "Del";
            this.button_Remove.UseVisualStyleBackColor = true;
            this.button_Remove.Visible = false;
            this.button_Remove.Click += new System.EventHandler(this.button_Remove_Click);
            // 
            // label_Gold
            // 
            this.label_Gold.AutoSize = true;
            this.label_Gold.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label_Gold.ForeColor = System.Drawing.Color.Black;
            this.label_Gold.Location = new System.Drawing.Point(203, 40);
            this.label_Gold.Name = "label_Gold";
            this.label_Gold.Size = new System.Drawing.Size(47, 20);
            this.label_Gold.TabIndex = 8;
            this.label_Gold.Text = "Gold";
            // 
            // button_Buy
            // 
            this.button_Buy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Buy.Location = new System.Drawing.Point(28, 93);
            this.button_Buy.Name = "button_Buy";
            this.button_Buy.Size = new System.Drawing.Size(75, 34);
            this.button_Buy.TabIndex = 9;
            this.button_Buy.Text = "Buy";
            this.button_Buy.UseVisualStyleBackColor = true;
            this.button_Buy.Click += new System.EventHandler(this.button_Buy_Click);
            // 
            // comboBox_GroupBy
            // 
            this.comboBox_GroupBy.FormattingEnabled = true;
            this.comboBox_GroupBy.Location = new System.Drawing.Point(426, 435);
            this.comboBox_GroupBy.Name = "comboBox_GroupBy";
            this.comboBox_GroupBy.Size = new System.Drawing.Size(97, 21);
            this.comboBox_GroupBy.TabIndex = 33;
            this.comboBox_GroupBy.SelectedIndexChanged += new System.EventHandler(this.comboBox_GroupBy_SelectedIndexChanged);
            // 
            // comboBox_SortBy
            // 
            this.comboBox_SortBy.FormattingEnabled = true;
            this.comboBox_SortBy.Location = new System.Drawing.Point(212, 433);
            this.comboBox_SortBy.Name = "comboBox_SortBy";
            this.comboBox_SortBy.Size = new System.Drawing.Size(97, 21);
            this.comboBox_SortBy.TabIndex = 32;
            this.comboBox_SortBy.SelectedIndexChanged += new System.EventHandler(this.comboBox_SortBy_SelectedIndexChanged);
            // 
            // checkBox_SortedInverse
            // 
            this.checkBox_SortedInverse.AutoSize = true;
            this.checkBox_SortedInverse.Location = new System.Drawing.Point(130, 460);
            this.checkBox_SortedInverse.Name = "checkBox_SortedInverse";
            this.checkBox_SortedInverse.Size = new System.Drawing.Size(76, 17);
            this.checkBox_SortedInverse.TabIndex = 31;
            this.checkBox_SortedInverse.Text = "Ascending";
            this.checkBox_SortedInverse.UseVisualStyleBackColor = true;
            this.checkBox_SortedInverse.CheckedChanged += new System.EventHandler(this.checkBox_SortedInverse_CheckedChanged);
            // 
            // checkBox_Group
            // 
            this.checkBox_Group.AutoSize = true;
            this.checkBox_Group.Location = new System.Drawing.Point(351, 437);
            this.checkBox_Group.Name = "checkBox_Group";
            this.checkBox_Group.Size = new System.Drawing.Size(69, 17);
            this.checkBox_Group.TabIndex = 29;
            this.checkBox_Group.Text = "Group by";
            this.checkBox_Group.UseVisualStyleBackColor = true;
            this.checkBox_Group.CheckedChanged += new System.EventHandler(this.checkBox_Group_CheckedChanged);
            // 
            // checkBox_Sort
            // 
            this.checkBox_Sort.AutoSize = true;
            this.checkBox_Sort.Location = new System.Drawing.Point(130, 437);
            this.checkBox_Sort.Name = "checkBox_Sort";
            this.checkBox_Sort.Size = new System.Drawing.Size(59, 17);
            this.checkBox_Sort.TabIndex = 28;
            this.checkBox_Sort.Text = "Sort by";
            this.checkBox_Sort.UseVisualStyleBackColor = true;
            this.checkBox_Sort.CheckedChanged += new System.EventHandler(this.checkBox_Sort_CheckedChanged);
            // 
            // button_AddRandom
            // 
            this.button_AddRandom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_AddRandom.Location = new System.Drawing.Point(28, 238);
            this.button_AddRandom.Name = "button_AddRandom";
            this.button_AddRandom.Size = new System.Drawing.Size(80, 59);
            this.button_AddRandom.TabIndex = 34;
            this.button_AddRandom.Text = "Add Random";
            this.button_AddRandom.UseVisualStyleBackColor = true;
            this.button_AddRandom.Click += new System.EventHandler(this.button_AddRandom_Click);
            // 
            // comboBox_AddRandom
            // 
            this.comboBox_AddRandom.FormattingEnabled = true;
            this.comboBox_AddRandom.Location = new System.Drawing.Point(28, 211);
            this.comboBox_AddRandom.Name = "comboBox_AddRandom";
            this.comboBox_AddRandom.Size = new System.Drawing.Size(80, 21);
            this.comboBox_AddRandom.TabIndex = 35;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApp.Properties.Resources.Coin;
            this.pictureBox1.Location = new System.Drawing.Point(147, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 36;
            this.pictureBox1.TabStop = false;
            // 
            // checkBox_HideB
            // 
            this.checkBox_HideB.AutoSize = true;
            this.checkBox_HideB.Location = new System.Drawing.Point(28, 399);
            this.checkBox_HideB.Name = "checkBox_HideB";
            this.checkBox_HideB.Size = new System.Drawing.Size(85, 17);
            this.checkBox_HideB.TabIndex = 37;
            this.checkBox_HideB.Text = "Hide Bought";
            this.checkBox_HideB.UseVisualStyleBackColor = true;
            this.checkBox_HideB.CheckedChanged += new System.EventHandler(this.checkBox_HideB_CheckedChanged);
            // 
            // ShopForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(554, 491);
            this.Controls.Add(this.checkBox_HideB);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.comboBox_AddRandom);
            this.Controls.Add(this.button_AddRandom);
            this.Controls.Add(this.comboBox_GroupBy);
            this.Controls.Add(this.comboBox_SortBy);
            this.Controls.Add(this.checkBox_SortedInverse);
            this.Controls.Add(this.checkBox_Group);
            this.Controls.Add(this.checkBox_Sort);
            this.Controls.Add(this.button_Buy);
            this.Controls.Add(this.label_Gold);
            this.Controls.Add(this.button_Remove);
            this.Controls.Add(this.button_Info);
            this.Controls.Add(this.listView_main);
            this.MaximumSize = new System.Drawing.Size(570, 530);
            this.MinimumSize = new System.Drawing.Size(570, 530);
            this.Name = "ShopForm";
            this.Text = "Selector";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

