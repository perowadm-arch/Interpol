using Interpol.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interpol.Forms.admin
{
    public partial class infoform : Form
    {
        public enum CardMode
        { View, Edit, Add };

        CardMode mode;
        int id;

        public infoform(CardMode mode, int id)
        {

            InitializeComponent();
            Theme.Apply(this);

            this.mode = mode;
            this.id = id;

            comboBox1.Items.AddRange(new object[] { "Admin", "Detective", "Patrol", "Analytic" });

            deletecase.Visible = false;
            replaceButton.Visible = false;
            addnewButton.Visible = false;
            label3.Visible = false;
            chooseCase.Visible = false;
            Cases.Visible = false;
            labelCases.Visible = false;

            if (mode == CardMode.View)
            {
                LoadData();
                comboBox1.Enabled = false; 
                textBox1.ReadOnly = true; 
                saveButton.Visible = false;
                
                Text = "Information";
            }
            else if(mode == CardMode.Edit)
            {
                LoadData();
                Text = "Edit";
                saveButton.Visible = true;
                

            }
            else
            {
                Text = "Add";
                saveButton.Visible = true;
              
            }
        }

        void LoadData()
        {
            try
            {
                var t = DBFunc.Select("SELECT TitleUser, Password FROM Passwords WHERE IDUser = @id", new SqlParameter("@id", id));

                if (t.Rows.Count == 0) return;

                string role = t.Rows[0]["TitleUser"].ToString().Trim();
                comboBox1.SelectedItem = role;
                textBox1.Text = t.Rows[0]["Password"].ToString();

                if (role == "Detective")
                {
                    LoadCases();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void LoadCases()
        {
            try
            {
                Cases.DataSource = DBFunc.Select("SELECT CrimeCase.IDCase, NameCase AS [Case name],CaseOpening AS [Case opening date], CaseClosing AS [Case closing date], StatusResult AS [Current case status] FROM DetectiveCase INNER JOIN CrimeCase ON DetectiveCase.IDCase = CrimeCase.IDCase WHERE DetectiveCase.IDUser = @id", new SqlParameter("@id", id));
                Cases.Columns["IDCase"].Visible = false;
                Cases.Visible = true;
                labelCases.Visible = true;
                
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;
            if ((comboBox1.SelectedItem.ToString() == "Detective"))
            {
                if ((mode != CardMode.View)) {
                    var c = DBFunc.Select("SELECT IDCase, NameCase FROM CrimeCase");
                    chooseCase.DisplayMember = "NameCase";
                    chooseCase.ValueMember = "IDCase";
                    chooseCase.DataSource = c;
                    chooseCase.SelectedIndex = -1;
                    label3.Visible = true;
                    chooseCase.Visible = true;

                    if ((mode == CardMode.Edit))
                    {
                        replaceButton.Visible = true;
                        addnewButton.Visible = true;
                        deletecase.Visible = true;
                    }
                    else
                    {
                        deletecase.Visible = false;
                        replaceButton.Visible = false;
                        addnewButton.Visible = false;
                    }
                }
            }
            else
            {
                label3.Visible = false;
                chooseCase.Visible = false;
                replaceButton.Visible = false;
                addnewButton.Visible = false;
                deletecase.Visible = false;
            }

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
                if(comboBox1.SelectedItem == null)
                {
                    MessageBox.Show("Choose a role");
                    return;
                }
                
                string role = comboBox1.SelectedItem.ToString();
                string pass = textBox1.Text.Trim();

                if (string.IsNullOrWhiteSpace(pass))
                {
                    MessageBox.Show("Enter the password");
                    return;
                }

                if (mode == CardMode.Edit)
                {
                    var exists = DBFunc.Select("SELECT IDUser FROM Passwords WHERE Password = @pass AND IDUser <> @id",
                    new SqlParameter("@pass", pass),
                    new SqlParameter("@id", id));

                    if (exists.Rows.Count > 0)
                    {
                        MessageBox.Show("This password is already used");
                        return;
                    }

                    DBFunc.UpdInsDel(
                    "UPDATE Passwords SET TitleUser = @role, Password = @pass WHERE IDUser = @id",
                    new SqlParameter("@role", role),
                    new SqlParameter("@pass", pass),
                    new SqlParameter("@id", id));

                    if (role != "Detective")
                    {
                        DBFunc.UpdInsDel("DELETE FROM DetectiveCase WHERE IDUser = @id", new SqlParameter("@id", id));
                        Cases.Visible = false;
                        labelCases.Visible = false;
                    }

                    DialogResult = DialogResult.OK;
                }
                else if(mode == CardMode.Add)
                {
                    var exists = DBFunc.Select("SELECT IDUser FROM Passwords WHERE Password = @pass",
                    new SqlParameter("@pass", pass));

                    if (exists.Rows.Count > 0)
                    {
                        MessageBox.Show("This password is already used");
                        return;
                    }
                    if (comboBox1.SelectedItem.ToString() == "Detective")
                    {
                        if (chooseCase.SelectedItem == null)
                        {
                            MessageBox.Show("Choose the case");
                            return;
                        }

                        DBFunc.UpdInsDel(
                        "INSERT INTO Passwords (TitleUser, Password) VALUES (@role, @pass)",
                        new SqlParameter("@role", comboBox1.SelectedItem.ToString()),
                        new SqlParameter("@pass", textBox1.Text.Trim()));

                        var i = DBFunc.Select("SELECT MAX(IDUser) FROM Passwords");

                        int newid = Convert.ToInt32(i.Rows[0][0]);

                        DBFunc.UpdInsDel(
                        "INSERT INTO DetectiveCase (IDUser, IDCase) VALUES (@id, @idcase)",
                        new SqlParameter("@id", newid),
                        new SqlParameter("@idcase", chooseCase.SelectedValue));

                        
                    }
                    else
                    {
                        DBFunc.UpdInsDel(
                        "INSERT INTO Passwords (TitleUser, Password) VALUES (@role, @pass)",
                        new SqlParameter("@role", comboBox1.SelectedItem.ToString()),
                        new SqlParameter("@pass", textBox1.Text.Trim()));

                    }

                    DialogResult = DialogResult.OK;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void labelCases_Click(object sender, EventArgs e)
        {

        }

        private void chooseCase_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void replaceButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (Cases.CurrentRow == null)
                {
                    MessageBox.Show("Select a case to replace");
                    return;
                }
                if (chooseCase.SelectedItem == null)
                {
                    MessageBox.Show("Choose the new case");
                    return;
                }

                int oldCaseId = Convert.ToInt32(Cases.CurrentRow.Cells["IDCase"].Value);
                int newCaseId = Convert.ToInt32(chooseCase.SelectedValue);

                if (oldCaseId == newCaseId)
                {
                    return;
                }

                var exists = DBFunc.Select("SELECT IDCase FROM DetectiveCase WHERE IDUser = @id AND IDCase = @idcase",
                new SqlParameter("@id", id),
                new SqlParameter("@idcase", newCaseId));

                if (exists.Rows.Count > 0)
                {
                    MessageBox.Show("This case is already assigned to this detective");
                    return;
                }

                DBFunc.UpdInsDel("UPDATE DetectiveCase SET IDCase = @idcase WHERE IDUser = @id AND IDCase = @oldcase",
                new SqlParameter("@id", id),
                new SqlParameter("@idcase", chooseCase.SelectedValue),
                new SqlParameter("@oldcase", oldCaseId));

                LoadCases();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addnewButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (chooseCase.SelectedItem == null)
                {
                    MessageBox.Show("Choose the case");
                    return;
                }
                var exists = DBFunc.Select("SELECT IDCase FROM DetectiveCase WHERE IDUser = @id AND IDCase = @idcase",
                new SqlParameter("@id", id),
                new SqlParameter("@idcase", chooseCase.SelectedValue));

                if (exists.Rows.Count > 0)
                {
                    MessageBox.Show("This case is already assigned to this detective");
                    return;
                }
                DBFunc.UpdInsDel("INSERT INTO DetectiveCase (IDUser, IDCase) VALUES (@id, @idcase)",
                new SqlParameter("@id", id),
                new SqlParameter("@idcase", chooseCase.SelectedValue));

                LoadCases();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deletecase_Click(object sender, EventArgs e)
        {
            try
            {
                if (Cases.CurrentRow == null)
                {
                    MessageBox.Show("Select a case");
                    return;
                }

                if (MessageBox.Show("Unassign this detective from this case?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }

                int oldCaseId = Convert.ToInt32(Cases.CurrentRow.Cells["IDCase"].Value);

                DBFunc.UpdInsDel("DELETE FROM DetectiveCase WHERE IDUser = @id AND IDCase = @idcase",
                new SqlParameter("@id", id),
                new SqlParameter("@idcase", oldCaseId));

                LoadCases();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
