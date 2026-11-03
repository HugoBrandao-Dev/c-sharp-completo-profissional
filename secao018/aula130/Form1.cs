using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aula130
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {

            string nome = iptNome.Text;

            if (!string.IsNullOrEmpty(nome)) {

                Font font1 = new Font("Segoe UI", 18, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Pixel);
                Font font2 = new Font(FontFamily.GenericMonospace, 18, FontStyle.Regular, GraphicsUnit.Pixel);

                txtResult.Font = font1;
                txtResult.Text = nome;

                txtResult2.Font = font2;
                txtResult2.Text = nome;

            } else
            {
                MessageBox.Show("Informe um nome.", "Campo ausênte", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}
