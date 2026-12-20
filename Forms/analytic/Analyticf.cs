using Interpol.Classes;
using Interpol.Forms.admin;
using Interpol.Forms.admin.cases;
using Interpol.Forms.admin.group;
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
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Interpol.Forms
{
    public partial class Analyticf : Form
    {
        DBConnection database = new DBConnection();
        string currentView = "";
        string statsView = "cases";

        public Analyticf()
        {
            InitializeComponent();
            Theme.Apply(this);
            this.Width = 950;
        }

        void LoadCriminals(string search = "")
        {
            //string queryGetCrim = "SELECT Criminal.IDCriminal, PhotoLink, FirstNameCriminal AS [First name], MiddleNameCriminal AS [Middle name], LastNameCriminal AS [Last name], NicknameCriminal AS [Nickname], CASE WHEN COUNT(NameCase)=1 THEN NameCase WHEN COUNT(NameCase)>1 THEN CONCAT('Number of cases: ', COUNT(NameCase)) END AS [Case], isArchived AS Archive, DeathDate AS [Date of death], Features FROM Criminal LEFT JOIN CaseInfo ON Criminal.IDCriminal = CaseInfo.IDCriminal LEFT JOIN CrimeCase ON CaseInfo.IDCase = CrimeCase.IDCase LEFT JOIN City bc ON Criminal.IDBirthCity = bc.IDCity LEFT JOIN City rc ON Criminal.IDLastResidenceCity = rc.IDCity";

            string queryGetCrim = "WITH cases AS (SELECT CaseInfo.IDCriminal, CASE WHEN COUNT(CrimeCase.NameCase)=1 THEN MAX(CrimeCase.NameCase) WHEN COUNT(CrimeCase.NameCase)>1 THEN CONCAT('Cases: ', COUNT(CrimeCase.NameCase)) END AS [Case] FROM CaseInfo INNER JOIN CrimeCase ON CaseInfo.IDCase = CrimeCase.IDCase GROUP BY CaseInfo.IDCriminal) " +
                "SELECT Criminal.IDCriminal, PhotoLink, FirstNameCriminal AS [First name], MiddleNameCriminal AS [Middle name], LastNameCriminal AS [Last name], NicknameCriminal AS [Nickname], cases.[Case], isArchived AS Archive, DeathDate AS [Date of death], Features FROM Criminal LEFT JOIN cases ON Criminal.IDCriminal = cases.IDCriminal LEFT JOIN City bc ON Criminal.IDBirthCity = bc.IDCity LEFT JOIN City rc ON Criminal.IDLastResidenceCity = rc.IDCity";

            if (!string.IsNullOrWhiteSpace(search))
            {
                queryGetCrim += @" WHERE FirstNameCriminal LIKE @search 
                       OR MiddleNameCriminal LIKE @search 
                       OR LastNameCriminal LIKE @search 
                       OR NicknameCriminal LIKE @search 
                       OR isArchived LIKE @search
                       OR Features LIKE @search
                       OR bc.NameCity LIKE @search
                       OR rc.NameCity LIKE @search
                       OR EXISTS (SELECT 1 FROM CaseInfo ci INNER JOIN CrimeCase cc2 ON ci.IDCase = cc2.IDCase WHERE ci.IDCriminal = Criminal.IDCriminal AND cc2.NameCase LIKE @search)
                       OR EXISTS (SELECT 1 FROM CriminalProfBelonging pb INNER JOIN CriminalProf p ON pb.IDProf = p.IDProf WHERE pb.IDCriminal = Criminal.IDCriminal AND p.NameProf LIKE @search)
                       OR EXISTS (SELECT 1 FROM Nationality n INNER JOIN Country co ON n.IDCountry = co.IDCountry WHERE n.IDCriminal = Criminal.IDCriminal AND co.NameCountry LIKE @search)
                       OR EXISTS (SELECT 1 FROM GroupingCriminals gc INNER JOIN CriminalGroup g ON gc.IDGroup = g.IDGroup WHERE gc.IDCriminal = Criminal.IDCriminal AND g.NameGroup LIKE @search)";
            }

            Table.DataSource = DBFunc.Select(queryGetCrim, new SqlParameter("@search", "%" + search + "%"));

            Table.Columns["IDCriminal"].Visible = false;
            Table.Columns["PhotoLink"].Visible = false;
            Table.Columns["Features"].Visible = false;
            Table.Visible = true;


        }

        void LoadGroups(string search = "")
        {
            string queryGetGroups = "SELECT CriminalGroup.IDGroup, NameGroup AS [Criminal group's name], COUNT(GroupingCriminals.IDGroup) AS [Members] FROM CriminalGroup LEFT JOIN GroupingCriminals ON CriminalGroup.IDGroup = GroupingCriminals.IDGroup";

            if (!string.IsNullOrWhiteSpace(search))
            {
                queryGetGroups += " WHERE NameGroup LIKE @search";

            }
            queryGetGroups += " GROUP BY CriminalGroup.IDGroup, NameGroup";
            Table.DataSource = DBFunc.Select(queryGetGroups, new SqlParameter("@search", "%" + search + "%"));

            Table.Columns["IDGroup"].Visible = false;
            Table.Visible = true;
        }

        void LoadCases(string search = "")
        {
            //string queryGetCases = "SELECT CrimeCase.IDCase, NameCase, CaseOpening, CaseClosing, StatusResult, NameCity, COUNT(IDCriminal) FROM CrimeCase INNER JOIN CaseInfo ON CrimeCase.IDCase = CaseInfo.IDCase INNER JOIN CrimeScene ON CrimeCase.IDCase = CrimeScene.IDCase INNER JOIN City ON CrimeScene.IDCity = City.IDCity";

            string queryGetCases = "WITH cnt AS (SELECT IDCase, COUNT(IDCriminal) AS Criminals FROM CaseInfo GROUP BY IDCase)" +
                " SELECT CrimeCase.IDCase, NameCase AS [Case name], CaseOpening AS [Case opening date], CaseClosing AS [Case closing date], StatusResult AS [Case current status], cnt.Criminals AS [Participants] FROM CrimeCase LEFT JOIN cnt ON CrimeCase.IDCase = cnt.IDCase";

            if (!string.IsNullOrWhiteSpace(search))
            {
                queryGetCases += " WHERE NameCase LIKE @search OR StatusResult LIKE @search " +
                        "OR EXISTS (SELECT 1 FROM Article INNER JOIN Punishment ON Article.IDArticle = Punishment.IDArticle WHERE Punishment.IDCase = CrimeCase.IDCase AND NameArticle LIKE @search) " +
                        "OR EXISTS (SELECT 1 FROM City INNER JOIN CrimeScene ON City.IDCity = CrimeScene.IDCity WHERE CrimeScene.IDCase = CrimeCase.IDCase AND NameCity LIKE @search)";

            }

            Table.DataSource = DBFunc.Select(queryGetCases, new SqlParameter("@search", "%" + search + "%"));
            Table.Columns["IDCase"].Visible = false;
            Table.Visible = true;
        }

        void LoadCasesStats()
        {
            try
            {
                Table.Visible = false;
                moreButton.Visible = false;
                chart1.Series[0].Points.Clear();
                chart1.Series[0].ChartType = SeriesChartType.Column;
                chart1.ChartAreas[0].AxisY.Interval = 1;

                DataTable t = DBFunc.Select("SELECT YEAR(CaseOpening) AS Y, MONTH(CaseOpening) AS M, COUNT(IDCase) FROM CrimeCase WHERE CaseOpening BETWEEN @from AND @to GROUP BY YEAR(CaseOpening), MONTH(CaseOpening) ORDER BY Y, M", new SqlParameter("@from", from.Value.Date), new SqlParameter("@to", to.Value.Date));

                noData.Visible = (t.Rows.Count == 0);

                foreach (DataRow row in t.Rows)
                {
                    string month = row["M"].ToString();

                    if (Convert.ToInt32(row["M"]) < 10)
                    {
                        month = "0" + month;
                    }

                    chart1.Series[0].Points.AddXY(month + "." + row["Y"], Convert.ToInt32(row[2]));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void LoadArtsStats()
        {
            try
            {
                Table.Visible = false;
                moreButton.Visible = false;
                chart1.Series[0].Points.Clear();
                chart1.Series[0].ChartType = SeriesChartType.Pie;

                DataTable t = DBFunc.Select("SELECT NameArticle, COUNT(Article.IDArticle) FROM Article INNER JOIN Punishment ON Article.IDArticle = Punishment.IDArticle INNER JOIN CrimeCase ON Punishment.IDCase = CrimeCase.IDCase WHERE CaseOpening BETWEEN @from AND @to GROUP BY NameArticle", new SqlParameter("@from", from.Value.Date), new SqlParameter("@to", to.Value.Date));

                noData.Visible = (t.Rows.Count == 0);

                foreach (DataRow row in t.Rows)
                {
                    chart1.Series[0].Points.AddXY(row["NameArticle"].ToString(), Convert.ToInt32(row[1]));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                LoadCriminals();
                moreButton.Visible = true;
                diagPanel.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            currentView = "criminals";


            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            currentView = "cases";

            try
            {
                LoadCases();

                moreButton.Visible = true;
                diagPanel.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            

        }

        private void Table_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Table_SelectionChanged(object sender, EventArgs e)
        {
            try
            {

                if (currentView == "criminals")
                {
                    if (Table.CurrentRow == null) return;

                    string PhotoLink = Convert.ToString(Table.CurrentRow.Cells["PhotoLink"].Value).Trim();
                    OtherFunc.LoadPhoto(pictureBox1, PhotoLink);
                    this.Width = 1090;
                    pictureBox1.Visible = true;
                    diagPanel.Visible = false;
                }
                else
                {
                    pictureBox1.Visible = false;
                    this.Width = 950;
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
                    case "criminals":
                        int idcrim = Convert.ToInt32(Table.CurrentRow.Cells["IDCriminal"].Value);
                        infocriminal criminalcard = new infocriminal(infocriminal.CardMode.View, idcrim);
                        criminalcard.ShowDialog();
                        break;
                    case "cases":
                        int idcase = Convert.ToInt32(Table.CurrentRow.Cells["IDCase"].Value);
                        caseform csform = new caseform(caseform.CardMode.View, idcase);
                        csform.ShowDialog();
                        LoadCases();
                        break;
                    case "groups":
                        int idgroup = Convert.ToInt32(Table.CurrentRow.Cells["IDGroup"].Value);
                        infogroup groupform = new infogroup(infogroup.CardMode.View, idgroup);
                        groupform.ShowDialog();
                        LoadGroups();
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

            try
            {
                LoadGroups();
                moreButton.Visible = true;
                diagPanel.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
        }

        private void clear_Click(object sender, EventArgs e)
        {
            SearchBar.Clear();
        }

        private void SearchBar_TextChanged(object sender, EventArgs e)
        {
            string text = SearchBar.Text.Trim();

            try
            {
                switch (currentView)
                {

                    case "criminals":
                        LoadCriminals(text);
                        break;
                    case "cases":
                        LoadCases(text);
                        break;
                    case "groups":
                        LoadGroups(text);
                        break;
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void statisticsButt_Click(object sender, EventArgs e)
        {
            currentView = "statistics";
            statsView = "cases";
            button1.Text = "TO ARTICLE STATS >";
            try
            {

                    LoadCasesStats();
                diagPanel.Visible = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void diagPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void from_ValueChanged(object sender, EventArgs e)
        {
            if (statsView == "cases")
            {
                LoadCasesStats();
            }
            else
            {
                LoadArtsStats();
            }
        }

        private void to_ValueChanged(object sender, EventArgs e)
        {
            if (statsView == "cases")
            {
                LoadCasesStats();
            }
            else
            {
                LoadArtsStats();
            }
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (statsView == "cases")
                {
                    statsView = "articles";
                    button1.Text = "< BACK";
                    LoadArtsStats();
                    diagPanel.Visible = true;
                }
                else
                {
                    statsView = "cases";
                    button1.Text = "TO ARTICLE STATS >";
                    LoadCasesStats();
                    diagPanel.Visible = true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
