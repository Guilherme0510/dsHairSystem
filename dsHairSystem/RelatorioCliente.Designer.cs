namespace dsHairSystem
{
    partial class RelatorioClientes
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            dtpDataFinal = new DateTimePicker();
            txtPesquisarNome = new TextBox();
            dtpDataInicial = new DateTimePicker();
            cmbPagamento = new ComboBox();
            dgvClientes = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            NomeCliente = new DataGridViewTextBoxColumn();
            Servico = new DataGridViewTextBoxColumn();
            Valor = new DataGridViewTextBoxColumn();
            totalPago = new DataGridViewTextBoxColumn();
            restante = new DataGridViewTextBoxColumn();
            Pagamento = new DataGridViewTextBoxColumn();
            status = new DataGridViewTextBoxColumn();
            Finalizado_em = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            pendente = new Label();
            totalGeral = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(dgvClientes, 0, 1);
            tableLayoutPanel1.Controls.Add(panel2, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(15);
            panel1.Size = new Size(794, 104);
            panel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Controls.Add(dtpDataFinal, 2, 0);
            tableLayoutPanel2.Controls.Add(txtPesquisarNome, 0, 0);
            tableLayoutPanel2.Controls.Add(dtpDataInicial, 1, 0);
            tableLayoutPanel2.Controls.Add(cmbPagamento, 3, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(15, 15);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Padding = new Padding(10);
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(764, 74);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // dtpDataFinal
            // 
            dtpDataFinal.Dock = DockStyle.Fill;
            dtpDataFinal.Font = new Font("Segoe UI", 12F);
            dtpDataFinal.Format = DateTimePickerFormat.Short;
            dtpDataFinal.Location = new Point(385, 13);
            dtpDataFinal.Name = "dtpDataFinal";
            dtpDataFinal.Size = new Size(180, 29);
            dtpDataFinal.TabIndex = 4;
            dtpDataFinal.ValueChanged += dtpDataFinal_ValueChanged;
            // 
            // txtPesquisarNome
            // 
            txtPesquisarNome.BackColor = Color.FromArgb(248, 249, 241);
            txtPesquisarNome.BorderStyle = BorderStyle.FixedSingle;
            txtPesquisarNome.Dock = DockStyle.Fill;
            txtPesquisarNome.Font = new Font("Segoe UI", 12F);
            txtPesquisarNome.Location = new Point(13, 13);
            txtPesquisarNome.Name = "txtPesquisarNome";
            txtPesquisarNome.Size = new Size(180, 29);
            txtPesquisarNome.TabIndex = 0;
            txtPesquisarNome.TextChanged += txtPesquisarNome_TextChanged;
            // 
            // dtpDataInicial
            // 
            dtpDataInicial.Dock = DockStyle.Fill;
            dtpDataInicial.Font = new Font("Segoe UI", 12F);
            dtpDataInicial.Format = DateTimePickerFormat.Short;
            dtpDataInicial.Location = new Point(199, 13);
            dtpDataInicial.Name = "dtpDataInicial";
            dtpDataInicial.Size = new Size(180, 29);
            dtpDataInicial.TabIndex = 1;
            dtpDataInicial.ValueChanged += dtpDataInicial_ValueChanged;
            // 
            // cmbPagamento
            // 
            cmbPagamento.Dock = DockStyle.Fill;
            cmbPagamento.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPagamento.FlatStyle = FlatStyle.Flat;
            cmbPagamento.Font = new Font("Segoe UI", 12F);
            cmbPagamento.FormattingEnabled = true;
            cmbPagamento.Location = new Point(571, 13);
            cmbPagamento.Name = "cmbPagamento";
            cmbPagamento.Size = new Size(180, 29);
            cmbPagamento.TabIndex = 2;
            cmbPagamento.SelectedIndexChanged += cmbPagamento_SelectedIndexChanged;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dgvClientes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Columns.AddRange(new DataGridViewColumn[] { Id, NomeCliente, Servico, Valor, totalPago, restante, Pagamento, status, Finalizado_em });
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.Location = new Point(3, 113);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(214, 228, 255);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.SkyBlue;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvClientes.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.RowTemplate.Height = 35;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(794, 284);
            dgvClientes.TabIndex = 1;
            dgvClientes.CellEndEdit += dgvClientes_CellEndEdit;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.Visible = false;
            // 
            // NomeCliente
            // 
            NomeCliente.HeaderText = "Cliente";
            NomeCliente.Name = "NomeCliente";
            // 
            // Servico
            // 
            Servico.HeaderText = "Serviço";
            Servico.Name = "Servico";
            // 
            // Valor
            // 
            Valor.HeaderText = "Valor";
            Valor.Name = "Valor";
            // 
            // totalPago
            // 
            totalPago.HeaderText = "Total Pago";
            totalPago.Name = "totalPago";
            // 
            // restante
            // 
            restante.HeaderText = "Restante";
            restante.Name = "restante";
            // 
            // Pagamento
            // 
            Pagamento.HeaderText = "Método Pagamento";
            Pagamento.Name = "Pagamento";
            // 
            // status
            // 
            status.HeaderText = "Status";
            status.Name = "status";
            // 
            // Finalizado_em
            // 
            Finalizado_em.HeaderText = "Finalizado";
            Finalizado_em.Name = "Finalizado_em";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pendente);
            panel2.Controls.Add(totalGeral);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 403);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(794, 44);
            panel2.TabIndex = 2;
            // 
            // pendente
            // 
            pendente.AutoSize = true;
            pendente.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pendente.ForeColor = Color.FromArgb(52, 58, 64);
            pendente.Location = new Point(455, 10);
            pendente.Name = "pendente";
            pendente.Size = new Size(140, 20);
            pendente.TabIndex = 1;
            pendente.Text = "Pendentes: R$: 0,00";
            // 
            // totalGeral
            // 
            totalGeral.AutoSize = true;
            totalGeral.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalGeral.ForeColor = Color.FromArgb(52, 58, 64);
            totalGeral.Location = new Point(170, 10);
            totalGeral.Name = "totalGeral";
            totalGeral.Size = new Size(139, 20);
            totalGeral.TabIndex = 0;
            totalGeral.Text = "Total Geral: R$ 0,00";
            // 
            // RelatorioClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "RelatorioClientes";
            StartPosition = FormStartPosition.CenterParent;
            Text = "RelatorioCliente";
            Load += RelatorioClientes_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TextBox txtPesquisarNome;
        private DateTimePicker dtpDataInicial;
        private ComboBox cmbPagamento;
        private DateTimePicker dtpDataFinal;
        private DataGridView dgvClientes;
        private Panel panel2;
        private Label totalGeral;
        private Label pendente;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn NomeCliente;
        private DataGridViewTextBoxColumn Servico;
        private DataGridViewTextBoxColumn Valor;
        private DataGridViewTextBoxColumn totalPago;
        private DataGridViewTextBoxColumn restante;
        private DataGridViewTextBoxColumn Pagamento;
        private DataGridViewTextBoxColumn status;
        private DataGridViewTextBoxColumn Finalizado_em;
    }
}