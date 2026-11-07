using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace aula134
{
    public partial class Form1 : Form
    {
        private delegate void AlterarControler(Control controle, string propriedade, object valor);
        Thread threadTarefa;

        public Form1()
        {
            InitializeComponent();

            threadTarefa = new Thread(new ThreadStart(Tarefa));
            threadTarefa.IsBackground = true;
        }

        private void btnPrinc_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Principal", "Tela", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

        }

        private void btnStart_Click(object sender, EventArgs e)
        {

            if (!threadTarefa.IsAlive)
            {

                threadTarefa.Start();

            }

        }

        private void Tarefa()
        {

            while (true)
            {

                DefinirValorPropriedade(txtContador, "Text", DateTime.Now.Second.ToString());

            }

        }

        // Precisa ter a mesma assinatura do delegate AlterarControler
        private void DefinirValorPropriedade(Control controle, string propriedade, object valor)
        {

            // Precisa ser atualizada através de um método Invoke?
            if (controle.InvokeRequired)
            {

                AlterarControler novoStatus = new AlterarControler(DefinirValorPropriedade);
                controle.Invoke(novoStatus, new object[] { controle, propriedade, valor });

            } else
            {

                Type t = controle.GetType();
                PropertyInfo[] props = t.GetProperties();

                foreach (PropertyInfo p in props)
                {

                    if (p.Name.ToUpper() == propriedade.ToUpper())
                    {

                        p.SetValue(controle, valor, null);

                    }

                }

            }

        }
    }
}
