using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaRemake
{
    public partial class Form1 : Form
    {
        private Erros erros;
        public Form1()
        {
            InitializeComponent();
            erros = new Erros(); // Cria control
            erros.Dock = DockStyle.Fill; // Define como o controle será encaixado no controle pai
            tbpErro.Controls.Add(erros); // Adiciona o controle erro no painel

            VoltarTelaPrincipal();
        }

        private void VoltarTelaPrincipal()
        {
            erros.Voltar += () =>
            {
                tbControl.SelectTab(tbpPrincipal);
            };
        }

        private void btnErro_Click(object sender, EventArgs e)
        {
            tbControl.SelectTab(tbpErro);
        }
    }
}
