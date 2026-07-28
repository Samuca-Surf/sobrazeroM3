using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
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
        private int totalDoacoes;
        private decimal totalQuantidade;
        private int totalBeneficiarios;
        private int totalOngs;
        private void PrincipalForm_Load(object sender, EventArgs e)
        {
            Usuario usuario = SobraZeroM3Entities.GetInstance().Usuario.FirstOrDefault(u => u.id_usuario == _id_usuario);

            lblNomeUsuario.Text = usuario.nome;

            totalDoacoes = SobraZeroM3Entities.GetInstance().Doacao.Where(d => d.id_usuario == _id_usuario && (d.status == "Confirmada" || d.status == "Distribuída")).Count();

            lblTotalRes.Text = Convert.ToString(totalDoacoes);

            totalQuantidade = SobraZeroM3Entities.GetInstance().ItemDoacao
                .Where(i => ((i.Doacao.status == "Confirmada" || i.Doacao.status == "Distribuída")
                    && i.Doacao.id_usuario == _id_usuario) && i.unidade == "kg")
                .Sum(i => i.quantidade);
            lblKgRes.Text = $"{totalQuantidade:F2}";


            totalBeneficiarios = SobraZeroM3Entities.GetInstance().Distribuicao
                .Select(d => d.id_beneficiario).Distinct().Count();
            lblBeneficiadosRes.Text = totalBeneficiarios.ToString();

            totalOngs = SobraZeroM3Entities.GetInstance().ONG
                .Where(o => o.Doacao.Any(
                    d => (d.status == "Confirmada" || d.status == "Distribuída") && d.id_usuario == _id_usuario
                ))
                .Count();
            lblOngsAtivasRes.Text = totalOngs.ToString();

            //gráficos...
            #region grafico
            chartDoacaoMes.Series.Clear();

            Series series = new Series("Doações");
            series.ChartType = SeriesChartType.Column;

            chartDoacaoMes.Series.Add(series);

            var doaceosMes = SobraZeroM3Entities.GetInstance().Doacao
                .Where(d => d.id_usuario == _id_usuario
                    && (d.status == "Confirmada" || d.status == "Distribuída")
                ).GroupBy(d => d.data_doacao.Month)
                .Select(g => new
                {
                    Mes = g.Key,
                    Total = g.Count()
                }).ToList();

            string[] todosMes =
            {
                "Janeiro", "Fevereiro", "Março",
                "Abril", "Maio", "Junho",
                "Julho", "Agosto", "Setembro",
                "Outubro", "Novembro", "Dezembro"
            };

            for (int i = 0; i < todosMes.Length; i++)
            {
                int mes = i + 1;

                var doacao = doaceosMes.FirstOrDefault(d => d.Mes == mes);

                int total = 0;

                if (doacao != null)
                {
                    total = doacao.Total;
                }

                chartDoacaoMes.Series[0]
                    .Points.AddXY(todosMes[i], total);

            }
            #endregion
            //grafico pizza
            #region grafico de pizza
            CarregarGraficoPizza();
            #endregion

            #region dgv1
            CarregarTopRestaurantes();
            #endregion
            #region dgv2
            CarregarTopOngs();
            #endregion



        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form tela = new LoginForm();
            tela.Show();
            this.Close();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarPorData();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {

        }

        DateTime dataInicial = DateTime.Now.AddYears(-1);
        DateTime dataFinal = DateTime.Now;
        private void FiltrarPorData()
        {
            DateTime dataIinicial = dtpDe.Value;
            DateTime dataFinal = dtpDe.Value;

            totalDoacoes = SobraZeroM3Entities.GetInstance().Doacao
                .Where(d => d.id_usuario == _id_usuario
                && (d.status == "Confirmada" || d.status == "Distribuída")
                && d.data_doacao >= dataIinicial
                && d.data_doacao <= dataFinal
                ).Count();
            lblTotalRes.Text = totalDoacoes.ToString();

            totalQuantidade = SobraZeroM3Entities.GetInstance().ItemDoacao
                .Where(i => ((i.Doacao.status == "Confirmada" || i.Doacao.status == "Distribuída")
                    && i.Doacao.id_usuario == _id_usuario) && i.unidade == "kg"
                    && i.data_validade >= dataIinicial && i.data_validade <= dataFinal
                )
                .Sum(i => i.quantidade);
            lblKgRes.Text = $"{totalQuantidade:F2}";

            totalBeneficiarios = SobraZeroM3Entities.GetInstance().Distribuicao
                .Where(d => d.data_distribuicao >= dataIinicial && d.data_distribuicao <= dataFinal)
                .Select(d => d.id_beneficiario).Distinct().Count();
            lblBeneficiadosRes.Text = totalBeneficiarios.ToString();

            totalOngs = SobraZeroM3Entities.GetInstance().ONG
                .Where(o => o.Doacao.Any(
                    d => (d.status == "Confirmada" || d.status == "Distribuída")
                    && d.id_usuario == _id_usuario
                    && d.data_doacao >= dataIinicial && d.data_doacao <= dataFinal
                ))
                .Count();
            lblOngsAtivasRes.Text = totalOngs.ToString();
        }

        private void CarregarTopRestaurantes()
        {

            /*
             Ranking de restaurantes
            Posição: Lado esquerdo da seção de rankings Título: "Top 5 — Restaurantes que Mais Doaram"

            Dados:
            Lista os 5 restaurantes com maior volume total doado (soma de quantidade em ItemDoacao, considerando unidade = 'kg') dentro do período filtrado
            Colunas: Posição (1º ao 5º), Nome do Restaurante, Total Doado (kg), Quantidade de Doações
            Ordenação: Decrescente por total doado em kg
             */
            var item = SobraZeroM3Entities.GetInstance().ItemDoacao
                .Where(i => i.unidade == "kg"
                    && i.Doacao.data_doacao >= dataInicial
                    && i.Doacao.data_doacao <= dataFinal
                );

            var ranking = item
                .GroupBy(i => i.Doacao.Restaurante)
                .Select(g => new
                {
                    Restaurante = g.Key.nome,
                    TotalDoado = g.Sum(i => i.quantidade),
                    QuantidadeDoacooes = g.Select(x => x.Doacao.id_doacao)
                    .Distinct().Count()
                })
                .OrderByDescending(x => x.TotalDoado)
                .Take(5)
                .ToList();

            var tabela = ranking.Select((r, index) => new
            {
                Posicao = $"{index + 1}º",
                NomeRestaurante = r.Restaurante,
                TotalDoado = r.TotalDoado,
                QuantidadeDoacoes = r.QuantidadeDoacooes
            }).ToList();

            dgvRestaurantes.DataSource = tabela;
            dgvRestaurantes.Columns["Posicao"].HeaderText = "Posição";
            dgvRestaurantes.Columns["NomeRestaurante"].HeaderText = "Nome do Restaurante";
            dgvRestaurantes.Columns["TotalDoado"].HeaderText = "Total Doado (kg)";
            dgvRestaurantes.Columns["QuantidadeDoacoes"].HeaderText = "Quantidade de doações";
        }

        private void CarregarTopOngs()
        {
            /*
            Ranking de ONGs
           Posição: Lado direito da seção de rankings Título: "Top 5 — ONGs com Mais Beneficiários Atendidos"

           Dados:
           Lista as 5 ONGs com maior número de beneficiários distintos atendidos (tabela Distribuicao) dentro do período filtrado
           Colunas: Posição, Nome da ONG, Beneficiários Atendidos, Capacidade Diária
           A coluna Capacidade Diária deve exibir o valor do campo capacidade_diaria da tabela ONG
            */

            var distribuicao = SobraZeroM3Entities.GetInstance().Distribuicao
                .Where(d => d.data_distribuicao >= dataInicial
                && d.data_distribuicao <= dataFinal)
                .GroupBy(d => d.Doacao.ONG)
                .Select(g => new
                {
                    NomeOng = g.Key.nome,
                    BeneficiariosAtendidos = g.Select(d => d.Beneficiario.id_beneficiario)
                        .Distinct().Count(),
                    CapacidadeDiaria = g.Key.capacidade_diaria
                }).OrderByDescending(x => x.BeneficiariosAtendidos)
                .Take(5)
                .ToList();

            var tabela = distribuicao.Select((r, index) => new
            {
                Posicao = $"{index + 1}º",
                Nome = r.NomeOng,
                Beneficiarios = r.BeneficiariosAtendidos,
                CapacidadeDiaria = r.CapacidadeDiaria
            }).ToList();

            dgvOngs.DataSource = tabela;
            dgvOngs.Columns["Posicao"].HeaderText = "Posição";
            dgvOngs.Columns["Nome"].HeaderText = "ONG";
            dgvOngs.Columns["Beneficiarios"].HeaderText = "Beneficiários";
            dgvOngs.Columns["CapacidadeDiaria"].HeaderText = "Capacidade Diária";
        }

        private void CarregarGraficoPizza()
        {
            chartDistribuicaoCategoria.Series.Clear();
            chartDistribuicaoCategoria.Legends.Clear();
            chartDistribuicaoCategoria.ChartAreas.Clear();

            chartDistribuicaoCategoria.ChartAreas.Add(new ChartArea());

            Legend legenda = new Legend();
            legenda.Docking = Docking.Right;
            chartDistribuicaoCategoria.Legends.Add(legenda);

            Series series = new Series();
            series.ChartType = SeriesChartType.Pie;
            series.IsValueShownAsLabel = true;

            chartDistribuicaoCategoria.Series.Add(series);

            //Buscar Dados
            var categoria = SobraZeroM3Entities.GetInstance().ItemDoacao
                .Where(i =>
                    i.Doacao.id_usuario == _id_usuario
                    && (i.Doacao.status == "Confirmada" || i.Doacao.status == "Distribuida")
                    && i.unidade == "kg"
                ).GroupBy(i => i.Categoria.nome)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Quantidade = g.Sum(x => x.quantidade)
                }).ToList();

            decimal total = categoria.Sum(x => x.Quantidade);

            //Agrupar menor de 2%
            var dadosGraficos = new List<(string Categoria, decimal Quantidade)>();

            decimal outros = 0;

            foreach (var item in categoria)
            {
                decimal percentual = (item.Quantidade / total) * 100;

                if (percentual < 2)
                {
                    outros += item.Quantidade;
                }
                else
                {
                    dadosGraficos.Add((item.Categoria, item.Quantidade));
                }
            }

            if (outros > 0)
            {
                dadosGraficos.Add(("Outros", outros));
            }

            //criar fatias
            foreach (var item in dadosGraficos)
            {
                decimal percentual = (item.Quantidade / total) * 100;

                int ponto = series.Points.AddXY(item.Categoria, item.Quantidade);

                series.Points[ponto].Label = $"{percentual:F1}%";

                series.Points[ponto].LegendText = $"{item.Categoria} ({percentual:F1}%)";
            }

            series["PieLabelStyle"] = "Outside";
            series["PieLineColor"] = "Black";

            chartDistribuicaoCategoria.Legends[0].Alignment = StringAlignment.Near;

            /*// Criar legenda
            Legend legenda = new Legend();//
            legenda.Docking = Docking.Right;
            chartDistribuicaoCategoria.Legends.Add(legenda);


            // Criar série pizza
            Series pizza = new Series("Categorias");
            pizza.ChartType = SeriesChartType.Pie;
            pizza.IsValueShownAsLabel = true;

            chartDistribuicaoCategoria.Series.Add(pizza);


            // Buscar dados
            var categorias = SobraZeroM3Entities.GetInstance().ItemDoacao
                .Where(i =>
                    i.Doacao.id_usuario == _id_usuario &&
                    (i.Doacao.status == "Confirmada" ||
                     i.Doacao.status == "Distribuída") &&
                    i.unidade == "kg"
                )
                .GroupBy(i => i.Alimento.Categoria.nome)
                .Select(g => new
                {
                    Categoria = g.Key,
                    Quantidade = g.Sum(x => x.quantidade)
                })
                .ToList();


            // Total geral
            decimal total = categorias.Sum(x => x.Quantidade);


            // Agrupar menores que 2%
            var dadosGrafico = new List<(string Categoria, decimal Quantidade)>();

            decimal outros = 0;

            foreach (var item in categorias)
            {
                decimal percentual = (item.Quantidade / total) * 100;

                if (percentual < 2)
                {
                    outros += item.Quantidade;
                }
                else
                {
                    dadosGrafico.Add((item.Categoria, item.Quantidade));
                }
            }


            // Adicionar Outros
            if (outros > 0)
            {
                dadosGrafico.Add(("Outros", outros));
            }


            // Criar fatias
            foreach (var item in dadosGrafico)
            {
                decimal percentual = (item.Quantidade / total) * 100;

                int ponto = pizza.Points.AddXY(
                    item.Categoria,
                    item.Quantidade
                );


                // Texto da fatia
                pizza.Points[ponto].Label =
                    $"{percentual:F1}%";


                // Texto da legenda
                pizza.Points[ponto].LegendText =
                    $"{item.Categoria} ({percentual:F1}%)";
            }


            // Configurações visuais
            pizza["PieLabelStyle"] = "Outside";
            pizza["PieLineColor"] = "Black";

            chartDistribuicaoCategoria.Legends[0].Alignment =
                StringAlignment.Near;


            #endregion*/
        }

        private void lblDoacoes_Click(object sender, EventArgs e)
        {
            Form tela = new DoacoesForm(_id_usuario);
            tela.Show();
            this.Close();
        }

        private void lblDistribuicoes_Click(object sender, EventArgs e)
        {
            Form tela = new DistribuicoesForm();
            tela.Show();
            this.Close();
        }
    }
}
