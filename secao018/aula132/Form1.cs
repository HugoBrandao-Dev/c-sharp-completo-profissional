using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aula132
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExecutable_Click(object sender, EventArgs e)
        {

            txtPath.Text = Application.ExecutablePath;

        }

        private void btnStartup_Click(object sender, EventArgs e)
        {

            txtPath.Text = Application.StartupPath;

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {

            Application.Restart();

        }

        private void btnSair_Click(object sender, EventArgs e)
        {

            Application.Exit();

        }
    }
}
