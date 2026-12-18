using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interpol.Classes
{
    internal class DBFunc
    {
        static DBConnection database = new DBConnection();

        public static DataTable Select(string sql, params SqlParameter[] parameters)
        {

            database.openConn();

            var cmd = new SqlCommand(sql, database.getConn());
            cmd.Parameters.AddRange(parameters);

            var table = new DataTable();
            new SqlDataAdapter(cmd).Fill(table);
            database.closeConn();
            return table;

        }

        public static void UpdInsDel(string sql, params SqlParameter[] parameters)
        {
                database.openConn();

                var cmd = new SqlCommand(sql, database.getConn());
                cmd.Parameters.AddRange(parameters);

                cmd.ExecuteNonQuery();

                database.closeConn();
        }

    }

    internal class OtherFunc
    {
        public static bool CheckFilled(Control parent, params Control[] ignore)
        {
            foreach (Control c in parent.Controls)
            {
                if (ignore.Contains(c))
                {
                    continue;
                }

                if (c is System.Windows.Forms.TextBox txt)
                {
                    if (string.IsNullOrWhiteSpace(c.Text))
                    {
                        MessageBox.Show("Fill in all fields: " + c.Name);
                        return false;
                    }
                }
                else if (c is System.Windows.Forms.ComboBox cmb)
                {
                    if (cmb.SelectedIndex == -1)
                    {
                        MessageBox.Show("Fill in all fields: " + c.Name);
                        return false;
                    }
                }
                else if (c is CheckedListBox clb)
                {
                    if (clb.CheckedItems.Count == 0)
                    {
                        MessageBox.Show("Fill in all fields: " + c.Name);
                        return false;
                    }
                }

                if (c.HasChildren)
                {
                    if (!CheckFilled(c, ignore))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public static void SetEditable(Control parent, bool editable)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is System.Windows.Forms.TextBox txt)
                {
                    txt.ReadOnly = !editable;
                }
                else if (c is System.Windows.Forms.ComboBox || c is DateTimePicker)
                {
                    c.Enabled = editable;
                }
                else if (c is CheckedListBox clb)
                {
                    if (!editable)
                        clb.ItemCheck += (s, e) => e.NewValue = e.CurrentValue;
                }

                if (c.HasChildren)
                {
                    SetEditable(c, editable);
                }
            }
        }

        public static bool FindGroups(int idgr, int id)
        {

            var t = DBFunc.Select("SELECT COUNT(*) FROM GroupingCriminals WHERE IDGroup = @idgr AND IDCriminal = @id", new System.Data.SqlClient.SqlParameter("@idgr", idgr), new System.Data.SqlClient.SqlParameter("@id", id));

            if (Convert.ToInt32(t.Rows[0][0]) > 0)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        public static bool FindCrims(int idcs, int id)
        {

            var t = DBFunc.Select("SELECT COUNT(*) FROM CaseInfo WHERE IDCase = @idcs AND IDCriminal = @id", new System.Data.SqlClient.SqlParameter("@idcs", idcs), new System.Data.SqlClient.SqlParameter("@id", id));

            if (Convert.ToInt32(t.Rows[0][0]) > 0)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        public static void LoadPhoto(PictureBox pb, string fileName)
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "photos", fileName);

                if (string.IsNullOrEmpty(fileName) || !File.Exists(path))
                {
                    path = Path.Combine(Application.StartupPath, "photos", "no_photo.png");

                }

                using (var img = Image.FromFile(path))
                {
                    pb.Image?.Dispose();
                    pb.Image = new Bitmap(img);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static string SelectPhoto(PictureBox pb)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select PNG photo";
                ofd.Filter = "PNG Images (*.png)|*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string photosDir = Path.Combine(Application.StartupPath, "photos");
                    Directory.CreateDirectory(photosDir);

                    string newFileName = Guid.NewGuid().ToString("N").Substring(0, 12) + ".png";
                    string destPath = Path.Combine(photosDir, newFileName);

                    using (Image src = Image.FromFile(ofd.FileName))
                    {
                        
                        double targetRatio = (double)pb.Width / pb.Height;
                        double srcRatio = (double)src.Width / src.Height;

                        int cropW, cropH, cropX, cropY;

                        if (srcRatio > targetRatio)
                        {
                            
                            cropH = src.Height;
                            cropW = (int)(src.Height * targetRatio);
                            cropX = (src.Width - cropW) / 2;
                            cropY = 0;
                        }
                        else
                        {
                            
                            cropW = src.Width;
                            cropH = (int)(src.Width / targetRatio);
                            cropX = 0;
                            cropY = (src.Height - cropH) / 2;
                        }
                        int outW = 300;
                        int outH = (int)(300 / targetRatio);

                        using (Bitmap result = new Bitmap(outW, outH))
                        using (Graphics g = Graphics.FromImage(result))
                        {
                            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            g.DrawImage(src, new Rectangle(0, 0, outW, outH), new Rectangle(cropX, cropY, cropW, cropH), GraphicsUnit.Pixel);
                            result.Save(destPath, System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }

                    LoadPhoto(pb, newFileName);

                    return newFileName;
                }
            }

            return null;
        }

        public static void SaveList(string table, string ownerCol, int ownerId, string idCol, CheckedListBox list)
        {
            string ids = "";
            foreach (DataRowView item in list.CheckedItems)
            {
                ids += (ids == "" ? "" : ",") + item[idCol];
            }
            if (ids == "") { ids = "0"; }

            DBFunc.UpdInsDel("DELETE FROM " + table + " WHERE " + ownerCol + " = @owner AND " + idCol + " NOT IN (" + ids + ")",
                new SqlParameter("@owner", ownerId));

            foreach (DataRowView item in list.CheckedItems)
            {
                DBFunc.UpdInsDel("IF NOT EXISTS (SELECT 1 FROM " + table + " WHERE " + ownerCol + " = @owner AND " + idCol + " = @x) " +
                    "INSERT INTO " + table + " (" + ownerCol + ", " + idCol + ") VALUES (@owner, @x)",
                    new SqlParameter("@owner", ownerId),
                    new SqlParameter("@x", item[idCol]));
            }
        }


    }
}
