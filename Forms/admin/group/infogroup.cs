using Interpol.Classes;
using Interpol.Forms.admin.criminal;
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
    public partial class infogroup : Form
    {
        public enum CardMode
        { View, Edit, Add };

        CardMode mode;
        int id;

        public infogroup(CardMode mode, int id)
        {
            InitializeComponent();
            
            Theme.Apply(this);

            this.mode = mode;
            this.id = id;

            if (mode == CardMode.View)
            {

                Text = "Information";
                OtherFunc.SetEditable(this, mode != CardMode.View);
                this.Height = 407;
                this.cardPanel.Height = 344;
                LoadGroups();
            }
            else if (mode == CardMode.Edit)
            {

                Text = "Edit";
                OtherFunc.SetEditable(this, mode != CardMode.View);
                this.Height = 489;
                this.cardPanel.Height = 426;
                changePer.Visible = true;
                saveButton.Visible = true;
                delete.Visible = true;
                addbutt.Visible = true;
                LoadGroups();
            }
            else
            {

                Text = "Add";
                OtherFunc.SetEditable(this, mode != CardMode.View);
                this.Height = 489;
                this.cardPanel.Height = 426;
                changePer.Visible = false;
                saveButton.Visible = false;
                delete.Visible = false;
                addbutt.Visible = false;
            }

        }

        void LoadGroups()
        {
            try
            {
                if (mode != CardMode.Add)
                {
                    var groupTable = DBFunc.Select(
                        "SELECT NameGroup FROM CriminalGroup WHERE IDGroup = @id",
                        new System.Data.SqlClient.SqlParameter("@id", id));

                    if (groupTable.Rows.Count > 0)
                    {
                        groupNameTb.Text = groupTable.Rows[0]["NameGroup"].ToString();
                    }
                }

                var t = DBFunc.Select(
                    "SELECT Criminal.IDCriminal, FirstNameCriminal, LastNameCriminal, gc.DateStart, gc.DateEnd " +
                    "FROM GroupingCriminals gc " +
                    "INNER JOIN Criminal ON Criminal.IDCriminal = gc.IDCriminal " +
                    "WHERE gc.IDGroup = @id",
                    new System.Data.SqlClient.SqlParameter("@id", id));

                dataGridView1.DataSource = t;
                dataGridView1.Columns["IDCriminal"].Visible = false;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void changePer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null) return;

                int idcrim = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IDCriminal"].Value);
                groups groupform = new groups(groups.CardMode.Edit, idcrim);
                groupform.ShowDialog();

                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void addbutt_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime today = DateTime.Today;
                chooseCrim chcr = new chooseCrim(0);
                chcr.ShowDialog();

                if (chcr.DialogResult == DialogResult.OK)
                {
                    int idcrim = chcr.id;
                    if (!OtherFunc.FindGroups(id, idcrim))
                    {
                        MessageBox.Show("This criminal is already in the selected group");
                        return;
                    }
                    DBFunc.UpdInsDel("INSERT INTO GroupingCriminals (IDCriminal, IDGroup, DateStart) VALUES (@idcrim, @id, @date)", new System.Data.SqlClient.SqlParameter("@idcrim", idcrim), new System.Data.SqlClient.SqlParameter("@id", id), new System.Data.SqlClient.SqlParameter("@date", today));
                }
                else
                {
                    return;
                }

                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            try
            {
                string groupName = groupNameTb.Text.Trim();
                if (string.IsNullOrEmpty(groupName))
                {
                    MessageBox.Show("Enter group name");
                    return;
                }

                if (mode == CardMode.Edit)
                {
                    var exists = DBFunc.Select("SELECT IDGroup FROM CriminalGroup WHERE NameGroup = @name AND IDGroup <> @id",
                    new System.Data.SqlClient.SqlParameter("@name", groupName),
                    new System.Data.SqlClient.SqlParameter("@id", id));

                    if (exists.Rows.Count > 0)
                    {
                        MessageBox.Show("Group with this name already exists");
                        return;
                    }

                    DBFunc.UpdInsDel(
                        "UPDATE CriminalGroup SET NameGroup = @name WHERE IDGroup = @id",
                        new System.Data.SqlClient.SqlParameter("@name", groupName),
                        new System.Data.SqlClient.SqlParameter("@id", id));

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else if (mode == CardMode.Add)
                {
                    var exists = DBFunc.Select("SELECT IDGroup FROM CriminalGroup WHERE NameGroup = @name",
                    new System.Data.SqlClient.SqlParameter("@name", groupName));

                    if (exists.Rows.Count > 0)
                    {
                        MessageBox.Show("Group with this name already exists");
                        return;
                    }
                    DBFunc.UpdInsDel("INSERT INTO CriminalGroup (NameGroup) VALUES (@name)", new System.Data.SqlClient.SqlParameter("@name", groupName));

                    DataTable res = DBFunc.Select("SELECT MAX(IDGroup) FROM CriminalGroup");
                    id = Convert.ToInt32(res.Rows[0][0]);

                    this.Hide();
                    using (infogroup groupform = new infogroup(infogroup.CardMode.Edit, id))
                    {
                        groupform.ShowDialog();
                    }
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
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

                int idcrim = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IDCriminal"].Value);

                if (MessageBox.Show("Remove this criminal from the group?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }

                DBFunc.UpdInsDel("DELETE FROM GroupingCriminals WHERE IDGroup = @idgr AND IDCriminal = @id",
                    new System.Data.SqlClient.SqlParameter("@idgr", id),
                    new System.Data.SqlClient.SqlParameter("@id", idcrim));

                LoadGroups();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void groupNameTb_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
