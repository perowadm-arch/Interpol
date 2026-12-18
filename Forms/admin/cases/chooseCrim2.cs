using Interpol.Classes;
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

namespace Interpol.Forms.admin.group
{
    public partial class chooseCrim2 : Form
    {
        public int id;
        public string role;
        public string result;

        public chooseCrim2(int id, int idcase = 0)
        {
            InitializeComponent();

            Theme.Apply(this);
            this.id = id;

            string queryGetCrim = "SELECT IDCriminal, FirstNameCriminal, LastNameCriminal FROM Criminal ";

            if (id != 0)
            {
                queryGetCrim += "WHERE IDCriminal = @id";
            }

            try
            {
                chcrimdb.DataSource = DBFunc.Select(queryGetCrim, new SqlParameter("@id", id));

                chcrimdb.Columns["IDCriminal"].Visible = false;
                criminalsRole.Items.AddRange(new object[] { "Suspect", "Accomplice", "Organizer" });
                ctatusresCase.Items.AddRange(new object[] { "Released", "Imprisoned", "Pending" });

                if (id != 0 && idcase != 0)
                {
                    var t = DBFunc.Select("SELECT CriminalStatus, StatusResultCase FROM CaseInfo WHERE IDCriminal = @crim AND IDCase = @case",
                    new SqlParameter("@crim", id),
                    new SqlParameter("@case", idcase));

                    if (t.Rows.Count > 0)
                    {
                        criminalsRole.SelectedItem = t.Rows[0]["CriminalStatus"].ToString().Trim();
                        ctatusresCase.SelectedItem = t.Rows[0]["StatusResultCase"].ToString().Trim();
                    }
                }
            }
            catch(Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private void chcrimdb_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void choose_Click(object sender, EventArgs e)
        {
            if (chcrimdb.CurrentRow == null) return;
            if (criminalsRole.SelectedItem == null || ctatusresCase.SelectedItem == null)
            {
                MessageBox.Show("Choose role and status");
                return;
            }
            role = criminalsRole.SelectedItem.ToString();
            result = ctatusresCase.SelectedItem.ToString();
            id = Convert.ToInt32(chcrimdb.CurrentRow.Cells["IDCriminal"].Value);
            DialogResult = DialogResult.OK;
        }

        private void criminalsRole_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ctatusresCase_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
