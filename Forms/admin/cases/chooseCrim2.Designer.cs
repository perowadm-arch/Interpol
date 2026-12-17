namespace Interpol.Forms.admin.group
{
    partial class chooseCrim2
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
            this.choose = new System.Windows.Forms.Button();
            this.chcrimdb = new System.Windows.Forms.DataGridView();
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.criminalsRole = new System.Windows.Forms.ComboBox();
            this.ctatusresCase = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chcrimdb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.label2);
            this.cardPanel.Controls.Add(this.ctatusresCase);
            this.cardPanel.Controls.Add(this.criminalsRole);
            this.cardPanel.Controls.Add(this.label1);
            this.cardPanel.Controls.Add(this.choose);
            this.cardPanel.Controls.Add(this.chcrimdb);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(422, 439);
            this.cardPanel.TabIndex = 5;
            // 
            // choose
            // 
            this.choose.Location = new System.Drawing.Point(295, 396);
            this.choose.Name = "choose";
            this.choose.Size = new System.Drawing.Size(124, 40);
            this.choose.TabIndex = 6;
            this.choose.Text = "CHOOSE";
            this.choose.UseVisualStyleBackColor = true;
            this.choose.Click += new System.EventHandler(this.choose_Click);
            // 
            // chcrimdb
            // 
            this.chcrimdb.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.chcrimdb.Location = new System.Drawing.Point(3, 58);
            this.chcrimdb.Name = "chcrimdb";
            this.chcrimdb.Size = new System.Drawing.Size(416, 256);
            this.chcrimdb.TabIndex = 5;
            this.chcrimdb.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.chcrimdb_CellContentClick);
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(176, 3);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(67, 49);
            this.logoBox.TabIndex = 4;
            this.logoBox.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 317);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Criminal\'s role:";
            // 
            // criminalsRole
            // 
            this.criminalsRole.FormattingEnabled = true;
            this.criminalsRole.Location = new System.Drawing.Point(3, 362);
            this.criminalsRole.Name = "criminalsRole";
            this.criminalsRole.Size = new System.Drawing.Size(202, 21);
            this.criminalsRole.TabIndex = 8;
            this.criminalsRole.SelectedIndexChanged += new System.EventHandler(this.criminalsRole_SelectedIndexChanged);
            // 
            // ctatusresCase
            // 
            this.ctatusresCase.FormattingEnabled = true;
            this.ctatusresCase.Location = new System.Drawing.Point(211, 362);
            this.ctatusresCase.Name = "ctatusresCase";
            this.ctatusresCase.Size = new System.Drawing.Size(208, 21);
            this.ctatusresCase.TabIndex = 9;
            this.ctatusresCase.SelectedIndexChanged += new System.EventHandler(this.ctatusresCase_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(208, 317);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Criminal\'s status:";
            // 
            // chooseCrim2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(446, 463);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "chooseCrim2";
            this.Text = "chooseCrim";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chcrimdb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.DataGridView chcrimdb;
        private System.Windows.Forms.Button choose;
        private System.Windows.Forms.ComboBox criminalsRole;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ctatusresCase;
        private System.Windows.Forms.Label label2;
    }
}