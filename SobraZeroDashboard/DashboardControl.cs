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
using System.Windows.Media.TextFormatting;
using SobraZeroDashboard.Banco;

namespace SobraZeroDashboard
{
    public partial class DashboardControl : UserControl
    {
        private int _id_usuario;

        public DashboardControl(int id_usuario)
        {
            InitializeComponent();
            _id_usuario = id_usuario;
        }
        private int totalDoacoes;
        private decimal totalQuantidade;
        private int totalBeneficiarios;
        private int totalOngs;
        
        private void DashboardControl_Load(object sender, EventArgs e)
        {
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

            for(int i=0; i < todosMes.Length; i++)
            {
                int mes = i + 1;

                var doacao = doaceosMes.FirstOrDefault(d => d.Mes == mes);

                int total = 0;

                if(doacao != null)
                {
                    total = doacao.Total;
                }

                chartDoacaoMes.Series[0]
                    .Points.AddXY(todosMes[i], total);

            }
            #endregion
            //grafico pizza
            #region grafico de pizza
            chartDistribuicaoCategoria.Series.Clear();



            /*
                Tipo: Gráfico de pizza (pie chart) Posição: Lado direito da seção de gráficos
                Dados:
                Cada fatia representa uma Categoria de alimento
                O valor de cada fatia é a soma de quantidade dos itens (ItemDoacao) vinculados a doações com status = 'Confirmada' ou status = 'Distribuída', dentro do período filtrado
                Categorias com participação inferior a 2% do total devem ser agrupadas em uma fatia única chamada "Outros"
                A legenda deve ser exibida ao lado do gráfico com o nome da categoria e o percentual correspondente
             
             */
            #endregion

            #region dgv1
            CarregarTopRestaurantes();
            #endregion
            #region dgv2
            /*
             Ranking de ONGs
            Posição: Lado direito da seção de rankings Título: "Top 5 — ONGs com Mais Beneficiários Atendidos"

            Dados:
            Lista as 5 ONGs com maior número de beneficiários distintos atendidos (tabela Distribuicao) dentro do período filtrado
            Colunas: Posição, Nome da ONG, Beneficiários Atendidos, Capacidade Diária
            A coluna Capacidade Diária deve exibir o valor do campo capacidade_diaria da tabela ONG
             */
            #endregion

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
                .Where(d=> d.data_distribuicao >= dataIinicial && d.data_distribuicao <= dataFinal)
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
            var ranking = SobraZeroM3Entities.GetInstance().ItemDoacao
                .Where(i => i.unidade == "kg"
                    && i.Doacao.data_doacao >= dataInicial
                    && i.Doacao.data_doacao <= dataFinal
                ).GroupBy(i => i.Doacao.Restaurante)
                .Select(g => new
                {
                    Restaurante = g.Key.nome,
                    TotalDoado = g.Sum(i => i.quantidade),
                    QuantidadeDoacooes = g.Select(x => x.Doacao.id_doacao).Distinct().Count()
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

            dtgRestaurantes.DataSource = tabela;
            dtgRestaurantes.Columns["Posicao"].HeaderText = "Posição";
            dtgRestaurantes.Columns["NomeRestaurante"].HeaderText = "Nome do Restaurante";
            dtgRestaurantes.Columns["TotalDoado"].HeaderText = "Total Doado (kg)";
            dtgRestaurantes.Columns["QuantidadeDoacoes"].HeaderText = "Quantidade de doações";
        }

    }
}
