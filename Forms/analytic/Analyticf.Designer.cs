namespace Interpol.Forms
{
    partial class Analyticf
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.cardPanel = new System.Windows.Forms.Panel();
            this.statisticsButt = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.groupsbutt = new System.Windows.Forms.Button();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.Table = new System.Windows.Forms.DataGridView();
            this.moreButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.SearchBar = new System.Windows.Forms.TextBox();
            this.Search = new System.Windows.Forms.Label();
            this.clear = new System.Windows.Forms.Button();
            this.diagPanel = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.to = new System.Windows.Forms.DateTimePicker();
            this.from = new System.Windows.Forms.DateTimePicker();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.noData = new System.Windows.Forms.Label();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.diagPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.statisticsButt);
            this.cardPanel.Controls.Add(this.button3);
            this.cardPanel.Controls.Add(this.groupsbutt);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Controls.Add(this.button2);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(217, 543);
            this.cardPanel.TabIndex = 0;
            // 
            // statisticsButt
            // 
            this.statisticsButt.Location = new System.Drawing.Point(22, 243);
            this.statisticsButt.Name = "statisticsButt";
            this.statisticsButt.Size = new System.Drawing.Size(172, 29);
            this.statisticsButt.TabIndex = 13;
            this.statisticsButt.Text = "STATISTICS";
            this.statisticsButt.UseVisualStyleBackColor = true;
            this.statisticsButt.Click += new System.EventHandler(this.statisticsButt_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(22, 192);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(172, 29);
            this.button3.TabIndex = 3;
            this.button3.Text = "CASES";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // groupsbutt
            // 
            this.groupsbutt.Location = new System.Drawing.Point(22, 144);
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
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(22, 95);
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
            // moreButton
            // 
            this.moreButton.Location = new System.Drawing.Point(745, 492);
            this.moreButton.Name = "moreButton";
            this.moreButton.Size = new System.Drawing.Size(164, 50);
            this.moreButton.TabIndex = 9;
            this.moreButton.Text = "MORE";
            this.moreButton.UseVisualStyleBackColor = true;
            this.moreButton.Visible = false;
            this.moreButton.Click += new System.EventHandler(this.moreButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(543, 545);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "analytic page";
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
            // diagPanel
            // 
            this.diagPanel.Controls.Add(this.noData);
            this.diagPanel.Controls.Add(this.button1);
            this.diagPanel.Controls.Add(this.to);
            this.diagPanel.Controls.Add(this.from);
            this.diagPanel.Controls.Add(this.chart1);
            this.diagPanel.Location = new System.Drawing.Point(238, 12);
            this.diagPanel.Name = "diagPanel";
            this.diagPanel.Size = new System.Drawing.Size(679, 530);
            this.diagPanel.TabIndex = 16;
            this.diagPanel.Visible = false;
            this.diagPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.diagPanel_Paint);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(499, 478);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(172, 29);
            this.button1.TabIndex = 20;
            this.button1.Text = "TO ARTICLES STATISTICS >";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // to
            // 
            this.to.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.to.Location = new System.Drawing.Point(204, 480);
            this.to.Name = "to";
            this.to.Size = new System.Drawing.Size(171, 20);
            this.to.TabIndex = 19;
            this.to.ValueChanged += new System.EventHandler(this.to_ValueChanged);
            // 
            // from
            // 
            this.from.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.from.Location = new System.Drawing.Point(3, 480);
            this.from.Name = "from";
            this.from.Size = new System.Drawing.Size(171, 20);
            this.from.TabIndex = 18;
            this.from.ValueChanged += new System.EventHandler(this.from_ValueChanged);
            // 
            // chart1
            // 
            chartArea3.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea3);
            this.chart1.Location = new System.Drawing.Point(3, 3);
            this.chart1.Name = "chart1";
            series3.ChartArea = "ChartArea1";
            series3.Name = "Series1";
            this.chart1.Series.Add(series3);
            this.chart1.Size = new System.Drawing.Size(673, 458);
            this.chart1.TabIndex = 17;
            this.chart1.Text = "chart1";
            this.chart1.Click += new System.EventHandler(this.chart1_Click);
            // 
            // noData
            // 
            this.noData.AutoSize = true;
            this.noData.Location = new System.Drawing.Point(230, 192);
            this.noData.Name = "noData";
            this.noData.Size = new System.Drawing.Size(156, 13);
            this.noData.TabIndex = 21;
            this.noData.Text = "NO DATA FOR THAT PERIOD";
            this.noData.Visible = false;
            // 
            // Analyticf
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1073, 567);
            this.Controls.Add(this.diagPanel);
            this.Controls.Add(this.clear);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.SearchBar);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.moreButton);
            this.Controls.Add(this.Table);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Analyticf";
            this.Text = "Adminf";
            this.cardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Table)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.diagPanel.ResumeLayout(false);
            this.diagPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.DataGridView Table;
        private System.Windows.Forms.Button moreButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button groupsbutt;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox SearchBar;
        private System.Windows.Forms.Label Search;
        private System.Windows.Forms.Button clear;
        private System.Windows.Forms.Button statisticsButt;
        private System.Windows.Forms.Panel diagPanel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.DateTimePicker from;
        private System.Windows.Forms.DateTimePicker to;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label noData;
    }
}