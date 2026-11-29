using Interpol.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interpol.Forms.admin
{
    public partial class infoform : Form
    {
        public enum CardMode
        { View, Edit };

        CardMode mode;
        int id;

        public infoform(CardMode mode, int id)
        {

            InitializeComponent();
            Theme.Apply(this);

            this.mode = mode;
            this.id = id;

            comboBox1.Items.AddRange(new object[] { "Admin", "Detective", "Patrol", "Analytic" });

            LoadData();

            if (mode == CardMode.View)
            {
                comboBox1.Enabled = false; 
                textBox1.ReadOnly = true; 
                saveButton.Visible = false;
                Text = "Information";
            }
            else
            {
                Text = "Edit";
                saveButton.Visible = true;
            }
        }

        void LoadData()
        {
            var t = DBFunc.Select("SELECT TitleUser, Password FROM Passwords WHERE IDUser = @id", new SqlParameter("@id", id));

            if (t.Rows.Count == 0) return;

            string role = t.Rows[0]["TitleUser"].ToString().Trim();
            comboBox1.SelectedItem = role;
            textBox1.Text = t.Rows[0]["Password"].ToString();

            if (role == "Detective")
            {
                Cases.DataSource = DBFunc.Select("SELECT NameCase,CaseOpening, CaseClosing, StatusResult FROM DetectiveCase INNER JOIN CrimeCase ON DetectiveCase.IDCase = CrimeCase.IDCase WHERE DetectiveCase.IDUser = @id", new SqlParameter("@id", id));
                Cases.Visible = true;
                labelCases.Visible = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Cases_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                DBFunc.UpdInsDel(
                    "UPDATE Passwords SET TitleUser = @role, Password = @pass WHERE IDUser = @id",
                    new SqlParameter("@role", comboBox1.SelectedItem.ToString()),
                    new SqlParameter("@pass", textBox1.Text),
                    new SqlParameter("@id", id));

                DialogResult = DialogResult.OK;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void labelCases_Click(object sender, EventArgs e)
        {

        }
    }
}
