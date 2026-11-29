using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Interpol.Classes;
using Interpol.Forms;

namespace Interpol
{
    public partial class Login : Form
    {
        DBConnection database = new DBConnection();
        public Login()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Password_TextChanged(object sender, EventArgs e)
        {

        }

        private void Loginbutton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Password.Text))
            {
                var queryGetRole = $"SELECT TitleUser FROM Passwords WHERE Password = '{Password.Text}'";


                try
                {
                    var table = DBFunc.Select(
                        "SELECT TitleUser FROM Passwords WHERE Password = @pass",
                        new SqlParameter("@pass", Password.Text));

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("Incorrect password");
                        Password.Focus();
                        Password.SelectAll();
                        return;
                    }

                    string role = table.Rows[0][0].ToString().Trim();

                    Form next = null;

                    if (role == "Admin") next = new Adminf();
                    else if (role == "Detective") next = new Detectivef();
                    else if (role == "Patrol") next = new Patrolf();
                    else if (role == "Analytic") next = new Analyticf();

                    if (next == null)
                    {
                        MessageBox.Show("Unknown role: " + role);
                        return;
                    }

                    Password.Clear();
                    Hide();
                    next.ShowDialog();
                    Show();
                    Password.Select();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
            else
            {
                MessageBox.Show("Enter the password");
                Password.Select();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
