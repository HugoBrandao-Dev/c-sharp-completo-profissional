using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aula129
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {

            Random random = new Random();

            short alpha = (short)random.Next(256);
            short red = (short) random.Next(256);
            short green = (short)random.Next(256);
            short blue = (short)random.Next(256);

            picColor.BackColor = Color.FromArgb(alpha, red, green, blue);

        }

        private void btnTrocar_Click(object sender, EventArgs e)
        {

            byte alpha; // byte = 0 <-> 255
            byte red;
            byte green;
            byte blue;
            bool error = true;

            if (byte.TryParse(iptTransparencia.Text, out alpha))
            {

                if (byte.TryParse(iptVermelho.Text, out red))
                {

                    if (byte.TryParse(iptVerde.Text, out green))
                    {

                        if (byte.TryParse(iptAzul.Text, out blue))
                        {

                            error = false;
                            picColor.BackColor = Color.FromArgb(alpha, red, green, blue);

                            txtErro.Text = alpha < 10 ? "CUIDADO!! Transparência baixa." : "";

                        }

                    }
                }
            }

            if (error)
            {

                MessageBox.Show("O conjunto de valores é inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            Color corNome = Color.Purple;
            Color corKnown = Color.FromKnownColor(KnownColor.Pink);
            Color corNomeSistema = Color.FromName("DarkRed");

            txtViaNome.ForeColor = corNome;
            txtViaKnown.ForeColor = corKnown;
            txtViaNomeSistema.ForeColor = corNomeSistema;

        }
    }
}
