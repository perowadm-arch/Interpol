namespace Interpol.Forms
{
    partial class Adminf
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
            this.cardPanel = new System.Windows.Forms.Panel();
            this.button3 = new System.Windows.Forms.Button();
            this.groupsbutt = new System.Windows.Forms.Button();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.Table = new System.Windows.Forms.DataGridView();
            this.addButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.moreButton = new System.Windows.Forms.Button();
            this.delButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.SearchBar = new System.Windows.Forms.TextBox();
            this.Search = new System.Windows.Forms.Label();
            this.clear = new System.Windows.Forms.Button();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.button3);
            this.cardPanel.Controls.Add(this.groupsbutt);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Controls.Add(this.button1);
            this.cardPanel.Controls.Add(this.button2);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(217, 543);
            this.cardPanel.TabIndex = 0;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(22, 243);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(172, 29);
            this.button3.TabIndex = 3;
            this.button3.Text = "CASES";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // groupsbutt
            // 
            this.groupsbutt.Location = new System.Drawing.Point(22, 191);
            this.groupsbutt.Name = "groupsbutt";
            this.groupsbutt.Size = new System.Drawing.Size(172, 29);
            this.groupsbutt.TabIndex = 12;
            this.groupsbutt.Text = "GROUPS";
            this.groupsbutt.UseVisualStyleBackColor = true;
            this.groupsbutt.Click += new System.EventHandler(this.groupsbutt_Click);
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(72, 3);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(67, 49);
            this.logoBox.TabIndex = 5;
            this.logoBox.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(22, 95);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(172, 29);
            this.button1.TabIndex = 1;
            this.button1.Text = "USERS";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(22, 142);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(172, 29);
            this.button2.TabIndex = 2;
            this.button2.Text = "CRIMINALS";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Table
            // 
            this.Table.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Table.Location = new System.Drawing.Point(235, 107);
            this.Table.Name = "Table";
            this.Table.Size = new System.Drawing.Size(674, 379);
            this.Table.TabIndex = 6;
            this.Table.Visible = false;
            this.Table.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Table_CellContentClick);
            this.Table.SelectionChanged += new System.EventHandler(this.Table_SelectionChanged);
            // 
            // addButton
            // 
            this.addButton.Location = new System.Drawing.Point(235, 492);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(164, 50);
            this.addButton.TabIndex = 7;
            this.addButton.Text = "ADD";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Visible = false;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // editButton
            // 
            this.editButton.Location = new System.Drawing.Point(405, 492);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(164, 50);
            this.editButton.TabIndex = 8;
            this.editButton.Text = "EDIT";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Visible = false;
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            // 
            // moreButton
            // 
            this.moreButton.Location = new System.Drawing.Point(575, 492);
            this.moreButton.Name = "moreButton";
            this.moreButton.Size = new System.Drawing.Size(164, 50);
            this.moreButton.TabIndex = 9;
            this.moreButton.Text = "MORE";
            this.moreButton.UseVisualStyleBackColor = true;
            this.moreButton.Visible = false;
            this.moreButton.Click += new System.EventHandler(this.moreButton_Click);
            // 
            // delButton
            // 
            this.delButton.Location = new System.Drawing.Point(745, 492);
            this.delButton.Name = "delButton";
            this.delButton.Size = new System.Drawing.Size(164, 50);
            this.delButton.TabIndex = 10;
            this.delButton.Text = "DELETE";
            this.delButton.UseVisualStyleBackColor = true;
            this.delButton.Visible = false;
            this.delButton.Click += new System.EventHandler(this.delButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(543, 545);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "admin page";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(923, 107);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(138, 168);
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // SearchBar
            // 
            this.SearchBar.Location = new System.Drawing.Point(307, 48);
            this.SearchBar.Name = "SearchBar";
            this.SearchBar.Size = new System.Drawing.Size(492, 20);
            this.SearchBar.TabIndex = 13;
            this.SearchBar.TextChanged += new System.EventHandler(this.SearchBar_TextChanged);
            // 
            // Search
            // 
            this.Search.AutoSize = true;
            this.Search.Location = new System.Drawing.Point(235, 51);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(54, 13);
            this.Search.TabIndex = 14;
            this.Search.Text = "SEARCH:";
            // 
            // clear
            // 
            this.clear.Location = new System.Drawing.Point(805, 46);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(104, 30);
            this.clear.TabIndex = 15;
            this.clear.Text = "CLEAR";
            this.clear.UseVisualStyleBackColor = true;
            this.clear.Click += new System.EventHandler(this.clear_Click);
            // 
            // Adminf
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1073, 567);
            this.Controls.Add(this.clear);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.SearchBar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.delButton);
            this.Controls.Add(this.moreButton);
            this.Controls.Add(this.editButton);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.Table);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Adminf";
            this.Text = "Adminf";
            this.cardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.DataGridView Table;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button moreButton;
        private System.Windows.Forms.Button delButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button groupsbutt;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox SearchBar;
        private System.Windows.Forms.Label Search;
        private System.Windows.Forms.Button clear;
    }
}