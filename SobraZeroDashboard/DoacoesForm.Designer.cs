namespace SobraZeroDashboard
{
    partial class DoacoesForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblDistribuicoes = new System.Windows.Forms.Label();
            this.lblDoacoes = new System.Windows.Forms.Label();
            this.lblDashboard = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dtpDe = new System.Windows.Forms.DateTimePicker();
            this.dtpAte = new System.Windows.Forms.DateTimePicker();
            this.cmbRestaurante = new System.Windows.Forms.ComboBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbOng = new System.Windows.Forms.ComboBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnLimparFiltros = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblNomeUsuario = new System.Windows.Forms.Label();
            this.lblDe = new System.Windows.Forms.Label();
            this.lblAte = new System.Windows.Forms.Label();
            this.lblRestaurante = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblOng = new System.Windows.Forms.Label();
            this.dgvDoacoes = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoacoes)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblDistribuicoes);
            this.panel1.Controls.Add(this.lblDoacoes);
            this.panel1.Controls.Add(this.lblDashboard);
            this.panel1.Location = new System.Drawing.Point(12, 108);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(147, 451);
            this.panel1.TabIndex = 5;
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
            this.lblDashboard.Click += new System.EventHandler(this.lblDashboard_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(147, 76);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // dtpDe
            // 
            this.dtpDe.Location = new System.Drawing.Point(238, 74);
            this.dtpDe.Name = "dtpDe";
            this.dtpDe.Size = new System.Drawing.Size(108, 22);
            this.dtpDe.TabIndex = 6;
            // 
            // dtpAte
            // 
            this.dtpAte.Location = new System.Drawing.Point(238, 133);
            this.dtpAte.Name = "dtpAte";
            this.dtpAte.Size = new System.Drawing.Size(108, 22);
            this.dtpAte.TabIndex = 7;
            // 
            // cmbRestaurante
            // 
            this.cmbRestaurante.FormattingEnabled = true;
            this.cmbRestaurante.Location = new System.Drawing.Point(412, 74);
            this.cmbRestaurante.Name = "cmbRestaurante";
            this.cmbRestaurante.Size = new System.Drawing.Size(121, 24);
            this.cmbRestaurante.TabIndex = 8;
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Location = new System.Drawing.Point(412, 131);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(121, 24);
            this.cmbStatus.TabIndex = 9;
            // 
            // cmbOng
            // 
            this.cmbOng.FormattingEnabled = true;
            this.cmbOng.Location = new System.Drawing.Point(577, 74);
            this.cmbOng.Name = "cmbOng";
            this.cmbOng.Size = new System.Drawing.Size(121, 24);
            this.cmbOng.TabIndex = 10;
            // 
            // btnFiltrar
            // 
            this.btnFiltrar.Location = new System.Drawing.Point(732, 74);
            this.btnFiltrar.Name = "btnFiltrar";
            this.btnFiltrar.Size = new System.Drawing.Size(75, 23);
            this.btnFiltrar.TabIndex = 11;
            this.btnFiltrar.Text = "Filtrar";
            this.btnFiltrar.UseVisualStyleBackColor = true;
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
            // 
            // btnLimparFiltros
            // 
            this.btnLimparFiltros.Location = new System.Drawing.Point(696, 131);
            this.btnLimparFiltros.Name = "btnLimparFiltros";
            this.btnLimparFiltros.Size = new System.Drawing.Size(111, 23);
            this.btnLimparFiltros.TabIndex = 12;
            this.btnLimparFiltros.Text = "Limpar Filtros";
            this.btnLimparFiltros.UseVisualStyleBackColor = true;
            this.btnLimparFiltros.Click += new System.EventHandler(this.btnLimparFiltros_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(717, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(88, 23);
            this.btnLogout.TabIndex = 13;
            this.btnLogout.Text = "Sair";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblNomeUsuario
            // 
            this.lblNomeUsuario.AutoSize = true;
            this.lblNomeUsuario.Location = new System.Drawing.Point(587, 15);
            this.lblNomeUsuario.Name = "lblNomeUsuario";
            this.lblNomeUsuario.Size = new System.Drawing.Size(110, 16);
            this.lblNomeUsuario.TabIndex = 14;
            this.lblNomeUsuario.Text = "Nome do usuario";
            // 
            // lblDe
            // 
            this.lblDe.AutoSize = true;
            this.lblDe.Location = new System.Drawing.Point(236, 58);
            this.lblDe.Name = "lblDe";
            this.lblDe.Size = new System.Drawing.Size(25, 16);
            this.lblDe.TabIndex = 15;
            this.lblDe.Text = "De";
            // 
            // lblAte
            // 
            this.lblAte.AutoSize = true;
            this.lblAte.Location = new System.Drawing.Point(236, 117);
            this.lblAte.Name = "lblAte";
            this.lblAte.Size = new System.Drawing.Size(27, 16);
            this.lblAte.TabIndex = 16;
            this.lblAte.Text = "Até";
            // 
            // lblRestaurante
            // 
            this.lblRestaurante.AutoSize = true;
            this.lblRestaurante.Location = new System.Drawing.Point(409, 59);
            this.lblRestaurante.Name = "lblRestaurante";
            this.lblRestaurante.Size = new System.Drawing.Size(80, 16);
            this.lblRestaurante.TabIndex = 17;
            this.lblRestaurante.Text = "Restaurante";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(409, 117);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(44, 16);
            this.lblStatus.TabIndex = 18;
            this.lblStatus.Text = "Status";
            // 
            // lblOng
            // 
            this.lblOng.AutoSize = true;
            this.lblOng.Location = new System.Drawing.Point(574, 58);
            this.lblOng.Name = "lblOng";
            this.lblOng.Size = new System.Drawing.Size(37, 16);
            this.lblOng.TabIndex = 19;
            this.lblOng.Text = "ONG";
            // 
            // dgvDoacoes
            // 
            this.dgvDoacoes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoacoes.Location = new System.Drawing.Point(165, 175);
            this.dgvDoacoes.Name = "dgvDoacoes";
            this.dgvDoacoes.RowHeadersWidth = 51;
            this.dgvDoacoes.RowTemplate.Height = 24;
            this.dgvDoacoes.Size = new System.Drawing.Size(756, 424);
            this.dgvDoacoes.TabIndex = 20;
            // 
            // DoacoesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(933, 611);
            this.Controls.Add(this.dgvDoacoes);
            this.Controls.Add(this.lblOng);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblRestaurante);
            this.Controls.Add(this.lblAte);
            this.Controls.Add(this.lblDe);
            this.Controls.Add(this.lblNomeUsuario);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnLimparFiltros);
            this.Controls.Add(this.btnFiltrar);
            this.Controls.Add(this.cmbOng);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbRestaurante);
            this.Controls.Add(this.dtpAte);
            this.Controls.Add(this.dtpDe);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "DoacoesForm";
            this.Text = "DoacoesForm";
            this.Load += new System.EventHandler(this.DoacoesForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoacoes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblDistribuicoes;
        private System.Windows.Forms.Label lblDoacoes;
        private System.Windows.Forms.Label lblDashboard;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DateTimePicker dtpDe;
        private System.Windows.Forms.DateTimePicker dtpAte;
        private System.Windows.Forms.ComboBox cmbRestaurante;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbOng;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnLimparFiltros;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblNomeUsuario;
        private System.Windows.Forms.Label lblDe;
        private System.Windows.Forms.Label lblAte;
        private System.Windows.Forms.Label lblRestaurante;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblOng;
        private System.Windows.Forms.DataGridView dgvDoacoes;
    }
}