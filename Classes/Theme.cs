using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Interpol.Classes
{
    public static class Theme
    {

        public static readonly Color BlackDiamond = ColorTranslator.FromHtml("#1C2F48");
        public static readonly Color Odyssey = ColorTranslator.FromHtml("#24262E");
        public static readonly Color InputSurface = ColorTranslator.FromHtml("#567491");
        public static readonly Color PewterBlue = ColorTranslator.FromHtml("#D9E3E7");
        public static readonly Color MilkyQuartz = ColorTranslator.FromHtml("#F3EFE6");
        public static readonly Color Electrum = ColorTranslator.FromHtml("#B8C2CA");
        public static readonly Color CriolloCacao = ColorTranslator.FromHtml("#567491");
        public static readonly Color CardColor = ColorTranslator.FromHtml("#26405F");


        public static readonly Font FontHeader = new Font("Bahnschrift SemiBold", 13F);
        public static readonly Font FontButton = new Font("Bahnschrift SemiBold", 10.5F);
        public static readonly Font FontRegular = new Font("Bahnschrift Light", 10.5F);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static void Apply(Form form)
        {

            int darkMode = 1;
            DwmSetWindowAttribute(form.Handle, 20, ref darkMode, sizeof(int));

            form.BackColor = BlackDiamond;
            form.ForeColor = MilkyQuartz;
            form.Font = new Font("Segoe UI", 10F);
            form.StartPosition = FormStartPosition.CenterScreen;

            ApplyToControls(form.Controls);

            var card = form.Controls.Find("cardPanel", true).OfType<Panel>().FirstOrDefault();
            var card2 = form.Controls.Find("diagPanel", true).OfType<Panel>().FirstOrDefault();
            if (card != null)
            {
                StyleCard(card);

            }
            if (card2 != null)
            {
                StyleCard(card2);

            }

            var logo = form.Controls.Find("logoBox", true).OfType<PictureBox>().FirstOrDefault();
            if (logo != null)
            {
                SetLogo(logo);
            }

            form.ShowIcon = false;
            if (form.Text != null) form.Text = "INTERPOL";
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Button btn)
                {
                    StyleButton(btn);
                }
                else if (c is TextBox txt)
                {
                    txt.BackColor = InputSurface;
                    txt.ForeColor = MilkyQuartz;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = new Font("Segoe UI", 10.5F);
                }
                else if (c is ComboBox cmb)
                {
                    cmb.BackColor = InputSurface;
                    cmb.ForeColor = MilkyQuartz;
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                    cmb.DrawMode = DrawMode.OwnerDrawFixed;
                    cmb.DrawItem += Combo_DrawItem;
                }
                else if (c is Label lbl)
                {

                    lbl.ForeColor = lbl.Font.Size >= 13 ? MilkyQuartz : PewterBlue;
                    lbl.Font = lbl.Font.Size >= 13 ? FontHeader : FontRegular;
                }
                else if (c is DataGridView dgv)
                {
                    StyleGrid(dgv);
                }
                else if (c is Panel pnl)
                {
                    if (pnl.BackColor == SystemColors.Control)
                        pnl.BackColor = Odyssey;
                }
                else if (c is PictureBox pic)
                {
                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                    pic.BackColor = Color.Transparent;
                }
                else if (c is DateTimePicker dtp)
                {
                    dtp.BackColor = InputSurface;
                    dtp.ForeColor = MilkyQuartz;
                    
                }
                else if (c is CheckedListBox clb)
                {
                    clb.BackColor = InputSurface;
                    clb.ForeColor = MilkyQuartz;
                    
                }
                else if (c is TabControl tabs)
                {
                    StyleTabs(tabs);
                }

                if (c.HasChildren)
                {
                    ApplyToControls(c.Controls);
                }
            }
        }

        private static void Combo_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var cmb = (ComboBox)sender;

            Color backColor = InputSurface;
            Color textColor = MilkyQuartz;

            bool hovered = (e.State & DrawItemState.Selected) != 0
                        && (e.State & DrawItemState.ComboBoxEdit) == 0;

            if (hovered)
            {
                backColor = Electrum;
                textColor = BlackDiamond;
            }

            using (var back = new SolidBrush(backColor))
                e.Graphics.FillRectangle(back, e.Bounds);

            TextRenderer.DrawText(e.Graphics, cmb.GetItemText(cmb.Items[e.Index]), e.Font,
                e.Bounds, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        private static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = FontButton;
            btn.Cursor = Cursors.Hand;

            string text = btn.Text.ToLower();
            if (text.Contains("del") || text.Contains("exit"))
            {
                btn.BackColor = CriolloCacao;
                btn.ForeColor = MilkyQuartz;
            }
            else
            {
                btn.BackColor = Electrum;
                btn.ForeColor = BlackDiamond;
            }
        }

        private static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Odyssey;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = InputSurface;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = InputSurface;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Electrum;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontButton;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 38;

            dgv.DefaultCellStyle.BackColor = Odyssey;
            dgv.DefaultCellStyle.ForeColor = MilkyQuartz;
            dgv.DefaultCellStyle.SelectionBackColor = Electrum;
            dgv.DefaultCellStyle.SelectionForeColor = BlackDiamond;
            dgv.RowTemplate.Height = 32;
        }

        public static void StyleCard(Panel card)
        {
            card.BackColor = CardColor;
            card.BorderStyle = BorderStyle.None;
            card.Padding = new Padding(20);
        }

        public static void SetLogo(PictureBox pb, string fileName = "logo.png")
        {
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.BackColor = Color.Transparent;

            string path = Path.Combine(Application.StartupPath, "Images", fileName);
            if (!File.Exists(path)) return; 

            using (var img = Image.FromFile(path))
            {
                pb.Image?.Dispose();
                pb.Image = new Bitmap(img); 
            }
        }

        private static void StyleTabs(TabControl tabs)
        {
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(120, 32);

            foreach (TabPage page in tabs.TabPages)
            {
                page.UseVisualStyleBackColor = false;
                page.BackColor = CardColor;
                page.ForeColor = MilkyQuartz;
            }

            tabs.DrawItem -= Tabs_DrawItem;
            tabs.DrawItem += Tabs_DrawItem;
        }

        private static void Tabs_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tabs = (TabControl)sender;
            bool selected = e.Index == tabs.SelectedIndex;

            Color back = selected ? Electrum : InputSurface;
            Color fore = selected ? BlackDiamond : MilkyQuartz;

            using (var brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, e.Bounds);

            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, FontButton,
                e.Bounds, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
