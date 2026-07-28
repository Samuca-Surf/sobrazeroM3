namespace SobraZeroDashboard
{
    partial class DashboardControl
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dtpDe = new System.Windows.Forms.DateTimePicker();
            this.dtpAte = new System.Windows.Forms.DateTimePicker();
            this.lblDe = new System.Windows.Forms.Label();
            this.lblAte = new System.Windows.Forms.Label();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.panelTotal = new System.Windows.Forms.Panel();
            this.lblTotalRes = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.panelKg = new System.Windows.Forms.Panel();
            this.lblKgRes = new System.Windows.Forms.Label();
            this.lblKg = new System.Windows.Forms.Label();
            this.panelBeneficiados = new System.Windows.Forms.Panel();
            this.lblBeneficiadosRes = new System.Windows.Forms.Label();
            this.lblBeneficiados = new System.Windows.Forms.Label();
            this.panelOng = new System.Windows.Forms.Panel();
            this.lblOngsAtivasRes = new System.Windows.Forms.Label();
            this.lblOngs = new System.Windows.Forms.Label();
            this.chartDoacaoMes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDistribuicaoCategoria = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvRestaurantes = new System.Windows.Forms.DataGridView();
            this.dgvOngs = new System.Windows.Forms.DataGridView();
            this.panelTotal.SuspendLayout();
            this.panelKg.SuspendLayout();
            this.panelBeneficiados.SuspendLayout();
            this.panelOng.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoacaoMes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDistribuicaoCategoria)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRestaurantes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOngs)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpDe
            // 
            this.dtpDe.Location = new System.Drawing.Point(42, 11);
            this.dtpDe.Name = "dtpDe";
            this.dtpDe.Size = new System.Drawing.Size(195, 22);
            this.dtpDe.TabIndex = 0;
            // 
            // dtpAte
            // 
            this.dtpAte.Location = new System.Drawing.Point(276, 11);
            this.dtpAte.Name = "dtpAte";
            this.dtpAte.Size = new System.Drawing.Size(200, 22);
            this.dtpAte.TabIndex = 1;
            // 
            // lblDe
            // 
            this.lblDe.AutoSize = true;
            this.lblDe.Location = new System.Drawing.Point(14, 16);
            this.lblDe.Name = "lblDe";
            this.lblDe.Size = new System.Drawing.Size(25, 16);
            this.lblDe.TabIndex = 2;
            this.lblDe.Text = "De";
            // 
            // lblAte
            // 
            this.lblAte.AutoSize = true;
            this.lblAte.Location = new System.Drawing.Point(248, 16);
            this.lblAte.Name = "lblAte";
            this.lblAte.Size = new System.Drawing.Size(27, 16);
            this.lblAte.TabIndex = 3;
            this.lblAte.Text = "Até";
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(553, 10);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrar.TabIndex = 4;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(658, 10);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpar.TabIndex = 5;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // panelTotal
            // 
            this.panelTotal.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelTotal.Controls.Add(this.lblTotalRes);
            this.panelTotal.Controls.Add(this.lblTotal);
            this.panelTotal.Location = new System.Drawing.Point(42, 59);
            this.panelTotal.Name = "panelTotal";
            this.panelTotal.Size = new System.Drawing.Size(153, 97);
            this.panelTotal.TabIndex = 6;
            // 
            // lblTotalRes
            // 
            this.lblTotalRes.AutoSize = true;
            this.lblTotalRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRes.Location = new System.Drawing.Point(18, 45);
            this.lblTotalRes.Name = "lblTotalRes";
            this.lblTotalRes.Size = new System.Drawing.Size(0, 20);
            this.lblTotalRes.TabIndex = 1;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(26, 9);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(95, 16);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total doações";
            // 
            // panelKg
            // 
            this.panelKg.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelKg.Controls.Add(this.lblKgRes);
            this.panelKg.Controls.Add(this.lblKg);
            this.panelKg.Location = new System.Drawing.Point(260, 59);
            this.panelKg.Name = "panelKg";
            this.panelKg.Size = new System.Drawing.Size(153, 97);
            this.panelKg.TabIndex = 7;
            // 
            // lblKgRes
            // 
            this.lblKgRes.AutoSize = true;
            this.lblKgRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKgRes.Location = new System.Drawing.Point(18, 45);
            this.lblKgRes.Name = "lblKgRes";
            this.lblKgRes.Size = new System.Drawing.Size(0, 20);
            this.lblKgRes.TabIndex = 1;
            // 
            // lblKg
            // 
            this.lblKg.AutoSize = true;
            this.lblKg.Location = new System.Drawing.Point(26, 9);
            this.lblKg.Name = "lblKg";
            this.lblKg.Size = new System.Drawing.Size(73, 16);
            this.lblKg.TabIndex = 0;
            this.lblKg.Text = "Kg doados";
            // 
            // panelBeneficiados
            // 
            this.panelBeneficiados.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelBeneficiados.Controls.Add(this.lblBeneficiadosRes);
            this.panelBeneficiados.Controls.Add(this.lblBeneficiados);
            this.panelBeneficiados.Location = new System.Drawing.Point(497, 59);
            this.panelBeneficiados.Name = "panelBeneficiados";
            this.panelBeneficiados.Size = new System.Drawing.Size(153, 97);
            this.panelBeneficiados.TabIndex = 8;
            // 
            // lblBeneficiadosRes
            // 
            this.lblBeneficiadosRes.AutoSize = true;
            this.lblBeneficiadosRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBeneficiadosRes.Location = new System.Drawing.Point(18, 45);
            this.lblBeneficiadosRes.Name = "lblBeneficiadosRes";
            this.lblBeneficiadosRes.Size = new System.Drawing.Size(0, 20);
            this.lblBeneficiadosRes.TabIndex = 1;
            // 
            // lblBeneficiados
            // 
            this.lblBeneficiados.AutoSize = true;
            this.lblBeneficiados.Location = new System.Drawing.Point(26, 9);
            this.lblBeneficiados.Name = "lblBeneficiados";
            this.lblBeneficiados.Size = new System.Drawing.Size(86, 16);
            this.lblBeneficiados.TabIndex = 0;
            this.lblBeneficiados.Text = "Beneficiados";
            // 
            // panelOng
            // 
            this.panelOng.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelOng.Controls.Add(this.lblOngsAtivasRes);
            this.panelOng.Controls.Add(this.lblOngs);
            this.panelOng.Location = new System.Drawing.Point(711, 59);
            this.panelOng.Name = "panelOng";
            this.panelOng.Size = new System.Drawing.Size(153, 97);
            this.panelOng.TabIndex = 9;
            // 
            // lblOngsAtivasRes
            // 
            this.lblOngsAtivasRes.AutoSize = true;
            this.lblOngsAtivasRes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOngsAtivasRes.Location = new System.Drawing.Point(18, 45);
            this.lblOngsAtivasRes.Name = "lblOngsAtivasRes";
            this.lblOngsAtivasRes.Size = new System.Drawing.Size(0, 20);
            this.lblOngsAtivasRes.TabIndex = 1;
            // 
            // lblOngs
            // 
            this.lblOngs.AutoSize = true;
            this.lblOngs.Location = new System.Drawing.Point(26, 9);
            this.lblOngs.Name = "lblOngs";
            this.lblOngs.Size = new System.Drawing.Size(83, 16);
            this.lblOngs.TabIndex = 0;
            this.lblOngs.Text = "ONGs ativas";
            // 
            // chartDoacaoMes
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoacaoMes.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDoacaoMes.Legends.Add(legend1);
            this.chartDoacaoMes.Location = new System.Drawing.Point(42, 179);
            this.chartDoacaoMes.Name = "chartDoacaoMes";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDoacaoMes.Series.Add(series1);
            this.chartDoacaoMes.Size = new System.Drawing.Size(419, 199);
            this.chartDoacaoMes.TabIndex = 10;
            this.chartDoacaoMes.Text = "chart1";
            // 
            // chartDistribuicaoCategoria
            // 
            chartArea2.Name = "ChartArea1";
            this.chartDistribuicaoCategoria.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartDistribuicaoCategoria.Legends.Add(legend2);
            this.chartDistribuicaoCategoria.Location = new System.Drawing.Point(519, 179);
            this.chartDistribuicaoCategoria.Name = "chartDistribuicaoCategoria";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartDistribuicaoCategoria.Series.Add(series2);
            this.chartDistribuicaoCategoria.Size = new System.Drawing.Size(378, 199);
            this.chartDistribuicaoCategoria.TabIndex = 11;
            this.chartDistribuicaoCategoria.Text = "chart1";
            // 
            // dgvRestaurantes
            // 
            this.dgvRestaurantes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRestaurantes.Location = new System.Drawing.Point(3, 384);
            this.dgvRestaurantes.Name = "dgvRestaurantes";
            this.dgvRestaurantes.RowHeadersWidth = 51;
            this.dgvRestaurantes.RowTemplate.Height = 24;
            this.dgvRestaurantes.Size = new System.Drawing.Size(473, 230);
            this.dgvRestaurantes.TabIndex = 12;
            // 
            // dgvOngs
            // 
            this.dgvOngs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOngs.Location = new System.Drawing.Point(497, 384);
            this.dgvOngs.Name = "dgvOngs";
            this.dgvOngs.RowHeadersWidth = 51;
            this.dgvOngs.RowTemplate.Height = 24;
            this.dgvOngs.Size = new System.Drawing.Size(472, 230);
            this.dgvOngs.TabIndex = 13;
            // 
            // DashboardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvOngs);
            this.Controls.Add(this.dgvRestaurantes);
            this.Controls.Add(this.chartDistribuicaoCategoria);
            this.Controls.Add(this.chartDoacaoMes);
            this.Controls.Add(this.panelOng);
            this.Controls.Add(this.panelBeneficiados);
            this.Controls.Add(this.panelKg);
            this.Controls.Add(this.panelTotal);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.lblAte);
            this.Controls.Add(this.lblDe);
            this.Controls.Add(this.dtpAte);
            this.Controls.Add(this.dtpDe);
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(972, 617);
            this.Load += new System.EventHandler(this.DashboardControl_Load);
            this.panelTotal.ResumeLayout(false);
            this.panelTotal.PerformLayout();
            this.panelKg.ResumeLayout(false);
            this.panelKg.PerformLayout();
            this.panelBeneficiados.ResumeLayout(false);
            this.panelBeneficiados.PerformLayout();
            this.panelOng.ResumeLayout(false);
            this.panelOng.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoacaoMes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDistribuicaoCategoria)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRestaurantes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOngs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDe;
        private System.Windows.Forms.DateTimePicker dtpAte;
        private System.Windows.Forms.Label lblDe;
        private System.Windows.Forms.Label lblAte;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Panel panelTotal;
        private System.Windows.Forms.Label lblTotalRes;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel panelKg;
        private System.Windows.Forms.Label lblKgRes;
        private System.Windows.Forms.Label lblKg;
        private System.Windows.Forms.Panel panelBeneficiados;
        private System.Windows.Forms.Panel panelOng;
        private System.Windows.Forms.Label lblOngsAtivasRes;
        private System.Windows.Forms.Label lblOngs;
        private System.Windows.Forms.Label lblBeneficiadosRes;
        private System.Windows.Forms.Label lblBeneficiados;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoacaoMes;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDistribuicaoCategoria;
        private System.Windows.Forms.DataGridView dgvRestaurantes;
        private System.Windows.Forms.DataGridView dgvOngs;
    }
}
