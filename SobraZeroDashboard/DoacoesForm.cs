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
    public partial class DoacoesForm : Form
    {
        private int _id_usuario;
        private Form tela;
        public DoacoesForm(int id_usuario)
        {
            InitializeComponent();
            _id_usuario = id_usuario;
        }

        private void lblDistribuicoes_Click(object sender, EventArgs e)
        {
            tela = new DistribuicoesForm();
            tela.Show();
            this.Close();
        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {
            tela = new PrincipalForm(_id_usuario);
            tela.Show();
            this.Close();
        }

        private void DoacoesForm_Load(object sender, EventArgs e)
        {
            Usuario usuario = SobraZeroM3Entities.GetInstance().Usuario.FirstOrDefault(u => u.id_usuario == _id_usuario);

            lblNomeUsuario.Text = usuario.nome;

            //DATA GRID VIEW
            var tabela = SobraZeroM3Entities.GetInstance().Doacao
                .Select(x => new
                {
                    Id = x.id_doacao,
                    Data = x.data_doacao,
                    Restaurante = x.Restaurante.nome,
                    ONG = x.ONG.nome,
                    Itens = x.ItemDoacao.Select(i => i.quantidade),
                    Total = x.ItemDoacao
                        .Where(i => i.unidade == "kg")
                        .Sum(i => (decimal?)i.quantidade) ?? 0,
                    Status = x.status,
                    RegistradoPor = x.Usuario.nome
                }).OrderByDescending(d => d.Data).ToList();
            dgvDoacoes.Columns.Clear();
            dgvDoacoes.DataSource = tabela;
            dgvDoacoes.Columns["RegistradoPor"].HeaderText = "Registrado Por";
            dgvDoacoes.Columns["Total"].HeaderText = "Total (kg)";


            //combo box
            var restaurantes = SobraZeroM3Entities.GetInstance().Restaurante
                .Select(r => r.nome).ToList();

            restaurantes.Insert(0, "Todos");

            cmbRestaurante.Items.Clear();
            cmbRestaurante.DataSource = restaurantes;
            
            cmbRestaurante.SelectedItem = "Todos";

            var ongs = SobraZeroM3Entities.GetInstance().ONG
                .Select(o => o.nome).ToList();

            ongs.Insert(0, "Todos");

            cmbOng.Items.Clear();
            cmbOng.DataSource = ongs;
            
            cmbOng.SelectedItem = "Todos";

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Todos");
            cmbStatus.Items.Add("Pendente");
            cmbStatus.Items.Add("Confirmada");
            cmbStatus.Items.Add("Cancelada");
            cmbStatus.Items.Add("Distribuída");
            cmbStatus.SelectedItem = "Todos";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            tela = new LoginForm();
            tela.Show();
            this.Close();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            DateTime dtInicial = dtpDe.Value;
            DateTime dtFinal = dtpAte.Value;
            string restaurante = cmbRestaurante.Text;
            string ong = cmbOng.Text;
            string status = cmbStatus.Text;

            var filtro = SobraZeroM3Entities.GetInstance().Doacao
                .Where(d => d.data_doacao >= dtInicial && d.data_doacao <= dtFinal
                && (restaurante == "Todos" || d.Restaurante.nome == restaurante)
                && (ong == "Todos" || d.ONG.nome == ong)
                && (status == "Todos" || d.status == status)
                ).Select(d => new
                {
                    Id = d.id_doacao,
                    Data = d.data_doacao,
                    Restaurante = d.Restaurante.nome,
                    ONG = d.ONG.nome,
                    Total = d.ItemDoacao
                        .Where(i => i.unidade == "kg")
                        .Sum(i => (decimal?)i.quantidade) ?? 0,
                    Status = d.status,
                    RegistradoPor = d.Usuario.nome
                }).OrderByDescending(d => d.Data).ToList();
            dgvDoacoes.Columns.Clear();
            dgvDoacoes.DataSource = filtro;
            dgvDoacoes.Columns["ONG"].HeaderText = "ONG Receptora";
            dgvDoacoes.Columns["RegistradoPor"].HeaderText = "Registrado Por";
        }

        private void btnLimparFiltros_Click(object sender, EventArgs e)
        {
            var tabela = SobraZeroM3Entities.GetInstance().Doacao.Select(d => new
            {
                Id = d.id_doacao,
                Data = d.data_doacao,
                Restaurante = d.Restaurante.nome,
                ONG = d.ONG.nome,
                Total = d.ItemDoacao.Where(i => i.unidade == "kg")
                    .Sum(i => (decimal?)i.quantidade) ?? 0,
                Status = d.status,
                RegistradoPor = d.Usuario.nome
            }).OrderByDescending(d => d.Data).ToList();
            dgvDoacoes.Columns.Clear();
            dgvDoacoes.DataSource = tabela;
            dgvDoacoes.Columns["ONG"].HeaderText = "ONG Receptora";
            dgvDoacoes.Columns["RegistradoPor"].HeaderText = "Registrado Por";
        }
    }
}
