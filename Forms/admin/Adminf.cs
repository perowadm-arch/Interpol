using Interpol.Classes;
using Interpol.Forms.admin;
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

namespace Interpol.Forms
{
    public partial class Adminf : Form
    {
        DBConnection database = new DBConnection();
        string currentView = "";
        public Adminf()
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            currentView = "users";

            try
            {
                Table.DataSource = DBFunc.Select("SELECT Passwords.IDUser, TitleUser, Password, COUNT(DetectiveCase.IDCase) AS Cases FROM Passwords LEFT JOIN DetectiveCase ON Passwords.IDUser = DetectiveCase.IDUser GROUP BY Passwords.IDUser, TitleUser, Password");     
                Table.Columns["IDUser"].Visible = false;
                Table.Visible = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            addButton.Visible = true;
            editButton.Visible = true;
            moreButton.Visible = true;
            delButton.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentView = "criminals";


        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentView = "cases";


        }

        private void Table_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Table_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void addButton_Click(object sender, EventArgs e)
        {

        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (Table.CurrentRow == null) return;

            int id = Convert.ToInt32(Table.CurrentRow.Cells["IDUser"].Value);
            infoform usercard = new infoform(infoform.CardMode.Edit, id);

            try
            {
                switch (currentView)
                {
                    case "users":
                        usercard.ShowDialog();
                        if (usercard.DialogResult == DialogResult.OK)
                        {
                            Table.DataSource = DBFunc.Select("SELECT Passwords.IDUser, TitleUser, Password, COUNT(DetectiveCase.IDCase) AS Cases FROM Passwords LEFT JOIN DetectiveCase ON Passwords.IDUser = DetectiveCase.IDUser GROUP BY Passwords.IDUser, TitleUser, Password");
                            Table.Columns["IDUser"].Visible = false;
                        }
                        break;
                    case "criminals":

                        break;
                    case "cases":

                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void moreButton_Click(object sender, EventArgs e)
        {
            if (Table.CurrentRow == null) return;

            int id = Convert.ToInt32(Table.CurrentRow.Cells["IDUser"].Value);
            infoform usercard = new infoform(infoform.CardMode.View, id);

            try
            {
                switch (currentView)
                {
                    case "users":
                        usercard.ShowDialog();
                        break;
                    case "criminals":

                        break;
                    case "cases":

                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void delButton_Click(object sender, EventArgs e)
        {

        }
    }
}
