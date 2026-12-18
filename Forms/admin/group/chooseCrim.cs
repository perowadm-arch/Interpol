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

namespace Interpol.Forms.admin.group
{
    public partial class chooseCrim : Form
    {
        public int id;

        public chooseCrim(int id)
        {
            InitializeComponent();

            Theme.Apply(this);
            this.id = id;

            try
            {
                var t = DBFunc.Select("SELECT IDCriminal, FirstNameCriminal, LastNameCriminal FROM Criminal");
                chcrimdb.DataSource = t;
                chcrimdb.Columns["IDCriminal"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chcrimdb_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void choose_Click(object sender, EventArgs e)
        {
            if (chcrimdb.CurrentRow == null) return;

            id = Convert.ToInt32(chcrimdb.CurrentRow.Cells["IDCriminal"].Value);
            DialogResult = DialogResult.OK;
        }
    }
}
