using Interpol.Classes;
using Interpol.Forms.admin;
using System;
using System.Collections;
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
    public partial class Detectivef : Form
    {
        DBConnection database = new DBConnection();
        string currentView = "";

        public Detectivef()
        {
            InitializeComponent();
            Theme.Apply(this);
            this.Width = 950;
        }

        void LoadUsers(string search = "")
        {
            string queryGetUsers = "SELECT Passwords.IDUser, TitleUser AS Role, Password, COUNT(DetectiveCase.IDCase) AS Cases FROM Passwords LEFT JOIN DetectiveCase ON Passwords.IDUser = DetectiveCase.IDUser";

            if (!string.IsNullOrWhiteSpace(search))
            {
                queryGetUsers += " WHERE TitleUser LIKE @search OR Password LIKE @search ";

            }
            queryGetUsers += " GROUP BY Passwords.IDUser, TitleUser, Password";
            Table.DataSource = DBFunc.Select(queryGetUsers, new SqlParameter("@search", "%" + search + "%"));

            Table.Columns["IDUser"].Visible = false;
            Table.Visible = true;
        }

        void LoadCriminals(string search = "")
        {
            string queryGetCrim = "SELECT Criminal.IDCriminal, PhotoLink, FirstNameCriminal AS [First name], MiddleNameCriminal AS [Middle name], LastNameCriminal AS [Last name], NicknameCriminal AS [Nickname], NameCase AS [Case name], isArchived AS Archive, DeathDate AS [Date of death], Features FROM Criminal LEFT JOIN CaseInfo ON Criminal.IDCriminal = CaseInfo.IDCriminal LEFT JOIN CrimeCase ON CaseInfo.IDCase = CrimeCase.IDCase LEFT JOIN City bc ON Criminal.IDBirthCity = bc.IDCity LEFT JOIN City rc ON Criminal.IDLastResidenceCity = rc.IDCity";

            if (!string.IsNullOrWhiteSpace(search))
            {
                queryGetCrim += @" WHERE FirstNameCriminal LIKE @search 
                       OR MiddleNameCriminal LIKE @search 
                       OR LastNameCriminal LIKE @search 
                       OR NicknameCriminal LIKE @search 
                       OR NameCase LIKE @search 
                       OR isArchived LIKE @search
                       OR Features LIKE @search
                       OR bc.NameCity LIKE @search
                       OR rc.NameCity LIKE @search
                       OR EXISTS (
                       SELECT 1 FROM CriminalProfBelonging pb 
                       INNER JOIN CriminalProf p ON pb.IDProf = p.IDProf 
                       WHERE pb.IDCriminal = Criminal.IDCriminal AND p.NameProf LIKE @search)
                       OR EXISTS (
                       SELECT 1 FROM Nationality n 
                       INNER JOIN Country co ON n.IDCountry = co.IDCountry 
                       WHERE n.IDCriminal = Criminal.IDCriminal AND co.NameCountry LIKE @search)
                       OR EXISTS (
                       SELECT 1 FROM GroupingCriminals gc 
                       INNER JOIN CriminalGroup g ON gc.IDGroup = g.IDGroup 
                       WHERE gc.IDCriminal = Criminal.IDCriminal AND g.NameGroup LIKE @search)";
            }

            Table.DataSource = DBFunc.Select(queryGetCrim, new SqlParameter("@search", "%" + search + "%"));

            Table.Columns["IDCriminal"].Visible = false;
            Table.Columns["PhotoLink"].Visible = false;
            Table.Columns["Features"].Visible = false;
            Table.Visible = true;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            currentView = "users";

            try
            {
                LoadUsers();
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
            try
            {
                LoadCriminals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            currentView = "criminals";

            addButton.Visible = true;
            editButton.Visible = true;
            moreButton.Visible = true;
            delButton.Visible = true;
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentView = "cases";



            addButton.Visible = true;
            editButton.Visible = true;
            moreButton.Visible = true;
            delButton.Visible = true;
        }

        private void Table_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Table_SelectionChanged(object sender, EventArgs e)
        {
            

            if(currentView == "criminals")
            {
                if (Table.CurrentRow == null) return;



                string PhotoLink = Table.CurrentRow.Cells["PhotoLink"].Value.ToString().Trim();
                OtherFunc.LoadPhoto(pictureBox1, PhotoLink);
                this.Width = 1090;
                pictureBox1.Visible = true;
            }
            else
            {
                pictureBox1.Visible = false;
                this.Width = 950;
            }
        }



        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                switch (currentView)
                {
                    case "users":
                        infoform usercard = new infoform(infoform.CardMode.Add, 0);
                        usercard.ShowDialog();
                        LoadUsers();
                        break;
                    case "criminals":
                        infocriminal criminalcard = new infocriminal(infocriminal.CardMode.Add, 0);
                        criminalcard.ShowDialog();
                        LoadCriminals();
                        break;
                    case "cases":

                        break;
                    case "groups":

                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (Table.CurrentRow == null) return;

            
            try
            {
                switch (currentView)
                {
                    case "users":
                        int iduser = Convert.ToInt32(Table.CurrentRow.Cells["IDUser"].Value);
                        infoform usercard = new infoform(infoform.CardMode.Edit, iduser);
                        usercard.ShowDialog();
                        LoadUsers();
                        break;
                    case "criminals":
                        int idcrim = Convert.ToInt32(Table.CurrentRow.Cells["IDCriminal"].Value);
                        infocriminal criminalcard = new infocriminal(infocriminal.CardMode.Edit, idcrim);
                        criminalcard.ShowDialog();
                        LoadCriminals();
                        break;
                    case "cases":

                        break;
                    case "groups":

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

            try
            {
                switch (currentView)
                {
                    case "users":
                        int iduser = Convert.ToInt32(Table.CurrentRow.Cells["IDUser"].Value);
                        infoform usercard = new infoform(infoform.CardMode.View, iduser);
                        usercard.ShowDialog();
                        break;
                    case "criminals":
                        int idcrim = Convert.ToInt32(Table.CurrentRow.Cells["IDCriminal"].Value);
                        infocriminal criminalcard = new infocriminal(infocriminal.CardMode.View, idcrim);
                        criminalcard.ShowDialog();
                        break;
                    case "cases":

                        break;
                    case "groups":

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
            if (Table.CurrentRow == null) return;

            try
            {
                switch (currentView)
                {
                    case "users":
                        int iduser = Convert.ToInt32(Table.CurrentRow.Cells["IDUser"].Value);

                        if (Table.CurrentRow.Cells["Role"].Value.ToString().Trim() == "Admin")
                        {
                            MessageBox.Show("Admin couldn't be deleted");
                            return;
                        }

                        if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                        {
                            return;
                        }

                        DBFunc.UpdInsDel("DELETE FROM DetectiveCase WHERE IDUser = @id", new SqlParameter("@id", iduser));
                        DBFunc.UpdInsDel("DELETE FROM Passwords WHERE IDUser = @id", new SqlParameter("@id", iduser));
                        LoadUsers();
                        break;
                    case "criminals":
                        int idcrim = Convert.ToInt32(Table.CurrentRow.Cells["IDCriminal"].Value);

                        if (MessageBox.Show("Delete this criminal?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                        {
                            return;
                        }

                        DBFunc.UpdInsDel("DELETE FROM Punishment WHERE IDCriminal = @id", new SqlParameter("@id", idcrim));
                        DBFunc.UpdInsDel("DELETE FROM CaseInfo WHERE IDCriminal = @id", new SqlParameter("@id", idcrim));
                        DBFunc.UpdInsDel("DELETE FROM CriminalProfBelonging WHERE IDCriminal = @id", new SqlParameter("@id", idcrim));
                        DBFunc.UpdInsDel("DELETE FROM GroupingCriminals WHERE IDCriminal = @id", new SqlParameter("@id", idcrim));
                        DBFunc.UpdInsDel("DELETE FROM LanguageProfic WHERE IDCriminal = @id", new SqlParameter("@id", idcrim));
                        DBFunc.UpdInsDel("DELETE FROM Nationality WHERE IDCriminal = @id", new SqlParameter("@id", idcrim));
                        DBFunc.UpdInsDel("DELETE FROM Criminal WHERE IDCriminal = @id", new SqlParameter("@id", idcrim));
                        LoadCriminals();
                        break;
                    case "cases":

                        break;
                    case "groups":

                        break;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void groupsbutt_Click(object sender, EventArgs e)
        {
            currentView = "groups";

            
        }

        private void clear_Click(object sender, EventArgs e)
        {
            SearchBar.Clear();
        }

        private void SearchBar_TextChanged(object sender, EventArgs e)
        {
            string text = SearchBar.Text.Trim();

            switch (currentView)
            {
                case "users":
                    LoadUsers(text);
                    break;
                case "criminals":
                    LoadCriminals(text);
                    break;
                case "cases":
                    //LoadCases(text);
                    break;
                case "groups":
                    //LoadGroups(text);
                    break;
            }
        }
    }
}
