namespace Interpol.Forms.admin
{
    partial class infoform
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
            this.replaceButton = new System.Windows.Forms.Button();
            this.addnewButton = new System.Windows.Forms.Button();
            this.chooseCase = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.saveButton = new System.Windows.Forms.Button();
            this.Cases = new System.Windows.Forms.DataGridView();
            this.labelCases = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.deletecase = new System.Windows.Forms.Button();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Cases)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.deletecase);
            this.cardPanel.Controls.Add(this.replaceButton);
            this.cardPanel.Controls.Add(this.addnewButton);
            this.cardPanel.Controls.Add(this.chooseCase);
            this.cardPanel.Controls.Add(this.label3);
            this.cardPanel.Controls.Add(this.saveButton);
            this.cardPanel.Controls.Add(this.Cases);
            this.cardPanel.Controls.Add(this.labelCases);
            this.cardPanel.Controls.Add(this.textBox1);
            this.cardPanel.Controls.Add(this.label2);
            this.cardPanel.Controls.Add(this.comboBox1);
            this.cardPanel.Controls.Add(this.label1);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(690, 421);
            this.cardPanel.TabIndex = 0;
            // 
            // replaceButton
            // 
            this.replaceButton.Location = new System.Drawing.Point(451, 126);
            this.replaceButton.Name = "replaceButton";
            this.replaceButton.Size = new System.Drawing.Size(100, 33);
            this.replaceButton.TabIndex = 17;
            this.replaceButton.Text = "REPLACE";
            this.replaceButton.UseVisualStyleBackColor = true;
            this.replaceButton.Visible = false;
            this.replaceButton.Click += new System.EventHandler(this.replaceButton_Click);
            // 
            // addnewButton
            // 
            this.addnewButton.Location = new System.Drawing.Point(585, 126);
            this.addnewButton.Name = "addnewButton";
            this.addnewButton.Size = new System.Drawing.Size(102, 33);
            this.addnewButton.TabIndex = 16;
            this.addnewButton.Text = "ADD NEW";
            this.addnewButton.UseVisualStyleBackColor = true;
            this.addnewButton.Visible = false;
            this.addnewButton.Click += new System.EventHandler(this.addnewButton_Click);
            // 
            // chooseCase
            // 
            this.chooseCase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.chooseCase.FormattingEnabled = true;
            this.chooseCase.Location = new System.Drawing.Point(451, 99);
            this.chooseCase.Name = "chooseCase";
            this.chooseCase.Size = new System.Drawing.Size(236, 21);
            this.chooseCase.TabIndex = 15;
            this.chooseCase.Visible = false;
            this.chooseCase.SelectedIndexChanged += new System.EventHandler(this.chooseCase_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(463, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Case:";
            this.label3.Visible = false;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(572, 226);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(115, 42);
            this.saveButton.TabIndex = 13;
            this.saveButton.Text = "SAVE";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // Cases
            // 
            this.Cases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Cases.Location = new System.Drawing.Point(6, 291);
            this.Cases.Name = "Cases";
            this.Cases.Size = new System.Drawing.Size(681, 116);
            this.Cases.TabIndex = 12;
            this.Cases.Visible = false;
            this.Cases.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Cases_CellContentClick);
            // 
            // labelCases
            // 
            this.labelCases.AutoSize = true;
            this.labelCases.Location = new System.Drawing.Point(3, 241);
            this.labelCases.Name = "labelCases";
            this.labelCases.Size = new System.Drawing.Size(76, 13);
            this.labelCases.TabIndex = 11;
            this.labelCases.Text = "Current Cases:";
            this.labelCases.Visible = false;
            this.labelCases.Click += new System.EventHandler(this.labelCases_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(6, 194);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(241, 20);
            this.textBox1.TabIndex = 10;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "User Login Password:";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(6, 99);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(241, 21);
            this.comboBox1.TabIndex = 8;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "User Role:";
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(300, 3);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(67, 49);
            this.logoBox.TabIndex = 6;
            this.logoBox.TabStop = false;
            // 
            // deletecase
            // 
            this.deletecase.Location = new System.Drawing.Point(451, 226);
            this.deletecase.Name = "deletecase";
            this.deletecase.Size = new System.Drawing.Size(115, 42);
            this.deletecase.TabIndex = 18;
            this.deletecase.Text = "DELETE";
            this.deletecase.UseVisualStyleBackColor = true;
            this.deletecase.Click += new System.EventHandler(this.deletecase_Click);
            // 
            // infoform
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(714, 445);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "infoform";
            this.Text = "infoform";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Cases)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelCases;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.DataGridView Cases;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox chooseCase;
        private System.Windows.Forms.Button replaceButton;
        private System.Windows.Forms.Button addnewButton;
        private System.Windows.Forms.Button deletecase;
    }
}