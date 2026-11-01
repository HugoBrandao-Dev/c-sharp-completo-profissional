using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aula125
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMSB_Click(object sender, EventArgs e)
        {

            txtResult.Text = "";
            MessageBox.Show("Apenas uma mensagem.");

        }

        private void btnMSBTitulo_Click(object sender, EventArgs e)
        {

            txtResult.Text = "";
            MessageBox.Show("Mensagem com título", "Com título");

        }

        private void btnMSBTituloPlusPlus_Click(object sender, EventArgs e)
        {

            DialogResult res = MessageBox.Show("Mensagem com título", "Com título", MessageBoxButtons.OKCancel);

            if (res == DialogResult.OK)
            {

                txtResult.Text = "Clicou em OK";

            } 
            else if (res == DialogResult.Cancel)
            {

                txtResult.Text = "Clicou em Cancelar";

            }

        }

        private void btnYesNo_Click(object sender, EventArgs e)
        {

            DialogResult res = MessageBox.Show("Corpo da mensagem!", "Título da mensagem!", MessageBoxButtons.YesNo);

            if (res == DialogResult.Yes)
            {

                txtResult.Text = "Clicou em YES";

            } 
            else if (res == DialogResult.No)
            {

                txtResult.Text = "Clicou em NO";

            }

        }

        private void btnIcon_Click(object sender, EventArgs e)
        {

            // Icones do tipo Error emitem um som de erro também!!
            MessageBox.Show("Mensagem", "Título", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        }

        private void btnFocus_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Mensagem AQUI!", // Corpo
                "Título aqui", // Título
                MessageBoxButtons.YesNo, // Tipo
                MessageBoxIcon.Information, // Ícone
                MessageBoxDefaultButton.Button2 // Foco
            );
        }
    }
}
