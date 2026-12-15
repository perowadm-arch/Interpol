namespace Interpol.Forms.admin.group
{
    partial class infogroup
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
            this.groupNameTb = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.changePer = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.addbutt = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.groupNameTb);
            this.cardPanel.Controls.Add(this.label1);
            this.cardPanel.Controls.Add(this.changePer);
            this.cardPanel.Controls.Add(this.delete);
            this.cardPanel.Controls.Add(this.addbutt);
            this.cardPanel.Controls.Add(this.saveButton);
            this.cardPanel.Controls.Add(this.dataGridView1);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(776, 426);
            this.cardPanel.TabIndex = 6;
            // 
            // groupNameTb
            // 
            this.groupNameTb.Location = new System.Drawing.Point(86, 58);
            this.groupNameTb.MaxLength = 20;
            this.groupNameTb.Name = "groupNameTb";
            this.groupNameTb.Size = new System.Drawing.Size(289, 20);
            this.groupNameTb.TabIndex = 26;
            this.groupNameTb.TextChanged += new System.EventHandler(this.groupNameTb_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 25;
            this.label1.Text = "Name:";
            // 
            // changePer
            // 
            this.changePer.Location = new System.Drawing.Point(3, 381);
            this.changePer.Name = "changePer";
            this.changePer.Size = new System.Drawing.Size(188, 42);
            this.changePer.TabIndex = 24;
            this.changePer.Text = "CHANGE PERIOD";
            this.changePer.UseVisualStyleBackColor = true;
            this.changePer.Visible = false;
            this.changePer.Click += new System.EventHandler(this.changePer_Click);
            // 
            // delete
            // 
            this.delete.Location = new System.Drawing.Point(585, 381);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(188, 42);
            this.delete.TabIndex = 23;
            this.delete.Text = "DELETE";
            this.delete.UseVisualStyleBackColor = true;
            this.delete.Visible = false;
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // addbutt
            // 
            this.addbutt.Location = new System.Drawing.Point(197, 381);
            this.addbutt.Name = "addbutt";
            this.addbutt.Size = new System.Drawing.Size(188, 42);
            this.addbutt.TabIndex = 22;
            this.addbutt.Text = "ADD";
            this.addbutt.UseVisualStyleBackColor = true;
            this.addbutt.Visible = false;
            this.addbutt.Click += new System.EventHandler(this.addbutt_Click);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(391, 381);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(188, 42);
            this.saveButton.TabIndex = 14;
            this.saveButton.Text = "SAVE";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Visible = false;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 104);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(767, 271);
            this.dataGridView1.TabIndex = 5;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(354, 3);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(67, 49);
            this.logoBox.TabIndex = 4;
            this.logoBox.TabStop = false;
            // 
            // infogroup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(800, 448);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "infogroup";
            this.Text = "infogroup";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.Button addbutt;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.Button changePer;
        private System.Windows.Forms.TextBox groupNameTb;
        private System.Windows.Forms.Label label1;
    }
}