namespace WindowsFormsApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button button_Shop;

        private System.Windows.Forms.ListView listView_PlayerUnits;
        private System.Windows.Forms.CheckBox checkBox_Group;
        private System.Windows.Forms.CheckBox checkBox_Sort;
        private System.Windows.Forms.ColumnHeader column_Name;
        private System.Windows.Forms.ColumnHeader column_Level;
        private System.Windows.Forms.Button button_Sell;
        private System.Windows.Forms.ColumnHeader column_Yield;
        private System.Windows.Forms.Label label_Gold;
        private System.Windows.Forms.CheckBox checkBox_SortedInverse;
        private System.Windows.Forms.ColumnHeader column_Price;
        private System.Windows.Forms.ComboBox comboBox_SortBy;
        private System.Windows.Forms.ComboBox comboBox_GroupBy;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ProgressBar progressBar_Earn;
        private System.Windows.Forms.Button button_Prestige;
        private System.Windows.Forms.Label label_TotalYieldName;
        private System.Windows.Forms.Label label_TotalYield;
        private System.Windows.Forms.Label label_YieldMultiplier;
        private System.Windows.Forms.Label label_PrestigeLvl;
        private System.Windows.Forms.Label label_YMName;
        private System.Windows.Forms.Label label_PLName;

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
            this.button_Shop = new System.Windows.Forms.Button();
            this.listView_PlayerUnits = new System.Windows.Forms.ListView();
            this.column_Name = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Level = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Yield = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.column_Price = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.checkBox_Group = new System.Windows.Forms.CheckBox();
            this.checkBox_Sort = new System.Windows.Forms.CheckBox();
            this.button_Sell = new System.Windows.Forms.Button();
            this.label_Gold = new System.Windows.Forms.Label();
            this.checkBox_SortedInverse = new System.Windows.Forms.CheckBox();
            this.comboBox_SortBy = new System.Windows.Forms.ComboBox();
            this.comboBox_GroupBy = new System.Windows.Forms.ComboBox();
            this.progressBar_Earn = new System.Windows.Forms.ProgressBar();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.button_Prestige = new System.Windows.Forms.Button();
            this.label_TotalYieldName = new System.Windows.Forms.Label();
            this.label_TotalYield = new System.Windows.Forms.Label();
            this.label_YieldMultiplier = new System.Windows.Forms.Label();
            this.label_PrestigeLvl = new System.Windows.Forms.Label();
            this.label_YMName = new System.Windows.Forms.Label();
            this.label_PLName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // button_Shop
            // 
            this.button_Shop.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Shop.Location = new System.Drawing.Point(22, 140);
            this.button_Shop.Name = "button_Shop";
            this.button_Shop.Size = new System.Drawing.Size(75, 34);
            this.button_Shop.TabIndex = 0;
            this.button_Shop.Text = "Shop";
            this.button_Shop.UseVisualStyleBackColor = true;
            this.button_Shop.Click += new System.EventHandler(this.button_Shop_Click);
            // 
            // listView_PlayerUnits
            // 
            this.listView_PlayerUnits.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.column_Name,
            this.column_Level,
            this.column_Yield,
            this.column_Price});
            this.listView_PlayerUnits.HideSelection = false;
            this.listView_PlayerUnits.Location = new System.Drawing.Point(122, 88);
            this.listView_PlayerUnits.Name = "listView_PlayerUnits";
            this.listView_PlayerUnits.Size = new System.Drawing.Size(406, 324);
            this.listView_PlayerUnits.TabIndex = 1;
            this.listView_PlayerUnits.UseCompatibleStateImageBehavior = false;
            this.listView_PlayerUnits.View = System.Windows.Forms.View.Details;
            // 
            // column_Name
            // 
            this.column_Name.Text = "Name";
            this.column_Name.Width = 132;
            // 
            // column_Level
            // 
            this.column_Level.Text = "Level";
            this.column_Level.Width = 66;
            // 
            // column_Yield
            // 
            this.column_Yield.Text = "Yield";
            this.column_Yield.Width = 99;
            // 
            // column_Price
            // 
            this.column_Price.Text = "Sell Price";
            this.column_Price.Width = 99;
            // 
            // checkBox_Group
            // 
            this.checkBox_Group.AutoSize = true;
            this.checkBox_Group.Location = new System.Drawing.Point(348, 433);
            this.checkBox_Group.Name = "checkBox_Group";
            this.checkBox_Group.Size = new System.Drawing.Size(69, 17);
            this.checkBox_Group.TabIndex = 15;
            this.checkBox_Group.Text = "Group by";
            this.checkBox_Group.UseVisualStyleBackColor = true;
            this.checkBox_Group.CheckedChanged += new System.EventHandler(this.checkBox_Group_CheckedChanged);
            // 
            // checkBox_Sort
            // 
            this.checkBox_Sort.AutoSize = true;
            this.checkBox_Sort.Location = new System.Drawing.Point(121, 435);
            this.checkBox_Sort.Name = "checkBox_Sort";
            this.checkBox_Sort.Size = new System.Drawing.Size(59, 17);
            this.checkBox_Sort.TabIndex = 13;
            this.checkBox_Sort.Text = "Sort by";
            this.checkBox_Sort.UseVisualStyleBackColor = true;
            this.checkBox_Sort.CheckedChanged += new System.EventHandler(this.checkBox_Sort_CheckedChanged);
            // 
            // button_Sell
            // 
            this.button_Sell.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Sell.Location = new System.Drawing.Point(22, 88);
            this.button_Sell.Name = "button_Sell";
            this.button_Sell.Size = new System.Drawing.Size(75, 34);
            this.button_Sell.TabIndex = 18;
            this.button_Sell.Text = "Sell";
            this.button_Sell.UseVisualStyleBackColor = true;
            this.button_Sell.Click += new System.EventHandler(this.button_Sell_Click);
            // 
            // label_Gold
            // 
            this.label_Gold.AutoSize = true;
            this.label_Gold.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_Gold.ForeColor = System.Drawing.Color.Black;
            this.label_Gold.Location = new System.Drawing.Point(287, 36);
            this.label_Gold.Name = "label_Gold";
            this.label_Gold.Size = new System.Drawing.Size(47, 20);
            this.label_Gold.TabIndex = 19;
            this.label_Gold.Text = "Gold";
            // 
            // checkBox_SortedInverse
            // 
            this.checkBox_SortedInverse.AutoSize = true;
            this.checkBox_SortedInverse.Location = new System.Drawing.Point(121, 458);
            this.checkBox_SortedInverse.Name = "checkBox_SortedInverse";
            this.checkBox_SortedInverse.Size = new System.Drawing.Size(76, 17);
            this.checkBox_SortedInverse.TabIndex = 23;
            this.checkBox_SortedInverse.Text = "Ascending";
            this.checkBox_SortedInverse.UseVisualStyleBackColor = true;
            this.checkBox_SortedInverse.CheckedChanged += new System.EventHandler(this.checkBox_SortedInverse_CheckedChanged);
            // 
            // comboBox_SortBy
            // 
            this.comboBox_SortBy.FormattingEnabled = true;
            this.comboBox_SortBy.Location = new System.Drawing.Point(203, 431);
            this.comboBox_SortBy.Name = "comboBox_SortBy";
            this.comboBox_SortBy.Size = new System.Drawing.Size(97, 21);
            this.comboBox_SortBy.TabIndex = 24;
            this.comboBox_SortBy.SelectedIndexChanged += new System.EventHandler(this.comboBox_SortedBy_SelectedIndexChanged);
            // 
            // comboBox_GroupBy
            // 
            this.comboBox_GroupBy.FormattingEnabled = true;
            this.comboBox_GroupBy.Location = new System.Drawing.Point(423, 431);
            this.comboBox_GroupBy.Name = "comboBox_GroupBy";
            this.comboBox_GroupBy.Size = new System.Drawing.Size(97, 21);
            this.comboBox_GroupBy.TabIndex = 25;
            this.comboBox_GroupBy.SelectedIndexChanged += new System.EventHandler(this.comboBox_GroupBy_SelectedIndexChanged);
            // 
            // progressBar_Earn
            // 
            this.progressBar_Earn.Location = new System.Drawing.Point(142, 36);
            this.progressBar_Earn.Name = "progressBar_Earn";
            this.progressBar_Earn.Size = new System.Drawing.Size(88, 23);
            this.progressBar_Earn.TabIndex = 38;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApp.Properties.Resources.Coin;
            this.pictureBox1.Location = new System.Drawing.Point(236, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 26;
            this.pictureBox1.TabStop = false;
            // 
            // button_Prestige
            // 
            this.button_Prestige.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button_Prestige.Location = new System.Drawing.Point(22, 213);
            this.button_Prestige.Name = "button_Prestige";
            this.button_Prestige.Size = new System.Drawing.Size(75, 39);
            this.button_Prestige.TabIndex = 39;
            this.button_Prestige.Text = "Prestige";
            this.button_Prestige.UseVisualStyleBackColor = true;
            this.button_Prestige.Click += new System.EventHandler(this.button_Prestige_Click);
            // 
            // label_TotalYieldName
            // 
            this.label_TotalYieldName.AutoSize = true;
            this.label_TotalYieldName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_TotalYieldName.Location = new System.Drawing.Point(12, 385);
            this.label_TotalYieldName.Name = "label_TotalYieldName";
            this.label_TotalYieldName.Size = new System.Drawing.Size(79, 17);
            this.label_TotalYieldName.TabIndex = 40;
            this.label_TotalYieldName.Text = "Total Yield:";
            // 
            // label_TotalYield
            // 
            this.label_TotalYield.AutoSize = true;
            this.label_TotalYield.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_TotalYield.Location = new System.Drawing.Point(12, 402);
            this.label_TotalYield.Name = "label_TotalYield";
            this.label_TotalYield.Size = new System.Drawing.Size(53, 16);
            this.label_TotalYield.TabIndex = 41;
            this.label_TotalYield.Text = "(Yield)";
            // 
            // label_YieldMultiplier
            // 
            this.label_YieldMultiplier.AutoSize = true;
            this.label_YieldMultiplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_YieldMultiplier.Location = new System.Drawing.Point(12, 349);
            this.label_YieldMultiplier.Name = "label_YieldMultiplier";
            this.label_YieldMultiplier.Size = new System.Drawing.Size(80, 16);
            this.label_YieldMultiplier.TabIndex = 42;
            this.label_YieldMultiplier.Text = "(Multiplier)";
            // 
            // label_PrestigeLvl
            // 
            this.label_PrestigeLvl.AutoSize = true;
            this.label_PrestigeLvl.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_PrestigeLvl.Location = new System.Drawing.Point(12, 297);
            this.label_PrestigeLvl.Name = "label_PrestigeLvl";
            this.label_PrestigeLvl.Size = new System.Drawing.Size(95, 16);
            this.label_PrestigeLvl.TabIndex = 43;
            this.label_PrestigeLvl.Text = "(PrestigeLvl)";
            // 
            // label_YMName
            // 
            this.label_YMName.AutoSize = true;
            this.label_YMName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_YMName.Location = new System.Drawing.Point(13, 332);
            this.label_YMName.Name = "label_YMName";
            this.label_YMName.Size = new System.Drawing.Size(103, 17);
            this.label_YMName.TabIndex = 44;
            this.label_YMName.Text = "Yield Multiplier:";
            // 
            // label_PLName
            // 
            this.label_PLName.AutoSize = true;
            this.label_PLName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label_PLName.Location = new System.Drawing.Point(12, 280);
            this.label_PLName.Name = "label_PLName";
            this.label_PLName.Size = new System.Drawing.Size(93, 17);
            this.label_PLName.TabIndex = 45;
            this.label_PLName.Text = "Prestige LVL:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(554, 491);
            this.Controls.Add(this.label_PLName);
            this.Controls.Add(this.label_YMName);
            this.Controls.Add(this.label_PrestigeLvl);
            this.Controls.Add(this.label_YieldMultiplier);
            this.Controls.Add(this.label_TotalYield);
            this.Controls.Add(this.label_TotalYieldName);
            this.Controls.Add(this.button_Prestige);
            this.Controls.Add(this.progressBar_Earn);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.comboBox_GroupBy);
            this.Controls.Add(this.comboBox_SortBy);
            this.Controls.Add(this.checkBox_SortedInverse);
            this.Controls.Add(this.label_Gold);
            this.Controls.Add(this.button_Sell);
            this.Controls.Add(this.checkBox_Group);
            this.Controls.Add(this.checkBox_Sort);
            this.Controls.Add(this.listView_PlayerUnits);
            this.Controls.Add(this.button_Shop);
            this.MaximumSize = new System.Drawing.Size(570, 530);
            this.MinimumSize = new System.Drawing.Size(570, 530);
            this.Name = "MainForm";
            this.Text = "Menu";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}