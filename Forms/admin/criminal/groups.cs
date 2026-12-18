using Interpol.Classes;
using Interpol.Forms.admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interpol.Forms.admin.criminal
{
    public partial class groups : Form
    {
        public enum CardMode
        { View, Edit, Add };

        CardMode mode;
        int id;

        public groups(CardMode mode, int id)
        {
            InitializeComponent();
            Theme.Apply(this);
            this.mode = mode;
            this.id = id;

            NameGroup.DataSource = DBFunc.Select("SELECT IDGroup, NameGroup FROM CriminalGroup");
            NameGroup.DisplayMember = "NameGroup";
            NameGroup.ValueMember = "IDGroup";

            if (mode == CardMode.View)
            {
                LoadGroups();
                this.Height = 365;
                this.cardPanel.Height = 302;
                Text = "Information";
                delete.Visible = false;
                saveButton.Visible = false ;
                addbutt.Visible = false;
            }
            else if (mode == CardMode.Edit)
            {
                LoadGroups();
                this.Height = 477;
                this.cardPanel.Height = 414;
                Text = "Edit";
                saveButton.Visible = true;
                delete.Visible = true;
                addbutt.Visible = true;
                label1.Visible = true;
                label2.Visible = true;
                label3.Visible = true;
                NameGroup.Visible = true;
                fromDate.Visible = true;
                toDate.Visible = true;
                
            }
           
        }

        void LoadGroups()
        {
            try
            {
                dataGridView1.DataSource = DBFunc.Select("SELECT g.IDGroup, g.NameGroup AS [Group], gc.DateStart AS [From], gc.DateEnd AS [To] FROM GroupingCriminals gc INNER JOIN CriminalGroup g ON gc.IDGroup = g.IDGroup WHERE gc.IDCriminal = @id", new System.Data.SqlClient.SqlParameter("@id", id));
                dataGridView1.Columns["IDGroup"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (NameGroup.SelectedValue == null) return;
                int idgr = Convert.ToInt32(NameGroup.SelectedValue);
                if (OtherFunc.FindGroups(idgr, id))
                {
                    MessageBox.Show("This criminal is not in the selected group");
                    return;
                }
                if (toDate.Checked && fromDate.Value.Date > toDate.Value.Date)
                {
                    MessageBox.Show("Starting date cannot be later than ending date");
                    return;
                }

                object end = toDate.Checked ? (object)toDate.Value.Date : DBNull.Value;

                DBFunc.UpdInsDel("UPDATE GroupingCriminals SET DateStart = @start, DateEnd = @end WHERE IDGroup = @idgr AND IDCriminal = @id", new System.Data.SqlClient.SqlParameter("@idgr", NameGroup.SelectedValue), new System.Data.SqlClient.SqlParameter("@id", id), new System.Data.SqlClient.SqlParameter("@start", fromDate.Value.Date), new System.Data.SqlClient.SqlParameter("@end", end));

                LoadGroups();

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void NameGroup_TextChanged(object sender, EventArgs e)
        {

        }

        public void fromDate_ValueChanged(object sender, EventArgs e)
        {

        }

        public void toDate_ValueChanged(object sender, EventArgs e)
        {

        }

        public void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            if (row.Cells["IDGroup"].Value != null)
            {
                NameGroup.SelectedValue = row.Cells["IDGroup"].Value;
            }

            if (row.Cells["From"].Value != DBNull.Value)
            {
                fromDate.Value = Convert.ToDateTime(row.Cells["From"].Value).Date;
            }

            if (row.Cells["To"].Value != DBNull.Value)
            {
                toDate.Checked = true;
                toDate.Value = Convert.ToDateTime(row.Cells["To"].Value).Date;
            }
            else
            {
                toDate.Checked = false;
            }
        }

        private void addbutt_Click(object sender, EventArgs e)
        {
            try
            {
                if (NameGroup.SelectedValue == null) return;
                if (toDate.Checked && fromDate.Value.Date > toDate.Value.Date)
                {
                    MessageBox.Show("Starting date cannot be later than ending date");
                    return;
                }
                int idgr = Convert.ToInt32(NameGroup.SelectedValue);

                if (!OtherFunc.FindGroups(idgr, id))
                {
                    MessageBox.Show("This criminal is already in the selected group");
                    return;
                }
                object end = toDate.Checked ? (object)toDate.Value.Date : DBNull.Value;
                DBFunc.UpdInsDel("INSERT INTO GroupingCriminals (IDCriminal, IDGroup, DateStart, DateEnd) VALUES (@id, @idgr, @start, @end)",
        new System.Data.SqlClient.SqlParameter("@id", id),
        new System.Data.SqlClient.SqlParameter("@idgr", NameGroup.SelectedValue),
        new System.Data.SqlClient.SqlParameter("@start", fromDate.Value.Date),
        new System.Data.SqlClient.SqlParameter("@end", end));

                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null) return;

                int idgr = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IDGroup"].Value);

                if (MessageBox.Show("Remove this criminal from the group?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }

                DBFunc.UpdInsDel("DELETE FROM GroupingCriminals WHERE IDGroup = @idgr AND IDCriminal = @id",
                    new System.Data.SqlClient.SqlParameter("@idgr", idgr),
                    new System.Data.SqlClient.SqlParameter("@id", id));

                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
