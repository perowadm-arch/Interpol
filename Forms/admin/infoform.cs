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

namespace Interpol.Forms.admin
{
    public partial class infoform : Form
    {
        public enum CardMode
        { View, Edit };

        CardMode mode;
        int id;

        public infoform(CardMode mode, int id)
        {
            InitializeComponent();
            Theme.Apply(this);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
