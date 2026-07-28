namespace SobraZeroDashboard
{
    partial class PrincipalForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea9 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend9 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea10 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend10 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series10 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblNomeUsuario = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblDistribuicoes = new System.Windows.Forms.Label();
            this.lblDoacoes = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.dgvOngs = new System.Windows.Forms.DataGridView();
            this.dgvRestaurantes = new System.Windows.Forms.DataGridView();
            this.chartDistribuicaoCategoria = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDoacaoMes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelOng = new System.Windows.Forms.Panel();
            this.lblOngsAtivasRes = new System.Windows.Forms.Label();
            this.lblOngs = new System.Windows.Forms.Label();
            this.panelBeneficiados = new System.Windows.Forms.Panel();
            this.lblBeneficiadosRes = new System.Windows.Forms.Label();
            this.lblBeneficiados = new System.Windows.Forms.Label();
            this.panelKg = new System.Windows.Forms.Panel();
            this.lblKgRes = new System.Windows.Forms.Label();
            this.lblKg = new System.Windows.Forms.Label();
            this.panelTotal = new System.Windows.Forms.Panel();
            this.lblTotalRes = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.lblAte = new System.Windows.Forms.Label();
            this.lblDe = new System.Windows.Forms.Label();
            this.dtpAte = new System.Windows.Forms.DateTimePicker();
            this.dtpDe = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOngs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRestaurantes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDistribuicaoCategoria)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoacaoMes)).BeginInit();
            this.panelOng.SuspendLayout();
            this.panelBeneficiados.SuspendLayout();
            this.panelKg.SuspendLayout();
            this.panelTotal.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(147, 76);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lblNomeUsuario
            // 
            this.lblNomeUsuario.AutoSize = true;
            this.lblNomeUsuario.Location = new System.Drawing.Point(729, 11);
            this.lblNomeUsuario.Name = "lblNomeUsuario";
            this.lblNomeUsuario.Size = new System.Drawing.Size(44, 16);
            this.lblNomeUsuario.TabIndex = 1;
            this.lblNomeUsuario.Text = "label1";
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(853, 8);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(75, 23);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Sair";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblDistribuicoes);
            this.panel1.Controls.Add(this.lblDoacoes);
            this.panel1.Controls.Add(this.lblDashboard);
            this.panel1.Location = new System.Drawing.Point(0, 103);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(147, 451);
            this.panel1.TabIndex = 3;
            // 
            // lblDistribuicoes
            // 
            this.lblDistribuicoes.AutoSize = true;
            this.lblDistribuicoes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDistribuicoes.Location = new System.Drawing.Point(22, 208);
            this.lblDistribuicoes.Name = "lblDistribuicoes";
            this.lblDistribuicoes.Size = new System.Drawing.Size(108, 20);
            this.lblDistribuicoes.TabIndex = 6;
            this.lblDistribuicoes.Text = "Distribuições";
            this.lblDistribuicoes.Click += new System.EventHandler(this.lblDistribuicoes_Click);
            // 
            // lblDoacoes
            // 
            this.lblDoacoes.AutoSize = true;
            this.lblDoacoes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoacoes.Location = new System.Drawing.Point(54, 117);
            this.lblDoacoes.Name = "lblDoacoes";
            this.lblDoacoes.Size = new System.Drawing.Size(76, 20);
            this.lblDoacoes.TabIndex = 5;
            this.lblDoacoes.Text = "Doações";
            this.lblDoacoes.Click += new System.EventHandler(this.lblDoacoes_Click);
            // 
            // lblDashboard
            // 
            this.lblDashboard.AutoSize = true;
            this.lblDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboard.Location = new System.Drawing.Point(39, 38);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(91, 20);
            this.lblDashboard.TabIndex = 4;
            this.lblDashboard.Text = "Dashboard";
            // 
            // dgvOngs
            // 
            this.dgvOngs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOngs.Location = new System.Drawing.Point(647, 418);
            this.dgvOngs.Name = "dgvOngs";
            this.dgvOngs.RowHeadersWidth = 51;
            this.dgvOngs.RowTemplate.Height = 24;
            this.dgvOngs.Size = new System.Drawing.Size(472, 230);
            this.dgvOngs.TabIndex = 27;
            // 
            // dgvRestaurantes
            // 
            this.dgvRestaurantes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRestaurantes.Location = new System.Drawing.Point(153, 418);
            this.dgvRestaurantes.Name = "dgvRestaurantes";
            this.dgvRestaurantes.RowHeadersWidth = 51;
            this.dgvRestaurantes.RowTemplate.Height = 24;
            this.dgvRestaurantes.Size = new System.Drawing.Size(473, 230);
            this.dgvRestaurantes.TabIndex = 26;
            // 
            // chartDistribuicaoCategoria
            // 
            chartArea9.Name = "ChartArea1";
            this.chartDistribuicaoCategoria.ChartAreas.Add(chartArea9);
            legend9.Name = "Legend1";
            this.chartDistribuicaoCategoria.Legends.Add(legend9);
            this.chartDistribuicaoCategoria.Location = new System.Drawing.Point(669, 213);
            this.chartDistribuicaoCategoria.Name = "chartDistribuicaoCategoria";
            series9.ChartArea = "ChartArea1";
            series9.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series9.Legend = "Legend1";
            series9.Name = "Series1";
            this.chartDistribuicaoCategoria.Series.Add(series9);
            this.chartDistribuicaoCategoria.Size = new System.Drawing.Size(378, 199);
            this.chartDistribuicaoCategoria.TabIndex = 25;
            this.chartDistribuicaoCategoria.Text = "chart1";
            // 
            // chartDoacaoMes
            // 
            chartArea10.Name = "ChartArea1";
            this.chartDoacaoMes.ChartAreas.Add(chartArea10);
            legend10.Name = "Legend1";
            this.chartDoacaoMes.Legends.Add(legend10);
            this.chartDoacaoMes.Location = new System.Drawing.Point(192, 213);
            this.chartDoacaoMes.Name = "chartDoacaoMes";
            series10.ChartArea = "ChartArea1";
            series10.Legend = "Legend1";
            series10.Name = "Series1";
            this.chartDoacaoMes.Series.Add(series10);
            this.chartDoacaoMes.Size = new System.Drawing.Size(419, 199);
            this.chartDoacaoMes.TabIndex = 24;
            this.chartDoacaoMes.Text = "chart1";
            // 
            // panelOng
            // 
            this.panelOng.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelOng.Controls.Add(this.lblOngsAtivasRes);
            this.panelOng.Controls.Add(this.lblOngs);
            this.panelOng.Location = new System.Drawing.Point(861, 93);
            this.panelOng.Name = "panelOng";
            this.panelOng.Size = new System.Drawing.Size(153, 97);
            this.panelOng.TabIndex = 23;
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
            // panelBeneficiados
            // 
            this.panelBeneficiados.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelBeneficiados.Controls.Add(this.lblBeneficiadosRes);
            this.panelBeneficiados.Controls.Add(this.lblBeneficiados);
            this.panelBeneficiados.Location = new System.Drawing.Point(647, 93);
            this.panelBeneficiados.Name = "panelBeneficiados";
            this.panelBeneficiados.Size = new System.Drawing.Size(153, 97);
            this.panelBeneficiados.TabIndex = 22;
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
            // panelKg
            // 
            this.panelKg.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelKg.Controls.Add(this.lblKgRes);
            this.panelKg.Controls.Add(this.lblKg);
            this.panelKg.Location = new System.Drawing.Point(410, 93);
            this.panelKg.Name = "panelKg";
            this.panelKg.Size = new System.Drawing.Size(153, 97);
            this.panelKg.TabIndex = 21;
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
            // panelTotal
            // 
            this.panelTotal.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelTotal.Controls.Add(this.lblTotalRes);
            this.panelTotal.Controls.Add(this.lblTotal);
            this.panelTotal.Location = new System.Drawing.Point(192, 93);
            this.panelTotal.Name = "panelTotal";
            this.panelTotal.Size = new System.Drawing.Size(153, 97);
            this.panelTotal.TabIndex = 20;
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
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(808, 44);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpar.TabIndex = 19;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(703, 44);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrar.TabIndex = 18;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // lblAte
            // 
            this.lblAte.AutoSize = true;
            this.lblAte.Location = new System.Drawing.Point(398, 50);
            this.lblAte.Name = "lblAte";
            this.lblAte.Size = new System.Drawing.Size(27, 16);
            this.lblAte.TabIndex = 17;
            this.lblAte.Text = "Até";
            // 
            // lblDe
            // 
            this.lblDe.AutoSize = true;
            this.lblDe.Location = new System.Drawing.Point(164, 50);
            this.lblDe.Name = "lblDe";
            this.lblDe.Size = new System.Drawing.Size(25, 16);
            this.lblDe.TabIndex = 16;
            this.lblDe.Text = "De";
            // 
            // dtpAte
            // 
            this.dtpAte.Location = new System.Drawing.Point(426, 45);
            this.dtpAte.Name = "dtpAte";
            this.dtpAte.Size = new System.Drawing.Size(200, 22);
            this.dtpAte.TabIndex = 15;
            // 
            // dtpDe
            // 
            this.dtpDe.Location = new System.Drawing.Point(192, 45);
            this.dtpDe.Name = "dtpDe";
            this.dtpDe.Size = new System.Drawing.Size(195, 22);
            this.dtpDe.TabIndex = 14;
            // 
            // PrincipalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1124, 660);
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
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblNomeUsuario);
            this.Controls.Add(this.pictureBox1);
            this.Name = "PrincipalForm";
            this.Text = "Tela Principal";
            this.Load += new System.EventHandler(this.PrincipalForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOngs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRestaurantes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDistribuicaoCategoria)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoacaoMes)).EndInit();
            this.panelOng.ResumeLayout(false);
            this.panelOng.PerformLayout();
            this.panelBeneficiados.ResumeLayout(false);
            this.panelBeneficiados.PerformLayout();
            this.panelKg.ResumeLayout(false);
            this.panelKg.PerformLayout();
            this.panelTotal.ResumeLayout(false);
            this.panelTotal.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblNomeUsuario;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblDistribuicoes;
        private System.Windows.Forms.Label lblDoacoes;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.DataGridView dgvOngs;
        private System.Windows.Forms.DataGridView dgvRestaurantes;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDistribuicaoCategoria;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoacaoMes;
        private System.Windows.Forms.Panel panelOng;
        private System.Windows.Forms.Label lblOngsAtivasRes;
        private System.Windows.Forms.Label lblOngs;
        private System.Windows.Forms.Panel panelBeneficiados;
        private System.Windows.Forms.Label lblBeneficiadosRes;
        private System.Windows.Forms.Label lblBeneficiados;
        private System.Windows.Forms.Panel panelKg;
        private System.Windows.Forms.Label lblKgRes;
        private System.Windows.Forms.Label lblKg;
        private System.Windows.Forms.Panel panelTotal;
        private System.Windows.Forms.Label lblTotalRes;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Label lblAte;
        private System.Windows.Forms.Label lblDe;
        private System.Windows.Forms.DateTimePicker dtpAte;
        private System.Windows.Forms.DateTimePicker dtpDe;
    }
}