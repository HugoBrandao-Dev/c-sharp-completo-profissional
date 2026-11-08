using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace aula135
{
    public partial class Form1 : Form
    {
        Thread threadContador;
        public Form1()
        {
            InitializeComponent();

            threadContador = new Thread(new ThreadStart(Tarefa));
            threadContador.IsBackground = true;
        }

        private void btnPrincipal_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Principal", "Thread", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void Tarefa()
        {

            while (true)
            {

                txtContador.Invoke(new Action(() => txtContador.Text = DateTime.Now.Second.ToString()));

            }

        }

        private void btnContar_Click(object sender, EventArgs e)
        {

            if (!threadContador.IsAlive)
            {

                threadContador.Start();

            }

        }
    }
}
