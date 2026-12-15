namespace Interpol.Forms.admin.group
{
    partial class chooseCrim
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
            this.logoBox = new System.Windows.Forms.PictureBox();
            this.chcrimdb = new System.Windows.Forms.DataGridView();
            this.choose = new System.Windows.Forms.Button();
            this.cardPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chcrimdb)).BeginInit();
            this.SuspendLayout();
            // 
            // cardPanel
            // 
            this.cardPanel.Controls.Add(this.choose);
            this.cardPanel.Controls.Add(this.chcrimdb);
            this.cardPanel.Controls.Add(this.logoBox);
            this.cardPanel.Location = new System.Drawing.Point(12, 12);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(422, 439);
            this.cardPanel.TabIndex = 5;
            // 
            // logoBox
            // 
            this.logoBox.Location = new System.Drawing.Point(176, 3);
            this.logoBox.Name = "logoBox";
            this.logoBox.Size = new System.Drawing.Size(67, 49);
            this.logoBox.TabIndex = 4;
            this.logoBox.TabStop = false;
            // 
            // chcrimdb
            // 
            this.chcrimdb.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.chcrimdb.Location = new System.Drawing.Point(3, 58);
            this.chcrimdb.Name = "chcrimdb";
            this.chcrimdb.Size = new System.Drawing.Size(416, 332);
            this.chcrimdb.TabIndex = 5;
            this.chcrimdb.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.chcrimdb_CellContentClick);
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
            // chooseCrim
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(446, 463);
            this.Controls.Add(this.cardPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "chooseCrim";
            this.Text = "chooseCrim";
            this.cardPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logoBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chcrimdb)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel cardPanel;
        private System.Windows.Forms.PictureBox logoBox;
        private System.Windows.Forms.DataGridView chcrimdb;
        private System.Windows.Forms.Button choose;
    }
}