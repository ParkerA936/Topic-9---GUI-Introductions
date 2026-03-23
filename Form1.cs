using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Topic_9___GUI_Introductions
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblInstuction.Text = "Thanks";
            imgCharacter.Visible = true;
        }

        private void imgCharacter_Click(object sender, EventArgs e)
        {
           
        }

        private void imgCharacter_MouseEnter(object sender, EventArgs e)
        {
 this.Close();
        }
    }
}
