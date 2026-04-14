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
    public partial class TelaPrincipal : Form
    {
        private TelaErros _telaErros;

        public TelaPrincipal()
        {
            InitializeComponent();

            InicializarTelaErros();
            RegistrarEventos();
        }

        private void InicializarTelaErros()
        {
            _telaErros = new TelaErros(); // Cria control
            _telaErros.Dock = DockStyle.Fill; // Define como o controle será encaixado no controle pai
            tbpErro.Controls.Add(_telaErros); // Adiciona o controle erro no painel
        }

        private void RegistrarEventos()
        {
            _telaErros.Voltar += IrParaTelaPrincipal;
        }

        private void IrParaTelaPrincipal()
        {
            tbControl.SelectTab(tbpPrincipal);
        }


        private void btnErro_Click(object sender, EventArgs e)
        {
            tbControl.SelectTab(tbpErro);
        }
    }
}
