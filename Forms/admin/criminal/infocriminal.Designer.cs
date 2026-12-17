namespace Interpol.Forms.admin
{
    partial class infocriminal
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
            this.changePhoto = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.fname = new System.Windows.Forms.Label();
            this.firstName = new System.Windows.Forms.TextBox();
            this.mname = new System.Windows.Forms.Label();
            this.middleName = new System.Windows.Forms.TextBox();
            this.lname = new System.Windows.Forms.Label();
            this.lastName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label = new System.Windows.Forms.Label();
            this.Features = new System.Windows.Forms.TextBox();
            this.eyeCol = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.hairCol = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.height = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.birthdate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.deathdate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.birthCity = new System.Windows.Forms.ComboBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.changegroups = new System.Windows.Forms.Button();
            this.groupsHistory = new System.Windows.Forms.Button();
            this.groupList = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.ArchiveReas = new System.Windows.Forms.ComboBox();
            this.professionList = new System.Windows.Forms.CheckedListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.NationalityList = new System.Windows.Forms.CheckedListBox();
            this.label11 = new System.Windows.Forms.Label();
            this.LanguageList = new System.Windows.Forms.CheckedListBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lastRes = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.changePhoto);
            this.cardPanel.Controls.Add(this.saveButton);
            this.cardPanel.Controls.Add(this.dataGridView1);
            this.cardPanel.Controls.Add(this.tabControl1);
            this.cardPanel.Controls.Add(this.pictureBox1);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(928, 611);
            this.cardPanel.TabIndex = 1;
            // 
            // changePhoto
            // 
            this.changePhoto.Location = new System.Drawing.Point(3, 350);
            this.changePhoto.Name = "changePhoto";
            this.changePhoto.Size = new System.Drawing.Size(175, 42);
            this.changePhoto.TabIndex = 2;
            this.changePhoto.Text = "CHANGE PHOTO";
            this.changePhoto.UseVisualStyleBackColor = true;
            this.changePhoto.Visible = false;
            this.changePhoto.Click += new System.EventHandler(this.changePhoto_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(3, 398);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(175, 42);
            this.saveButton.TabIndex = 44;
            this.saveButton.Text = "SAVE";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Visible = false;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(3, 446);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1068, 162);
            this.dataGridView1.TabIndex = 43;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(180, 58);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(745, 386);
            this.tabControl1.TabIndex = 42;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.fname);
            this.tabPage1.Controls.Add(this.firstName);
            this.tabPage1.Controls.Add(this.mname);
            this.tabPage1.Controls.Add(this.middleName);
            this.tabPage1.Controls.Add(this.lname);
            this.tabPage1.Controls.Add(this.lastName);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.textBox1);
            this.tabPage1.Controls.Add(this.label);
            this.tabPage1.Controls.Add(this.Features);
            this.tabPage1.Controls.Add(this.eyeCol);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.hairCol);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.height);
            this.tabPage1.Controls.Add(this.label8);
            this.tabPage1.Controls.Add(this.birthdate);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.deathdate);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.birthCity);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(737, 360);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Description";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // fname
            // 
            this.fname.AutoSize = true;
            this.fname.Location = new System.Drawing.Point(17, 14);
            this.fname.Name = "fname";
            this.fname.Size = new System.Drawing.Size(58, 13);
            this.fname.TabIndex = 8;
            this.fname.Text = "First name:";
            // 
            // firstName
            // 
            this.firstName.Location = new System.Drawing.Point(20, 58);
            this.firstName.Name = "firstName";
            this.firstName.Size = new System.Drawing.Size(153, 20);
            this.firstName.TabIndex = 10;
            this.firstName.TextChanged += new System.EventHandler(this.firstName_TextChanged);
            // 
            // mname
            // 
            this.mname.AutoSize = true;
            this.mname.Location = new System.Drawing.Point(17, 100);
            this.mname.Name = "mname";
            this.mname.Size = new System.Drawing.Size(70, 13);
            this.mname.TabIndex = 9;
            this.mname.Text = "Middle name:";
            // 
            // middleName
            // 
            this.middleName.Location = new System.Drawing.Point(20, 147);
            this.middleName.Name = "middleName";
            this.middleName.Size = new System.Drawing.Size(153, 20);
            this.middleName.TabIndex = 11;
            this.middleName.TextChanged += new System.EventHandler(this.middleName_TextChanged);
            // 
            // lname
            // 
            this.lname.AutoSize = true;
            this.lname.Location = new System.Drawing.Point(17, 193);
            this.lname.Name = "lname";
            this.lname.Size = new System.Drawing.Size(59, 13);
            this.lname.TabIndex = 12;
            this.lname.Text = "Last name:";
            // 
            // lastName
            // 
            this.lastName.Location = new System.Drawing.Point(20, 237);
            this.lastName.Name = "lastName";
            this.lastName.Size = new System.Drawing.Size(153, 20);
            this.lastName.TabIndex = 13;
            this.lastName.TextChanged += new System.EventHandler(this.lastName_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 277);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 13);
            this.label4.TabIndex = 21;
            this.label4.Text = "Nickname:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 312);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(153, 20);
            this.textBox1.TabIndex = 22;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(190, 14);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(52, 13);
            this.label.TabIndex = 14;
            this.label.Text = "Birthdate:";
            // 
            // Features
            // 
            this.Features.Location = new System.Drawing.Point(543, 57);
            this.Features.Multiline = true;
            this.Features.Name = "Features";
            this.Features.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.Features.Size = new System.Drawing.Size(153, 110);
            this.Features.TabIndex = 26;
            this.Features.TextChanged += new System.EventHandler(this.Features_TextChanged);
            // 
            // eyeCol
            // 
            this.eyeCol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.eyeCol.FormattingEnabled = true;
            this.eyeCol.Location = new System.Drawing.Point(371, 236);
            this.eyeCol.Name = "eyeCol";
            this.eyeCol.Size = new System.Drawing.Size(153, 21);
            this.eyeCol.TabIndex = 28;
            this.eyeCol.SelectedIndexChanged += new System.EventHandler(this.eyeCol_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(540, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 13);
            this.label6.TabIndex = 25;
            this.label6.Text = "Special features:";
            // 
            // hairCol
            // 
            this.hairCol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hairCol.FormattingEnabled = true;
            this.hairCol.Location = new System.Drawing.Point(371, 147);
            this.hairCol.Name = "hairCol";
            this.hairCol.Size = new System.Drawing.Size(153, 21);
            this.hairCol.TabIndex = 30;
            this.hairCol.SelectedIndexChanged += new System.EventHandler(this.hairCol_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(368, 193);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 13);
            this.label7.TabIndex = 27;
            this.label7.Text = "Eye color:";
            // 
            // height
            // 
            this.height.Location = new System.Drawing.Point(371, 57);
            this.height.Name = "height";
            this.height.Size = new System.Drawing.Size(153, 20);
            this.height.TabIndex = 32;
            this.height.TextChanged += new System.EventHandler(this.height_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(368, 100);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 13);
            this.label8.TabIndex = 29;
            this.label8.Text = "Hair color:";
            // 
            // birthdate
            // 
            this.birthdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.birthdate.Location = new System.Drawing.Point(193, 58);
            this.birthdate.Name = "birthdate";
            this.birthdate.Size = new System.Drawing.Size(153, 20);
            this.birthdate.TabIndex = 2;
            this.birthdate.ValueChanged += new System.EventHandler(this.birthdate_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(368, 14);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(41, 13);
            this.label9.TabIndex = 31;
            this.label9.Text = "Height:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(190, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "Death date:";
            // 
            // deathdate
            // 
            this.deathdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.deathdate.Location = new System.Drawing.Point(193, 147);
            this.deathdate.Name = "deathdate";
            this.deathdate.ShowCheckBox = true;
            this.deathdate.Size = new System.Drawing.Size(153, 20);
            this.deathdate.TabIndex = 16;
            this.deathdate.ValueChanged += new System.EventHandler(this.deathdate_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(190, 193);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 18;
            this.label2.Text = "Birth city:";
            // 
            // birthCity
            // 
            this.birthCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.birthCity.FormattingEnabled = true;
            this.birthCity.Location = new System.Drawing.Point(193, 237);
            this.birthCity.Name = "birthCity";
            this.birthCity.Size = new System.Drawing.Size(153, 21);
            this.birthCity.TabIndex = 17;
            this.birthCity.SelectedIndexChanged += new System.EventHandler(this.birthCity_SelectedIndexChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.changegroups);
            this.tabPage2.Controls.Add(this.groupsHistory);
            this.tabPage2.Controls.Add(this.groupList);
            this.tabPage2.Controls.Add(this.label10);
            this.tabPage2.Controls.Add(this.ArchiveReas);
            this.tabPage2.Controls.Add(this.professionList);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Controls.Add(this.NationalityList);
            this.tabPage2.Controls.Add(this.label11);
            this.tabPage2.Controls.Add(this.LanguageList);
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.lastRes);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(737, 360);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Crime information";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // changegroups
            // 
            this.changegroups.Location = new System.Drawing.Point(556, 88);
            this.changegroups.Name = "changegroups";
            this.changegroups.Size = new System.Drawing.Size(175, 36);
            this.changegroups.TabIndex = 44;
            this.changegroups.Text = "CHANGE";
            this.changegroups.UseVisualStyleBackColor = true;
            this.changegroups.Visible = false;
            this.changegroups.Click += new System.EventHandler(this.changegroups_Click);
            // 
            // groupsHistory
            // 
            this.groupsHistory.Location = new System.Drawing.Point(556, 41);
            this.groupsHistory.Name = "groupsHistory";
            this.groupsHistory.Size = new System.Drawing.Size(175, 36);
            this.groupsHistory.TabIndex = 43;
            this.groupsHistory.Text = "MORE";
            this.groupsHistory.UseVisualStyleBackColor = true;
            this.groupsHistory.Click += new System.EventHandler(this.groupsHistory_Click);
            // 
            // groupList
            // 
            this.groupList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.groupList.Location = new System.Drawing.Point(359, 45);
            this.groupList.Name = "groupList";
            this.groupList.Size = new System.Drawing.Size(191, 124);
            this.groupList.TabIndex = 42;
            this.groupList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.groupList_CellContentClick);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(16, 14);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 13);
            this.label10.TabIndex = 33;
            this.label10.Text = "Nationality:";
            // 
            // ArchiveReas
            // 
            this.ArchiveReas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ArchiveReas.FormattingEnabled = true;
            this.ArchiveReas.Location = new System.Drawing.Point(556, 219);
            this.ArchiveReas.Name = "ArchiveReas";
            this.ArchiveReas.Size = new System.Drawing.Size(150, 21);
            this.ArchiveReas.TabIndex = 24;
            this.ArchiveReas.SelectedIndexChanged += new System.EventHandler(this.ArchiveReas_SelectedIndexChanged);
            // 
            // professionList
            // 
            this.professionList.FormattingEnabled = true;
            this.professionList.Location = new System.Drawing.Point(190, 45);
            this.professionList.Name = "professionList";
            this.professionList.ScrollAlwaysVisible = true;
            this.professionList.Size = new System.Drawing.Size(150, 124);
            this.professionList.TabIndex = 40;
            this.professionList.SelectedIndexChanged += new System.EventHandler(this.professionList_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(553, 177);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 13);
            this.label5.TabIndex = 23;
            this.label5.Text = "Archive reason:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(187, 14);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(97, 13);
            this.label13.TabIndex = 41;
            this.label13.Text = "Criminal profession:";
            // 
            // NationalityList
            // 
            this.NationalityList.FormattingEnabled = true;
            this.NationalityList.Location = new System.Drawing.Point(19, 45);
            this.NationalityList.Name = "NationalityList";
            this.NationalityList.ScrollAlwaysVisible = true;
            this.NationalityList.Size = new System.Drawing.Size(150, 124);
            this.NationalityList.TabIndex = 36;
            this.NationalityList.SelectedIndexChanged += new System.EventHandler(this.NationalityList_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(16, 177);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(58, 13);
            this.label11.TabIndex = 35;
            this.label11.Text = "Language:";
            // 
            // LanguageList
            // 
            this.LanguageList.FormattingEnabled = true;
            this.LanguageList.Location = new System.Drawing.Point(19, 219);
            this.LanguageList.Name = "LanguageList";
            this.LanguageList.ScrollAlwaysVisible = true;
            this.LanguageList.Size = new System.Drawing.Size(150, 124);
            this.LanguageList.TabIndex = 37;
            this.LanguageList.SelectedIndexChanged += new System.EventHandler(this.LanguageList_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(356, 14);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(76, 13);
            this.label12.TabIndex = 38;
            this.label12.Text = "Criminal group:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(356, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 13);
            this.label3.TabIndex = 20;
            this.label3.Text = "Last residence city:";
            // 
            // lastRes
            // 
            this.lastRes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lastRes.FormattingEnabled = true;
            this.lastRes.Location = new System.Drawing.Point(359, 219);
            this.lastRes.Name = "lastRes";
            this.lastRes.Size = new System.Drawing.Size(150, 21);
            this.lastRes.TabIndex = 19;
            this.lastRes.SelectedIndexChanged += new System.EventHandler(this.lastRes_SelectedIndexChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(23, 80);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(138, 168);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(431, 3);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(67, 49);
            this.logoBox.TabIndex = 6;
            this.logoBox.TabStop = false;
            this.logoBox.Click += new System.EventHandler(this.logoBox_Click);
            // 
            // infocriminal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(952, 635);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "infocriminal";
            this.Text = "infocriminal";
            this.cardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.TextBox lastName;
        private System.Windows.Forms.Label lname;
        private System.Windows.Forms.TextBox middleName;
        private System.Windows.Forms.TextBox firstName;
        private System.Windows.Forms.Label mname;
        private System.Windows.Forms.Label fname;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.DateTimePicker birthdate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox lastRes;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox birthCity;
        private System.Windows.Forms.DateTimePicker deathdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox ArchiveReas;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Features;
        private System.Windows.Forms.TextBox height;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox hairCol;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox eyeCol;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckedListBox LanguageList;
        private System.Windows.Forms.CheckedListBox NationalityList;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.CheckedListBox professionList;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.DataGridView groupList;
        private System.Windows.Forms.Button groupsHistory;
        private System.Windows.Forms.Button changegroups;
        private System.Windows.Forms.Button changePhoto;
    }
}