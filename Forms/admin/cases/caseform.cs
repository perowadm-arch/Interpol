using Interpol.Classes;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace Interpol.Forms.admin.cases
{
    public partial class caseform : Form
    {
        public enum CardMode
        { View, Edit, Add };

        CardMode mode;
        int id;

        public caseform(CardMode mode, int id)
        {
            InitializeComponent();
            Theme.Apply(this);

            this.mode = mode;
            this.id = id;

            crimecity.DataSource = DBFunc.Select("SELECT IDCity, NameCity FROM City");
            crimecity.DisplayMember = "NameCity";
            crimecity.ValueMember = "IDCity";
            artsCb.DataSource = DBFunc.Select("SELECT IDArticle, NameArticle FROM Article");
            artsCb.DisplayMember = "NameArticle";
            artsCb.ValueMember = "IDArticle";
            casestatus.Items.AddRange(new object[] {"Active", "Closed"});

            if (mode == CardMode.View)
            {
                Text = "Information";
                LoadData();
                OtherFunc.SetEditable(this, mode != CardMode.View);
                saveButton.Visible = false;
                delcriminal.Visible = false;
                addcriminal.Visible = false;
                addArt.Visible = false;
                delArt.Visible = false;
                changeSt.Visible = false;
                artsCb.Visible = false;
                criminStChange.Visible = false;
            }
            else if (mode == CardMode.Edit)
            {
                Text = "Edit";
                LoadData();
                OtherFunc.SetEditable(this, mode != CardMode.View);
                saveButton.Visible = true;
                delcriminal.Visible = true;
                addcriminal.Visible = true;
                addArt.Visible = true;
                delArt.Visible = true;
                changeSt.Visible = true;
                artsCb.Visible = true;
                criminStChange.Visible = true;
            }
            else
            {
                Text = "Add";
                OtherFunc.SetEditable(this, mode != CardMode.View);
                saveButton.Visible = true;
                delcriminal.Visible = false;
                addcriminal.Visible = false;
                addArt.Visible = false;
                delArt.Visible = false;
                changeSt.Visible = false;
                artsCb.Visible = false;
                criminStChange.Visible = false;
            }
        }

        void LoadData()
        {
            var t = DBFunc.Select("SELECT CrimeCase.IDCase, NameCase, CaseOpening, CaseClosing, StatusResult, NameCity FROM CrimeCase LEFT JOIN CrimeScene ON CrimeCase.IDCase = CrimeScene.IDCase LEFT JOIN City ON CrimeScene.IDCity = City.IDCity WHERE CrimeCase.IDCase = @id", new SqlParameter("@id", id));

            

            if (t.Rows.Count == 0) return;
            nameCase.Text = t.Rows[0]["NameCase"].ToString().Trim();
            caseOpen.Value = (DateTime)t.Rows[0]["CaseOpening"];
            if (t.Rows[0]["CaseClosing"] != DBNull.Value)
            {
                caseClosing.Value = (DateTime)t.Rows[0]["CaseClosing"];
                caseClosing.Checked = true;
            }
            else
            {
                caseClosing.Checked = false;
            }
            casestatus.SelectedItem = t.Rows[0]["StatusResult"].ToString().Trim();

            foreach (DataRow row in t.Rows)
            {
                if (row["NameCity"] != DBNull.Value)
                {
                    for (int i = 0; i < crimecity.Items.Count; i++)
                    {
                        if (crimecity.GetItemText(crimecity.Items[i]) == row["NameCity"].ToString().Trim())
                        {
                            crimecity.SetItemChecked(i, true);
                        }
                    }
                }
            }

            LoadCriminals();
            LoadArticles();
        }

        void LoadCriminals()
        {
            criminalsincase.DataSource = DBFunc.Select("SELECT Criminal.IDCriminal, FirstNameCriminal, LastNameCriminal, CriminalStatus, StatusResultCase, MAX(DateExit) AS DateExit FROM Criminal INNER JOIN CaseInfo ON Criminal.IDCriminal = CaseInfo.IDCriminal LEFT JOIN Punishment ON Punishment.IDCriminal = CaseInfo.IDCriminal AND Punishment.IDCase = CaseInfo.IDCase WHERE CaseInfo.IDCase = @id GROUP BY Criminal.IDCriminal, FirstNameCriminal, LastNameCriminal, CriminalStatus, StatusResultCase", new SqlParameter("@id", id));

            criminalsincase.Columns["IDCriminal"].Visible = false;
        }

        void LoadArticles()
        {
            if (criminalsincase.CurrentRow == null)
            {
                articles.DataSource = null;
                return;
            }
            int idcrim = Convert.ToInt32(criminalsincase.CurrentRow.Cells["IDCriminal"].Value);

            articles.DataSource = DBFunc.Select("SELECT Article.IDArticle, NameArticle FROM Article INNER JOIN Punishment ON Article.IDArticle = Punishment.IDArticle WHERE IDCase = @id AND Punishment.IDCriminal = @crim", new SqlParameter("@id", id), new SqlParameter("@crim", idcrim));

            articles.Columns["IDArticle"].Visible = false;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!OtherFunc.CheckFilled(this, caseClosing))
                {
                    return;
                }

                string caseName = nameCase.Text.Trim();
                DateTime caseopen = caseOpen.Value.Date;
                object cc = caseClosing.Checked ? (object)caseClosing.Value.Date : DBNull.Value;
                string statusCase = casestatus.SelectedItem.ToString().Trim();
                if (caseClosing.Checked && caseClosing.Value.Date < caseOpen.Value.Date)
                {
                    MessageBox.Show("Closing date cannot be earlier than opening date");
                    return;
                }
                if (statusCase == "Closed" && !caseClosing.Checked)
                {
                    MessageBox.Show("Set a closing date for a closed case");
                    return;
                }
                if (statusCase == "Active" && caseClosing.Checked)
                {
                    MessageBox.Show("Active case cannot have a closing date");
                    return;
                }
                if (string.IsNullOrEmpty(caseName))
                {
                    MessageBox.Show("Enter case name");
                    return;
                }

                if (mode == CardMode.Edit)
                {
                    DBFunc.UpdInsDel("UPDATE CrimeCase SET NameCase = @name, CaseOpening = @co, CaseClosing = @cc, StatusResult = @sr WHERE IDCase = @id",
                        new SqlParameter("@name", caseName),
                        new SqlParameter("@id", id),
                        new SqlParameter("@co", caseopen),
                        new SqlParameter("@cc", cc),
                        new SqlParameter("@sr", statusCase));

                    OtherFunc.SaveList("CrimeScene", "IDCase", id, "IDCity", crimecity);
                    DialogResult = DialogResult.OK;

                    Close();
                }
                else if (mode == CardMode.Add)
                {

                    DBFunc.UpdInsDel("INSERT INTO CrimeCase (NameCase, CaseOpening, CaseClosing, StatusResult) VALUES (@name, @co, @cc, @sr)", new SqlParameter("@name", caseName), new SqlParameter("@co", caseopen),
                        new SqlParameter("@cc", cc),
                        new SqlParameter("@sr", statusCase));

                    DataTable res = DBFunc.Select("SELECT MAX(IDCase) FROM CrimeCase");
                    id = Convert.ToInt32(res.Rows[0][0]);
                    OtherFunc.SaveList("CrimeScene", "IDCase", id, "IDCity", crimecity);

                    this.Hide();
                    using (caseform csform = new caseform(caseform.CardMode.Edit, id))
                    {
                        csform.ShowDialog();
                    }
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }

                

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void changeSt_Click(object sender, EventArgs e)
        {
            if (casestatus.SelectedIndex == -1)
            {
                MessageBox.Show("Select the status");
                return;
            }

            try
            {
                string statusCase = casestatus.SelectedItem.ToString().Trim();
                if (casestatus.SelectedIndex == 1)
                {
                    if (criminalsincase.CurrentRow == null)
                    {
                        MessageBox.Show("Select a criminal");
                        return;
                    }

                    DataTable crims = DBFunc.Select("SELECT IDCriminal FROM CaseInfo WHERE IDCase = @case", new SqlParameter("@case", id));

                    foreach (DataRow row in crims.Rows)
                    {
                        int idcrim = Convert.ToInt32(row["IDCriminal"]);

                        chooseCrim2 chcr = new chooseCrim2(idcrim, id);
                        chcr.ShowDialog();

                        if (chcr.DialogResult != DialogResult.OK)
                        {
                            return;
                        }

                        string role = chcr.role;
                        string result = chcr.result;

                        DBFunc.UpdInsDel("UPDATE CaseInfo SET CriminalStatus = @role, StatusResultCase = @res WHERE IDCase = @case AND IDCriminal = @id", new SqlParameter("@id", idcrim), new SqlParameter("@case", id), new SqlParameter("@role", role), new SqlParameter("@res", result));

                    }

                    DBFunc.UpdInsDel("UPDATE CrimeCase SET StatusResult = @status, CaseClosing = @cc WHERE IDCase = @case", new SqlParameter("@case", id), new SqlParameter("@status", statusCase), new SqlParameter("@cc", DateTime.Today));

                    caseClosing.Checked = true;
                    caseClosing.Value = DateTime.Today;
                }
                else
                {
                    DBFunc.UpdInsDel("UPDATE CrimeCase SET StatusResult = @status, CaseClosing = @cc WHERE IDCase = @case", new SqlParameter("@case", id), new SqlParameter("@status", statusCase), new SqlParameter("@cc", DBNull.Value));
                    caseClosing.Checked = false;
                }
                LoadCriminals();
                LoadArticles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void delcriminal_Click(object sender, EventArgs e)
        {
            if (criminalsincase.CurrentRow == null) return;
            try
            {
                int idcrim = Convert.ToInt32(criminalsincase.CurrentRow.Cells["IDCriminal"].Value);

                if (MessageBox.Show("Remove this criminal from the case?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }

                DBFunc.UpdInsDel("DELETE FROM Punishment WHERE IDCriminal = @id AND IDCase = @case", new SqlParameter("@id", idcrim), new SqlParameter("@case", id));
                DBFunc.UpdInsDel("DELETE FROM CaseInfo WHERE IDCriminal = @id AND IDCase = @case", new SqlParameter("@id", idcrim), new SqlParameter("@case", id));

                LoadCriminals();
                LoadArticles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addcriminal_Click(object sender, EventArgs e)
        {
            try
            {

                chooseCrim2 chcr = new chooseCrim2(0);

                chcr.ShowDialog();

                if (chcr.DialogResult == DialogResult.OK)
                {
                    int idcrim = chcr.id;
                    string role = chcr.role;
                    string result = chcr.result;
                    if (!OtherFunc.FindCrims(id,idcrim))
                    {
                        MessageBox.Show("This criminal is already in the selected case");
                        return;
                    }

                    DBFunc.UpdInsDel("INSERT INTO CaseInfo (IDCase, IDCriminal, CriminalStatus, StatusResultCase) VALUES (@id, @idcrim, @role, @res)", new SqlParameter("@idcrim", idcrim), new SqlParameter("@id", id), new SqlParameter("@role", role), new SqlParameter("@res", result));
                    LoadCriminals();
                    LoadArticles();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addArt_Click(object sender, EventArgs e)
        {
            if (criminalsincase.CurrentRow == null)
            {
                MessageBox.Show("Select a criminal");
                return;
            }
            if (artsCb.SelectedValue == null) return;

            try
            {
                int idcrim = Convert.ToInt32(criminalsincase.CurrentRow.Cells["IDCriminal"].Value);
                int idart = Convert.ToInt32(artsCb.SelectedValue);

                var exists = DBFunc.Select("SELECT 1 FROM Punishment WHERE IDCase = @case AND IDCriminal = @crim AND IDArticle = @art", new SqlParameter("@case", id), new SqlParameter("@crim", idcrim), new SqlParameter("@art", idart));

                if (exists.Rows.Count > 0)
                {
                    MessageBox.Show("This article is already assigned to this criminal in the case");
                    return;
                }

                DBFunc.UpdInsDel("INSERT INTO Punishment (IDCase, IDCriminal, IDArticle) VALUES (@case, @crim, @art)", new SqlParameter("@case", id), new SqlParameter("@crim", idcrim), new SqlParameter("@art", idart));

                LoadArticles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void delArt_Click(object sender, EventArgs e)
        {
            try
            {
                if (criminalsincase.CurrentRow == null || articles.CurrentRow == null) return;

                int idcrim = Convert.ToInt32(criminalsincase.CurrentRow.Cells["IDCriminal"].Value);
                int idart = Convert.ToInt32(articles.CurrentRow.Cells["IDArticle"].Value);

                if (MessageBox.Show("Remove this article from the case?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }

                DBFunc.UpdInsDel("DELETE FROM Punishment WHERE IDCase = @case AND IDCriminal = @crim AND IDArticle = @art", new SqlParameter("@case", id), new SqlParameter("@crim", idcrim), new SqlParameter("@art", idart));

                LoadArticles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void criminStChange_Click(object sender, EventArgs e)
        {
            if (criminalsincase.CurrentRow == null) return;

            try
            {
                int idcrim = Convert.ToInt32(criminalsincase.CurrentRow.Cells["IDCriminal"].Value);

                chooseCrim2 chcr = new chooseCrim2(idcrim, id);

                chcr.ShowDialog();

                if (chcr.DialogResult == DialogResult.OK)
                {
                    string role = chcr.role;
                    string result = chcr.result;

                    DBFunc.UpdInsDel("UPDATE CaseInfo SET CriminalStatus = @role, StatusResultCase = @res WHERE IDCase = @case AND IDCriminal = @id", new SqlParameter("@id", idcrim), new SqlParameter("@case", id), new SqlParameter("@role", role), new SqlParameter("@res", result));
                    LoadCriminals();
                    LoadArticles();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void criminalsincase_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void articles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void artsCb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void caseOpen_ValueChanged(object sender, EventArgs e)
        {

        }
        private void casestatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void caseform_Load(object sender, EventArgs e)
        {

        }
        private void logoBox_Click(object sender, EventArgs e)
        {

        }
        private void crimecity_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
        private void caseClosing_ValueChanged(object sender, EventArgs e)
        {

        }
        private void nameCase_TextChanged(object sender, EventArgs e)
        {

        }

        private void criminalsincase_SelectionChanged(object sender, EventArgs e)
        {
            LoadArticles();
        }
    }
}
