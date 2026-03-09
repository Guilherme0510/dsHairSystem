namespace dsHairSystem
{
    partial class MainScreen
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
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            txtBuscaServico = new TextBox();
            adicionarServico = new Button();
            relatorioClientes = new Button();
            dgvServicos = new DataGridView();
            NomeServico = new DataGridViewTextBoxColumn();
            ProfissionalServico = new DataGridViewTextBoxColumn();
            tableLayoutPanel3 = new TableLayoutPanel();
            dgvRelatorioDia = new DataGridView();
            relatorioDiario = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            Horario = new DataGridViewTextBoxColumn();
            label1 = new Label();
            lblServicoSelecionado = new Label();
            txtNomeCliente = new TextBox();
            btnConfirmarCliente = new Button();
            label2 = new Label();
            dgvFinalizacao = new DataGridView();
            Servico = new DataGridViewTextBoxColumn();
            Profissional = new DataGridViewTextBoxColumn();
            Valor = new DataGridViewTextBoxColumn();
            Excluir = new DataGridViewButtonColumn();
            lblTotal = new Label();
            flowLayoutPanel2 = new FlowLayoutPanel();
            lblQuantidadeDia = new Label();
            lblTotalDia = new Label();
            button1 = new Button();
            tableLayoutPanel4 = new TableLayoutPanel();
            Credito = new CheckBox();
            Debito = new CheckBox();
            Dinheiro = new CheckBox();
            Pix = new CheckBox();
            Pendente = new CheckBox();
            tableLayoutPanel5 = new TableLayoutPanel();
            txtCredito = new TextBox();
            txtDebito = new TextBox();
            txtDinheiro = new TextBox();
            txtPix = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicos).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorioDia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFinalizacao).BeginInit();
            flowLayoutPanel2.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(20, 20);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1271, 639);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(flowLayoutPanel1, 0, 0);
            tableLayoutPanel2.Controls.Add(dgvServicos, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(756, 633);
            tableLayoutPanel2.TabIndex = 0;
            tableLayoutPanel2.Paint += tableLayoutPanel2_Paint;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(txtBuscaServico);
            flowLayoutPanel1.Controls.Add(adicionarServico);
            flowLayoutPanel1.Controls.Add(relatorioClientes);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(3, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(750, 94);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // txtBuscaServico
            // 
            txtBuscaServico.Font = new Font("Segoe UI", 17F);
            txtBuscaServico.Location = new Point(3, 3);
            txtBuscaServico.Name = "txtBuscaServico";
            txtBuscaServico.PlaceholderText = "Pesquise o Serviço...";
            txtBuscaServico.Size = new Size(403, 38);
            txtBuscaServico.TabIndex = 0;
            txtBuscaServico.TextChanged += txtBuscaServico_TextChanged;
            // 
            // adicionarServico
            // 
            adicionarServico.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            adicionarServico.BackColor = Color.SteelBlue;
            adicionarServico.FlatStyle = FlatStyle.Flat;
            adicionarServico.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            adicionarServico.ForeColor = Color.White;
            adicionarServico.Location = new Point(459, 3);
            adicionarServico.Margin = new Padding(50, 3, 3, 3);
            adicionarServico.Name = "adicionarServico";
            adicionarServico.Size = new Size(213, 38);
            adicionarServico.TabIndex = 3;
            adicionarServico.Text = "Adicionar";
            adicionarServico.UseVisualStyleBackColor = false;
            adicionarServico.Click += adicionarServico_Click;
            // 
            // relatorioClientes
            // 
            relatorioClientes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            relatorioClientes.BackColor = Color.DarkGreen;
            relatorioClientes.FlatStyle = FlatStyle.Flat;
            relatorioClientes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            relatorioClientes.ForeColor = Color.White;
            relatorioClientes.Location = new Point(50, 47);
            relatorioClientes.Margin = new Padding(50, 3, 3, 3);
            relatorioClientes.Name = "relatorioClientes";
            relatorioClientes.Size = new Size(213, 38);
            relatorioClientes.TabIndex = 4;
            relatorioClientes.Text = "Clientes";
            relatorioClientes.UseVisualStyleBackColor = false;
            relatorioClientes.Click += relatorioClientes_Click;
            // 
            // dgvServicos
            // 
            dgvServicos.AllowUserToAddRows = false;
            dgvServicos.AllowUserToDeleteRows = false;
            dgvServicos.AllowUserToResizeColumns = false;
            dataGridViewCellStyle10.SelectionBackColor = SystemColors.Highlight;
            dgvServicos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvServicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicos.BackgroundColor = Color.White;
            dgvServicos.BorderStyle = BorderStyle.None;
            dgvServicos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvServicos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(45, 45, 48);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.White;
            dataGridViewCellStyle11.SelectionBackColor = Color.RoyalBlue;
            dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
            dgvServicos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dgvServicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicos.Columns.AddRange(new DataGridViewColumn[] { NomeServico, ProfissionalServico });
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle12.ForeColor = Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvServicos.DefaultCellStyle = dataGridViewCellStyle12;
            dgvServicos.Dock = DockStyle.Fill;
            dgvServicos.EnableHeadersVisualStyles = false;
            dgvServicos.Location = new Point(3, 103);
            dgvServicos.MultiSelect = false;
            dgvServicos.Name = "dgvServicos";
            dgvServicos.ReadOnly = true;
            dgvServicos.RowHeadersVisible = false;
            dgvServicos.RowTemplate.Height = 30;
            dgvServicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicos.Size = new Size(750, 527);
            dgvServicos.TabIndex = 1;
            dgvServicos.CellContentClick += dataGridView1_CellContentClick_1;
            dgvServicos.CellDoubleClick += dgvServicos_CellDoubleClick;
            // 
            // NomeServico
            // 
            NomeServico.HeaderText = "Nome do Serviço";
            NomeServico.Name = "NomeServico";
            NomeServico.ReadOnly = true;
            // 
            // ProfissionalServico
            // 
            ProfissionalServico.HeaderText = "Profissional";
            ProfissionalServico.Name = "ProfissionalServico";
            ProfissionalServico.ReadOnly = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(dgvRelatorioDia, 0, 8);
            tableLayoutPanel3.Controls.Add(label1, 0, 0);
            tableLayoutPanel3.Controls.Add(lblServicoSelecionado, 0, 1);
            tableLayoutPanel3.Controls.Add(txtNomeCliente, 0, 4);
            tableLayoutPanel3.Controls.Add(btnConfirmarCliente, 0, 10);
            tableLayoutPanel3.Controls.Add(label2, 0, 3);
            tableLayoutPanel3.Controls.Add(dgvFinalizacao, 0, 2);
            tableLayoutPanel3.Controls.Add(lblTotal, 0, 7);
            tableLayoutPanel3.Controls.Add(flowLayoutPanel2, 0, 9);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 5);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel5, 0, 6);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(765, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 11;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel3.Size = new Size(503, 633);
            tableLayoutPanel3.TabIndex = 1;
            tableLayoutPanel3.Paint += tableLayoutPanel3_Paint;
            // 
            // dgvRelatorioDia
            // 
            dgvRelatorioDia.AllowUserToAddRows = false;
            dgvRelatorioDia.AllowUserToResizeColumns = false;
            dataGridViewCellStyle13.BackColor = SystemColors.ButtonFace;
            dgvRelatorioDia.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
            dgvRelatorioDia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRelatorioDia.BackgroundColor = Color.White;
            dgvRelatorioDia.BorderStyle = BorderStyle.None;
            dgvRelatorioDia.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRelatorioDia.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(45, 45, 48);
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle14.ForeColor = Color.White;
            dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            dgvRelatorioDia.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
            dgvRelatorioDia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRelatorioDia.Columns.AddRange(new DataGridViewColumn[] { relatorioDiario, dataGridViewTextBoxColumn3, Horario });
            dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = Color.White;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle15.ForeColor = Color.Black;
            dataGridViewCellStyle15.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = Color.White;
            dataGridViewCellStyle15.WrapMode = DataGridViewTriState.False;
            dgvRelatorioDia.DefaultCellStyle = dataGridViewCellStyle15;
            dgvRelatorioDia.Dock = DockStyle.Fill;
            dgvRelatorioDia.EnableHeadersVisualStyles = false;
            dgvRelatorioDia.Location = new Point(3, 395);
            dgvRelatorioDia.Name = "dgvRelatorioDia";
            dgvRelatorioDia.RowHeadersVisible = false;
            dgvRelatorioDia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRelatorioDia.Size = new Size(497, 144);
            dgvRelatorioDia.TabIndex = 7;
            // 
            // relatorioDiario
            // 
            relatorioDiario.HeaderText = "Serviço";
            relatorioDiario.Name = "relatorioDiario";
            relatorioDiario.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Valor";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // Horario
            // 
            Horario.HeaderText = "Horário";
            Horario.Name = "Horario";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(3, 8);
            label1.Name = "label1";
            label1.Size = new Size(272, 32);
            label1.TabIndex = 0;
            label1.Text = "Serviços Selecionados:";
            // 
            // lblServicoSelecionado
            // 
            lblServicoSelecionado.Dock = DockStyle.Fill;
            lblServicoSelecionado.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblServicoSelecionado.Location = new Point(3, 40);
            lblServicoSelecionado.Name = "lblServicoSelecionado";
            lblServicoSelecionado.Size = new Size(497, 10);
            lblServicoSelecionado.TabIndex = 1;
            lblServicoSelecionado.Click += lblServicoSelecionado_Click;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Dock = DockStyle.Fill;
            txtNomeCliente.Font = new Font("Segoe UI", 13F);
            txtNomeCliente.Location = new Point(3, 235);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(497, 31);
            txtNomeCliente.TabIndex = 3;
            // 
            // btnConfirmarCliente
            // 
            btnConfirmarCliente.BackColor = Color.DodgerBlue;
            btnConfirmarCliente.Dock = DockStyle.Fill;
            btnConfirmarCliente.FlatAppearance.MouseDownBackColor = Color.SteelBlue;
            btnConfirmarCliente.FlatAppearance.MouseOverBackColor = Color.SkyBlue;
            btnConfirmarCliente.FlatStyle = FlatStyle.Flat;
            btnConfirmarCliente.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfirmarCliente.ForeColor = Color.White;
            btnConfirmarCliente.Location = new Point(0, 582);
            btnConfirmarCliente.Margin = new Padding(0);
            btnConfirmarCliente.Name = "btnConfirmarCliente";
            btnConfirmarCliente.Size = new Size(503, 51);
            btnConfirmarCliente.TabIndex = 4;
            btnConfirmarCliente.Text = "Confirmar";
            btnConfirmarCliente.UseVisualStyleBackColor = false;
            btnConfirmarCliente.Click += btnConfirmarCliente_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(3, 200);
            label2.Name = "label2";
            label2.Size = new Size(164, 25);
            label2.TabIndex = 2;
            label2.Text = "Nome da Cliente:";
            label2.Click += label2_Click;
            // 
            // dgvFinalizacao
            // 
            dgvFinalizacao.AllowUserToAddRows = false;
            dgvFinalizacao.AllowUserToResizeColumns = false;
            dataGridViewCellStyle16.BackColor = SystemColors.ButtonFace;
            dgvFinalizacao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            dgvFinalizacao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFinalizacao.BackgroundColor = Color.White;
            dgvFinalizacao.BorderStyle = BorderStyle.None;
            dgvFinalizacao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFinalizacao.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = Color.FromArgb(45, 45, 48);
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle17.ForeColor = Color.White;
            dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            dgvFinalizacao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dgvFinalizacao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFinalizacao.Columns.AddRange(new DataGridViewColumn[] { Servico, Profissional, Valor, Excluir });
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = Color.White;
            dataGridViewCellStyle18.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle18.ForeColor = Color.Black;
            dataGridViewCellStyle18.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = Color.White;
            dataGridViewCellStyle18.WrapMode = DataGridViewTriState.False;
            dgvFinalizacao.DefaultCellStyle = dataGridViewCellStyle18;
            dgvFinalizacao.Dock = DockStyle.Fill;
            dgvFinalizacao.EnableHeadersVisualStyles = false;
            dgvFinalizacao.Location = new Point(3, 53);
            dgvFinalizacao.Name = "dgvFinalizacao";
            dgvFinalizacao.RowHeadersVisible = false;
            dgvFinalizacao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFinalizacao.Size = new Size(497, 144);
            dgvFinalizacao.TabIndex = 5;
            dgvFinalizacao.CellContentClick += dgvFinalizacao_CellContentClick;
            // 
            // Servico
            // 
            Servico.HeaderText = "Serviço";
            Servico.Name = "Servico";
            Servico.ReadOnly = true;
            // 
            // Profissional
            // 
            Profissional.HeaderText = "Profissional";
            Profissional.Name = "Profissional";
            Profissional.ReadOnly = true;
            // 
            // Valor
            // 
            Valor.HeaderText = "Valor";
            Valor.Name = "Valor";
            Valor.ReadOnly = true;
            // 
            // Excluir
            // 
            Excluir.HeaderText = "Excluir";
            Excluir.Name = "Excluir";
            Excluir.Resizable = DataGridViewTriState.True;
            Excluir.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(10, 354);
            lblTotal.Margin = new Padding(10, 0, 3, 10);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(66, 28);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total: ";
            lblTotal.Click += lblTotal_Click;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Controls.Add(lblQuantidadeDia);
            flowLayoutPanel2.Controls.Add(lblTotalDia);
            flowLayoutPanel2.Controls.Add(button1);
            flowLayoutPanel2.Dock = DockStyle.Fill;
            flowLayoutPanel2.Location = new Point(3, 545);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(497, 34);
            flowLayoutPanel2.TabIndex = 8;
            // 
            // lblQuantidadeDia
            // 
            lblQuantidadeDia.AutoSize = true;
            lblQuantidadeDia.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantidadeDia.ForeColor = Color.DarkGreen;
            lblQuantidadeDia.Location = new Point(3, 0);
            lblQuantidadeDia.Name = "lblQuantidadeDia";
            lblQuantidadeDia.Size = new Size(79, 20);
            lblQuantidadeDia.TabIndex = 0;
            lblQuantidadeDia.Text = "0 serviços";
            // 
            // lblTotalDia
            // 
            lblTotalDia.AutoSize = true;
            lblTotalDia.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalDia.ForeColor = Color.DarkGreen;
            lblTotalDia.Location = new Point(88, 0);
            lblTotalDia.Name = "lblTotalDia";
            lblTotalDia.Size = new Size(106, 20);
            lblTotalDia.TabIndex = 1;
            lblTotalDia.Text = "Total: R$ 0,00";
            // 
            // button1
            // 
            button1.Location = new Point(200, 3);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.BackColor = Color.WhiteSmoke;
            tableLayoutPanel4.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel4.ColumnCount = 5;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.Controls.Add(Credito, 0, 0);
            tableLayoutPanel4.Controls.Add(Debito, 1, 0);
            tableLayoutPanel4.Controls.Add(Dinheiro, 2, 0);
            tableLayoutPanel4.Controls.Add(Pix, 3, 0);
            tableLayoutPanel4.Controls.Add(Pendente, 4, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 275);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(497, 29);
            tableLayoutPanel4.TabIndex = 9;
            // 
            // Credito
            // 
            Credito.BackColor = Color.Transparent;
            Credito.Cursor = Cursors.Hand;
            Credito.Dock = DockStyle.Fill;
            Credito.FlatStyle = FlatStyle.Flat;
            Credito.Font = new Font("Segoe UI", 10F);
            Credito.ForeColor = Color.FromArgb(51, 51, 51);
            Credito.Location = new Point(4, 4);
            Credito.Name = "Credito";
            Credito.Size = new Size(92, 21);
            Credito.TabIndex = 0;
            Credito.Text = "Crédito";
            Credito.UseVisualStyleBackColor = false;
            Credito.CheckedChanged += Credito_CheckedChanged;
            // 
            // Debito
            // 
            Debito.AutoSize = true;
            Debito.Location = new Point(103, 4);
            Debito.Name = "Debito";
            Debito.Size = new Size(61, 19);
            Debito.TabIndex = 1;
            Debito.Text = "Débito";
            Debito.UseVisualStyleBackColor = true;
            Debito.CheckedChanged += Debito_CheckedChanged;
            // 
            // Dinheiro
            // 
            Dinheiro.AutoSize = true;
            Dinheiro.Location = new Point(202, 4);
            Dinheiro.Name = "Dinheiro";
            Dinheiro.Size = new Size(71, 19);
            Dinheiro.TabIndex = 2;
            Dinheiro.Text = "Dinheiro";
            Dinheiro.UseVisualStyleBackColor = true;
            Dinheiro.CheckedChanged += Dinheiro_CheckedChanged;
            // 
            // Pix
            // 
            Pix.AutoSize = true;
            Pix.Location = new Point(301, 4);
            Pix.Name = "Pix";
            Pix.Size = new Size(41, 19);
            Pix.TabIndex = 3;
            Pix.Text = "Pix";
            Pix.UseVisualStyleBackColor = true;
            Pix.CheckedChanged += Pix_CheckedChanged;
            // 
            // Pendente
            // 
            Pendente.AutoSize = true;
            Pendente.Location = new Point(400, 4);
            Pendente.Name = "Pendente";
            Pendente.Size = new Size(76, 19);
            Pendente.TabIndex = 4;
            Pendente.Text = "Pendente";
            Pendente.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 5;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.Controls.Add(txtCredito, 0, 0);
            tableLayoutPanel5.Controls.Add(txtDebito, 1, 0);
            tableLayoutPanel5.Controls.Add(txtDinheiro, 2, 0);
            tableLayoutPanel5.Controls.Add(txtPix, 3, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 310);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel5.Size = new Size(497, 29);
            tableLayoutPanel5.TabIndex = 10;
            // 
            // txtCredito
            // 
            txtCredito.Dock = DockStyle.Fill;
            txtCredito.Enabled = false;
            txtCredito.Location = new Point(3, 3);
            txtCredito.Name = "txtCredito";
            txtCredito.Size = new Size(93, 23);
            txtCredito.TabIndex = 0;
            // 
            // txtDebito
            // 
            txtDebito.Dock = DockStyle.Fill;
            txtDebito.Enabled = false;
            txtDebito.Location = new Point(102, 3);
            txtDebito.Name = "txtDebito";
            txtDebito.Size = new Size(93, 23);
            txtDebito.TabIndex = 1;
            // 
            // txtDinheiro
            // 
            txtDinheiro.Dock = DockStyle.Fill;
            txtDinheiro.Enabled = false;
            txtDinheiro.Location = new Point(201, 3);
            txtDinheiro.Name = "txtDinheiro";
            txtDinheiro.Size = new Size(93, 23);
            txtDinheiro.TabIndex = 2;
            // 
            // txtPix
            // 
            txtPix.Dock = DockStyle.Fill;
            txtPix.Enabled = false;
            txtPix.Location = new Point(300, 3);
            txtPix.Name = "txtPix";
            txtPix.Size = new Size(93, 23);
            txtPix.TabIndex = 3;
            // 
            // MainScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1311, 679);
            Controls.Add(tableLayoutPanel1);
            Name = "MainScreen";
            Padding = new Padding(20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ds Hair System - Principal";
            WindowState = FormWindowState.Maximized;
            Load += MainScreen_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicos).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRelatorioDia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFinalizacao).EndInit();
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel1;
        private TextBox txtBuscaServico;
        private DataGridView dgvServicos;
        private TableLayoutPanel tableLayoutPanel3;
        private Label label1;
        private Label lblServicoSelecionado;
        private Label label2;
        private Button btnConfirmarCliente;
        private DataGridView dgvFinalizacao;
        private DataGridViewTextBoxColumn NomeServico;
        private DataGridViewTextBoxColumn ProfissionalServico;
        private TextBox txtNomeCliente;
        private DataGridViewTextBoxColumn Servico;
        private DataGridViewTextBoxColumn Profissional;
        private DataGridViewTextBoxColumn Valor;
        private DataGridViewButtonColumn Excluir;
        private DataGridView dgvRelatorioDia;
        private DataGridViewTextBoxColumn relatorioDiario;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn Horario;
        private Label lblTotal;
        private Button adicionarServico;
        private FlowLayoutPanel flowLayoutPanel2;
        private Label lblQuantidadeDia;
        private Label lblTotalDia;
        private Button button1;
        private TableLayoutPanel tableLayoutPanel4;
        private CheckBox Credito;
        private CheckBox Debito;
        private CheckBox Dinheiro;
        private CheckBox Pix;
        private CheckBox Pendente;
        private Button button2;
        private Button relatorioClientes;
        private TableLayoutPanel tableLayoutPanel5;
        private TextBox txtCredito;
        private TextBox txtDebito;
        private TextBox txtDinheiro;
        private TextBox txtPix;
    }
}