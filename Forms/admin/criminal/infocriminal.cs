using Interpol.Classes;
using Interpol.Forms.admin.criminal;
using Interpol.Forms.admin.group;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Interpol.Forms.admin
{
    public partial class infocriminal : Form
    {
        public enum CardMode
        { View, Edit, Add };

        CardMode mode;
        int id;
        string currentPhoto = "";

        public infocriminal(CardMode mode, int id)
        {

            InitializeComponent();
            Theme.Apply(this);

            this.mode = mode;
            this.id = id;

            hairCol.Items.AddRange(new object[] { "Dark", "Brown", "Blonde", "Grey", "Red", "Other" });
            eyeCol.Items.AddRange(new object[] { "Brown", "Grey", "Green", "Blue" });
            ArchiveReas.Items.AddRange(new object[] { "", "Dead", "Quit" });
            birthCity.DataSource = DBFunc.Select("SELECT IDCity, NameCity FROM City");
            birthCity.DisplayMember = "NameCity";
            birthCity.ValueMember = "IDCity";
            lastRes.DataSource = DBFunc.Select("SELECT IDCity, NameCity FROM City");
            lastRes.DisplayMember = "NameCity";
            lastRes.ValueMember = "IDCity";
            LanguageList.DataSource = DBFunc.Select("SELECT IDLanguage, NameLanguage FROM Languages");
            LanguageList.DisplayMember = "NameLanguage";
            LanguageList.ValueMember = "IDLanguage";
            NationalityList.DataSource = DBFunc.Select("SELECT IDCountry, NameCountry FROM Country");
            NationalityList.DisplayMember = "NameCountry";
            NationalityList.ValueMember = "IDCountry";
           
            professionList.DataSource = DBFunc.Select("SELECT IDProf, NameProf FROM CriminalProf");
            professionList.DisplayMember = "NameProf";
            professionList.ValueMember = "IDProf";

            if (mode == CardMode.View)
            {
                LoadData();
                OtherFunc.SetEditable(this, mode != CardMode.View);
                Text = "Information";
            }
            else if (mode == CardMode.Edit)
            {
                LoadData();
                OtherFunc.SetEditable(this, mode != CardMode.View);
                Text = "Edit";
                changegroups.Visible = true;
                saveButton.Visible = true;
                changePhoto.Visible = true;
                changePhoto.Text = "CHANGE PHOTO";
            }
            else
            {
                Text = "Add";
                OtherFunc.SetEditable(this, mode != CardMode.View);
                OtherFunc.LoadPhoto(pictureBox1, "");
                saveButton.Visible = true;
                changegroups.Visible = true;
                changePhoto.Visible = true;
                changePhoto.Text = "ADD PHOTO";
            }

        }

        

        void LoadData()
        {
            var t = DBFunc.Select("SELECT c.*, bc.NameCity AS BirthCity, rc.NameCity AS ResidenceCity, l.NameLanguage, co.NameCountry, g.NameGroup, p.NameProf, " + 
                "cc.NameCase AS [Case], ci.CriminalStatus AS [Role], ci.StatusResultCase AS [Status] " + 
                "FROM Criminal c INNER JOIN City bc ON c.IDBirthCity = bc.IDCity INNER JOIN City rc ON c.IDLastResidenceCity = rc.IDCity " + 
                "LEFT JOIN LanguageProfic lp ON lp.IDCriminal = c.IDCriminal LEFT JOIN Languages l ON l.IDLanguage = lp.IDLanguage " + 
                "LEFT JOIN Nationality n ON n.IDCriminal = c.IDCriminal LEFT JOIN Country co ON co.IDCountry = n.IDCountry " + 
                "LEFT JOIN GroupingCriminals gc ON gc.IDCriminal = c.IDCriminal LEFT JOIN CriminalGroup g ON g.IDGroup = gc.IDGroup " + 
                "LEFT JOIN CriminalProfBelonging pb ON pb.IDCriminal = c.IDCriminal LEFT JOIN CriminalProf p ON p.IDProf = pb.IDProf " + 
                "LEFT JOIN CaseInfo ci ON ci.IDCriminal = c.IDCriminal LEFT JOIN CrimeCase cc ON cc.IDCase = ci.IDCase WHERE c.IDCriminal = @id", new SqlParameter("@id", id));

            if (t.Rows.Count == 0) return;

            currentPhoto = t.Rows[0]["PhotoLink"].ToString().Trim();
            OtherFunc.LoadPhoto(pictureBox1, currentPhoto);

            ArchiveReas.Text = t.Rows[0]["isArchived"].ToString();
            birthdate.Value = (DateTime)t.Rows[0]["BirthDate"];
            
            Features.Text = t.Rows[0]["Features"].ToString();
            firstName.Text = t.Rows[0]["FirstNameCriminal"].ToString();
            middleName.Text = t.Rows[0]["MiddleNameCriminal"].ToString();
            lastName.Text = t.Rows[0]["LastNameCriminal"].ToString();
            textBox1.Text = t.Rows[0]["NicknameCriminal"].ToString();
            height.Text = t.Rows[0]["Height"].ToString();
            hairCol.SelectedItem = t.Rows[0]["HairColor"].ToString().Trim();
            eyeCol.SelectedItem = t.Rows[0]["EyesColor"].ToString().Trim();

            birthCity.SelectedValue = t.Rows[0]["IDBirthCity"];
            lastRes.SelectedValue = t.Rows[0]["IDLastResidenceCity"];

            foreach (DataRow row in t.Rows)
            {
                if (row["NameLanguage"] != DBNull.Value)
                {
                    for (int i = 0; i < LanguageList.Items.Count; i++)
                    {
                        if (LanguageList.GetItemText(LanguageList.Items[i]) == row["NameLanguage"].ToString().Trim())
                        {
                            LanguageList.SetItemChecked(i, true);
                        }
                    }
                }
                if (row["NameCountry"] != DBNull.Value)
                {
                    for (int i = 0; i < NationalityList.Items.Count; i++)
                    {
                        if (NationalityList.GetItemText(NationalityList.Items[i]) == row["NameCountry"].ToString().Trim())
                        {
                            NationalityList.SetItemChecked(i, true);
                        }
                    }
                }
                if (row["NameProf"] != DBNull.Value)
                {
                    for (int i = 0; i < professionList.Items.Count; i++)
                    {
                        if (professionList.GetItemText(professionList.Items[i]) == row["NameProf"].ToString().Trim())
                        {
                            professionList.SetItemChecked(i, true);
                        }
                    }
                }
            }


            if (t.Rows[0]["DeathDate"] != DBNull.Value)
            {
                deathdate.Checked = true;
                deathdate.Value = (DateTime)t.Rows[0]["DeathDate"];
            }
            else
            {
                deathdate.Checked = false;
            }

            

            LoadGroups();
            LoadCases();
        }

        void LoadCases()
        {
            dataGridView1.DataSource = DBFunc.Select("SELECT NicknameCriminal AS [Nickname], NameCase AS [Case], CriminalStatus AS [Criminal role], StatusResultCase AS [Current status] FROM Criminal INNER JOIN CaseInfo ON Criminal.IDCriminal = CaseInfo.IDCriminal INNER JOIN CrimeCase ON CaseInfo.IDCase = CrimeCase.IDCase WHERE Criminal.IDCriminal = @id", new SqlParameter("@id", id)); 
        }

        void LoadGroups()
        {
            groupList.DataSource = DBFunc.Select("SELECT g.NameGroup FROM GroupingCriminals gc INNER JOIN CriminalGroup g ON gc.IDGroup = g.IDGroup WHERE gc.IDCriminal = @id", new System.Data.SqlClient.SqlParameter("@id", id));
        }

        bool SaveCriminal()
        {
            try
            {
                if (!OtherFunc.CheckFilled(this, middleName, textBox1, Features, ArchiveReas, professionList, groupList))
                {
                    return false;
                }

                int h;

                if (!int.TryParse(height.Text, out h) || h < 50 || h > 250)
                {
                    MessageBox.Show("Incorrect height value");
                    return false;
                }
                if (birthdate.Value.Date > DateTime.Today)
                {
                    MessageBox.Show("Birth date cannot be in the future");
                    return false;
                }
                if (deathdate.Checked && deathdate.Value.Date < birthdate.Value.Date)
                {
                    MessageBox.Show("Death date cannot be earlier than birth date");
                    return false;
                }
                if (deathdate.Checked && deathdate.Value.Date > DateTime.Today)
                {
                    MessageBox.Show("Death date cannot be in the future");
                    return false;
                }

                object mn = string.IsNullOrWhiteSpace(middleName.Text) ? (object)DBNull.Value : middleName.Text;
                object nn = string.IsNullOrWhiteSpace(textBox1.Text) ? (object)DBNull.Value : textBox1.Text;
                object ft = string.IsNullOrWhiteSpace(Features.Text) ? (object)DBNull.Value : Features.Text;
                object ar = string.IsNullOrWhiteSpace(ArchiveReas.Text) ? (object)DBNull.Value : ArchiveReas.Text;
                object dd = deathdate.Checked ? (object)deathdate.Value.Date : DBNull.Value;
                object pl = string.IsNullOrWhiteSpace(currentPhoto) ? (object)DBNull.Value : currentPhoto;

                if (mode == CardMode.Edit)
                {
                    DBFunc.UpdInsDel(
                        "UPDATE Criminal SET FirstNameCriminal = @fn, MiddleNameCriminal = @mn, LastNameCriminal = @ln, " +
                        "NicknameCriminal = @nn, BirthDate = @bd, DeathDate = @dd, Features = @ft, EyesColor = @ec, " +
                        "HairColor = @hc, Height = @h, IDBirthCity = @bc, IDLastResidenceCity = @rc, isArchived = @ar, " +
                        "PhotoLink = @pl WHERE IDCriminal = @id",
                        new SqlParameter("@fn", firstName.Text),
                        new SqlParameter("@mn", mn),
                        new SqlParameter("@ln", lastName.Text),
                        new SqlParameter("@nn", nn),
                        new SqlParameter("@bd", birthdate.Value.Date),
                        new SqlParameter("@dd", dd),
                        new SqlParameter("@ft", ft),
                        new SqlParameter("@ec", eyeCol.Text),
                        new SqlParameter("@hc", hairCol.Text),
                        new SqlParameter("@h", h),
                        new SqlParameter("@bc", birthCity.SelectedValue),
                        new SqlParameter("@rc", lastRes.SelectedValue),
                        new SqlParameter("@ar", ar),
                        new SqlParameter("@pl", pl),
                        new SqlParameter("@id", id));
                }
                else if (mode == CardMode.Add)
                {
                    DBFunc.UpdInsDel(
                        "INSERT INTO Criminal (FirstNameCriminal, MiddleNameCriminal, LastNameCriminal, NicknameCriminal, " +
                        "BirthDate, DeathDate, Features, EyesColor, HairColor, Height, IDBirthCity, IDLastResidenceCity, isArchived, PhotoLink) " +
                        "VALUES (@fn, @mn, @ln, @nn, @bd, @dd, @ft, @ec, @hc, @h, @bc, @rc, @ar, @pl);",
                        new SqlParameter("@fn", firstName.Text),
                        new SqlParameter("@mn", mn),
                        new SqlParameter("@ln", lastName.Text),
                        new SqlParameter("@nn", nn),
                        new SqlParameter("@bd", birthdate.Value.Date),
                        new SqlParameter("@dd", dd),
                        new SqlParameter("@ft", ft),
                        new SqlParameter("@ec", eyeCol.Text),
                        new SqlParameter("@hc", hairCol.Text),
                        new SqlParameter("@h", h),
                        new SqlParameter("@bc", birthCity.SelectedValue),
                        new SqlParameter("@rc", lastRes.SelectedValue),
                        new SqlParameter("@ar", ar),
                        new SqlParameter("@pl", pl));

                    DataTable res = DBFunc.Select("SELECT MAX(IDCriminal) FROM Criminal");
                    id = Convert.ToInt32(res.Rows[0][0]);
                }

                OtherFunc.SaveList("LanguageProfic", "IDCriminal", id, "IDLanguage", LanguageList);
                OtherFunc.SaveList("Nationality", "IDCriminal", id, "IDCountry", NationalityList);
                OtherFunc.SaveList("CriminalProfBelonging", "IDCriminal", id, "IDProf", professionList);

                return true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void logoBox_Click(object sender, EventArgs e)
        {

        }

        private void birthdate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Features_TextChanged(object sender, EventArgs e)
        {

        }

        private void firstName_TextChanged(object sender, EventArgs e)
        {

        }

        private void middleName_TextChanged(object sender, EventArgs e)
        {

        }

        private void lastName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e) //nickname
        {

        }

        private void deathdate_ValueChanged(object sender, EventArgs e)
        {
            if (deathdate.Checked)
            {
                ArchiveReas.SelectedItem = "Dead";
            }
            else if (ArchiveReas.Text == "Dead")
            {
                ArchiveReas.SelectedItem = "";
            }
        }

        private void birthCity_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void height_TextChanged(object sender, EventArgs e)
        {

        }

        private void hairCol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void eyeCol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void NationalityList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LanguageList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lastRes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void groupList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void professionList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ArchiveReas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void saveButton_Click(object sender, EventArgs e)
        {
            if (SaveCriminal())
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void groupList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupsHistory_Click(object sender, EventArgs e)
        {
            try
            {
                if (mode == CardMode.Add) return;
                groups groupform = new groups(groups.CardMode.View, id);
                groupform.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void changegroups_Click(object sender, EventArgs e)
        {
            try
            {
                if (mode == CardMode.Add)
                {
                    if (!SaveCriminal())
                    {
                        return;
                    }

                    groups groupform = new groups(groups.CardMode.Edit, id);
                    groupform.ShowDialog();

                    this.Hide();
                    infocriminal infcr = new infocriminal(infocriminal.CardMode.Edit, id);
                    infcr.ShowDialog();
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    
                    LoadGroups();
                    
                    mode = CardMode.Edit;
                    Text = "Edit";
                }
                else
                {
                    groups groupform = new groups(groups.CardMode.Edit, id);
                    groupform.ShowDialog();
                    LoadGroups();
                }
               
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void changePhoto_Click(object sender, EventArgs e)
        {
            string savedFile = OtherFunc.SelectPhoto(pictureBox1);
            if (!string.IsNullOrEmpty(savedFile))
            {
                currentPhoto = savedFile;
            }
        }
    }
}
