namespace Interpol.Forms.admin.cases
{
    partial class caseform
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
            this.criminStChange = new System.Windows.Forms.Button();
            this.caseClosing = new System.Windows.Forms.DateTimePicker();
            this.crimecity = new System.Windows.Forms.CheckedListBox();
            this.changeSt = new System.Windows.Forms.Button();
            this.casestatus = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.caseOpen = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.delArt = new System.Windows.Forms.Button();
            this.artsCb = new System.Windows.Forms.ComboBox();
            this.addArt = new System.Windows.Forms.Button();
            this.articles = new System.Windows.Forms.DataGridView();
            this.addcriminal = new System.Windows.Forms.Button();
            this.delcriminal = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.criminalsincase = new System.Windows.Forms.DataGridView();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.nameCase = new System.Windows.Forms.TextBox();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.articles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.criminalsincase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.nameCase);
            this.cardPanel.Controls.Add(this.label5);
            this.cardPanel.Controls.Add(this.criminStChange);
            this.cardPanel.Controls.Add(this.caseClosing);
            this.cardPanel.Controls.Add(this.crimecity);
            this.cardPanel.Controls.Add(this.changeSt);
            this.cardPanel.Controls.Add(this.casestatus);
            this.cardPanel.Controls.Add(this.label4);
            this.cardPanel.Controls.Add(this.label3);
            this.cardPanel.Controls.Add(this.caseOpen);
            this.cardPanel.Controls.Add(this.label2);
            this.cardPanel.Controls.Add(this.label1);
            this.cardPanel.Controls.Add(this.delArt);
            this.cardPanel.Controls.Add(this.artsCb);
            this.cardPanel.Controls.Add(this.addArt);
            this.cardPanel.Controls.Add(this.articles);
            this.cardPanel.Controls.Add(this.addcriminal);
            this.cardPanel.Controls.Add(this.delcriminal);
            this.cardPanel.Controls.Add(this.saveButton);
            this.cardPanel.Controls.Add(this.criminalsincase);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(941, 645);
            this.cardPanel.TabIndex = 1;
            // 
            // criminStChange
            // 
            this.criminStChange.Location = new System.Drawing.Point(774, 334);
            this.criminStChange.Name = "criminStChange";
            this.criminStChange.Size = new System.Drawing.Size(164, 50);
            this.criminStChange.TabIndex = 28;
            this.criminStChange.Text = "CHANGE";
            this.criminStChange.UseVisualStyleBackColor = true;
            this.criminStChange.Visible = false;
            this.criminStChange.Click += new System.EventHandler(this.criminStChange_Click);
            // 
            // caseClosing
            // 
            this.caseClosing.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.caseClosing.Location = new System.Drawing.Point(562, 107);
            this.caseClosing.Name = "caseClosing";
            this.caseClosing.ShowCheckBox = true;
            this.caseClosing.Size = new System.Drawing.Size(185, 20);
            this.caseClosing.TabIndex = 27;
            this.caseClosing.ValueChanged += new System.EventHandler(this.caseClosing_ValueChanged);
            // 
            // crimecity
            // 
            this.crimecity.FormattingEnabled = true;
            this.crimecity.Location = new System.Drawing.Point(180, 107);
            this.crimecity.Name = "crimecity";
            this.crimecity.Size = new System.Drawing.Size(185, 109);
            this.crimecity.TabIndex = 26;
            this.crimecity.SelectedIndexChanged += new System.EventHandler(this.crimecity_SelectedIndexChanged_1);
            // 
            // changeSt
            // 
            this.changeSt.Location = new System.Drawing.Point(774, 155);
            this.changeSt.Name = "changeSt";
            this.changeSt.Size = new System.Drawing.Size(164, 50);
            this.changeSt.TabIndex = 25;
            this.changeSt.Text = "CHANGE STATUS";
            this.changeSt.UseVisualStyleBackColor = true;
            this.changeSt.Visible = false;
            this.changeSt.Click += new System.EventHandler(this.changeSt_Click);
            // 
            // casestatus
            // 
            this.casestatus.FormattingEnabled = true;
            this.casestatus.Location = new System.Drawing.Point(753, 106);
            this.casestatus.Name = "casestatus";
            this.casestatus.Size = new System.Drawing.Size(185, 21);
            this.casestatus.TabIndex = 24;
            this.casestatus.SelectedIndexChanged += new System.EventHandler(this.casestatus_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(750, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 23;
            this.label4.Text = "Current status:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(559, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 21;
            this.label3.Text = "Closing:";
            // 
            // caseOpen
            // 
            this.caseOpen.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.caseOpen.Location = new System.Drawing.Point(371, 107);
            this.caseOpen.Name = "caseOpen";
            this.caseOpen.Size = new System.Drawing.Size(185, 20);
            this.caseOpen.TabIndex = 20;
            this.caseOpen.ValueChanged += new System.EventHandler(this.caseOpen_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(368, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "Opening:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(177, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Crime city:";
            // 
            // delArt
            // 
            this.delArt.Location = new System.Drawing.Point(774, 528);
            this.delArt.Name = "delArt";
            this.delArt.Size = new System.Drawing.Size(164, 50);
            this.delArt.TabIndex = 16;
            this.delArt.Text = "DELETE ARTICLE";
            this.delArt.UseVisualStyleBackColor = true;
            this.delArt.Visible = false;
            this.delArt.Click += new System.EventHandler(this.delArt_Click);
            // 
            // artsCb
            // 
            this.artsCb.FormattingEnabled = true;
            this.artsCb.Location = new System.Drawing.Point(774, 483);
            this.artsCb.Name = "artsCb";
            this.artsCb.Size = new System.Drawing.Size(164, 21);
            this.artsCb.TabIndex = 15;
            this.artsCb.Visible = false;
            this.artsCb.SelectedIndexChanged += new System.EventHandler(this.artsCb_SelectedIndexChanged);
            // 
            // addArt
            // 
            this.addArt.Location = new System.Drawing.Point(774, 416);
            this.addArt.Name = "addArt";
            this.addArt.Size = new System.Drawing.Size(164, 50);
            this.addArt.TabIndex = 14;
            this.addArt.Text = "ADD ARTICLE";
            this.addArt.UseVisualStyleBackColor = true;
            this.addArt.Visible = false;
            this.addArt.Click += new System.EventHandler(this.addArt_Click);
            // 
            // articles
            // 
            this.articles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.articles.Location = new System.Drawing.Point(3, 416);
            this.articles.Name = "articles";
            this.articles.Size = new System.Drawing.Size(765, 162);
            this.articles.TabIndex = 13;
            this.articles.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.articles_CellContentClick);
            // 
            // addcriminal
            // 
            this.addcriminal.Location = new System.Drawing.Point(774, 222);
            this.addcriminal.Name = "addcriminal";
            this.addcriminal.Size = new System.Drawing.Size(164, 50);
            this.addcriminal.TabIndex = 12;
            this.addcriminal.Text = "ADD CRIMINAL";
            this.addcriminal.UseVisualStyleBackColor = true;
            this.addcriminal.Visible = false;
            this.addcriminal.Click += new System.EventHandler(this.addcriminal_Click);
            // 
            // delcriminal
            // 
            this.delcriminal.Location = new System.Drawing.Point(774, 278);
            this.delcriminal.Name = "delcriminal";
            this.delcriminal.Size = new System.Drawing.Size(164, 50);
            this.delcriminal.TabIndex = 11;
            this.delcriminal.Text = "DELETE CRIMINAL";
            this.delcriminal.UseVisualStyleBackColor = true;
            this.delcriminal.Visible = false;
            this.delcriminal.Click += new System.EventHandler(this.delcriminal_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(774, 592);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(164, 50);
            this.saveButton.TabIndex = 10;
            this.saveButton.Text = "SAVE";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // criminalsincase
            // 
            this.criminalsincase.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.criminalsincase.Location = new System.Drawing.Point(3, 222);
            this.criminalsincase.Name = "criminalsincase";
            this.criminalsincase.Size = new System.Drawing.Size(765, 162);
            this.criminalsincase.TabIndex = 7;
            this.criminalsincase.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.criminalsincase_CellContentClick);
            this.criminalsincase.SelectionChanged += new System.EventHandler(this.criminalsincase_SelectionChanged);
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(437, 3);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(67, 49);
            this.logoBox.TabIndex = 6;
            this.logoBox.TabStop = false;
            this.logoBox.Click += new System.EventHandler(this.logoBox_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 13);
            this.label5.TabIndex = 29;
            this.label5.Text = "Case name:";
            // 
            // nameCase
            // 
            this.nameCase.Location = new System.Drawing.Point(3, 106);
            this.nameCase.Name = "nameCase";
            this.nameCase.Size = new System.Drawing.Size(171, 20);
            this.nameCase.TabIndex = 30;
            this.nameCase.TextChanged += new System.EventHandler(this.nameCase_TextChanged);
            // 
            // caseform
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(965, 669);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "caseform";
            this.Text = "caseform";
            this.Load += new System.EventHandler(this.caseform_Load);
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.articles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.criminalsincase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.DataGridView criminalsincase;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button delcriminal;
        private System.Windows.Forms.Button addcriminal;
        private System.Windows.Forms.DataGridView articles;
        private System.Windows.Forms.ComboBox artsCb;
        private System.Windows.Forms.Button addArt;
        private System.Windows.Forms.Button delArt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker caseOpen;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox casestatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button changeSt;
        private System.Windows.Forms.CheckedListBox crimecity;
        private System.Windows.Forms.DateTimePicker caseClosing;
        private System.Windows.Forms.Button criminStChange;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox nameCase;
    }
}