using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SobraZeroDashboard.Banco;

namespace SobraZeroDashboard
{
    public partial class PrincipalForm : Form
    {
        private int _id_usuario;

        public PrincipalForm(int id_usuario)
        {
            InitializeComponent();
            _id_usuario = id_usuario;
        }

        private void PrincipalForm_Load(object sender, EventArgs e)
        {
            Usuario usuario = SobraZeroM3Entities.GetInstance().Usuario.FirstOrDefault(u => u.id_usuario == _id_usuario);

            lblNomeUsuario.Text = usuario.nome;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form tela = new LoginForm();
            tela.Show();
            this.Close();
        }
    }
}
