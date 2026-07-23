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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Form tela;
            string email = txtEmail.Text;
            string senha = txtSenha.Text;

            Usuario usuario = SobraZeroM3Entities.GetInstance().Usuario.FirstOrDefault(
                u => u.email == email && u.senha == senha);
            if (usuario == null) 
            {
                MessageBox.Show("E-mail ou senha inválidos.", "Erro de Login");
                return;
            }

            usuario.ultimo_acesso = DateTime.Now;
            SobraZeroM3Entities.GetInstance().SaveChanges();

            //talvez usar user control
            tela = new PrincipalForm(usuario.id_usuario);
            this.Hide();
            tela.Show();
        }
    }
}
