namespace dsHairSystem
{
    partial class AdicionarServico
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
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            dgvServicos = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            NomeServico = new DataGridViewTextBoxColumn();
            Profissional = new DataGridViewTextBoxColumn();
            Excluir = new DataGridViewButtonColumn();
            button2 = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnAdicionarServico = new Button();
            txtNomeServico = new TextBox();
            txtProfissional = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicos).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(dgvServicos, 0, 3);
            tableLayoutPanel1.Controls.Add(button2, 0, 4);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(25);
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(33, 33, 33);
            label1.Location = new Point(28, 25);
            label1.Name = "label1";
            label1.Size = new Size(744, 50);
            label1.TabIndex = 0;
            label1.Text = "Gerenciar Serviços";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvServicos
            // 
            dgvServicos.AllowUserToAddRows = false;
            dgvServicos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicos.BackgroundColor = Color.White;
            dgvServicos.BorderStyle = BorderStyle.None;
            dgvServicos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServicos.Columns.AddRange(new DataGridViewColumn[] { Id, NomeServico, Profissional, Excluir });
            dgvServicos.Dock = DockStyle.Fill;
            dgvServicos.Location = new Point(28, 138);
            dgvServicos.MultiSelect = false;
            dgvServicos.Name = "dgvServicos";
            dgvServicos.RowHeadersVisible = false;
            dgvServicos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServicos.Size = new Size(744, 234);
            dgvServicos.TabIndex = 2;
            dgvServicos.CellClick += dgvServicos_CellClick1;
            dgvServicos.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.Visible = false;
            // 
            // NomeServico
            // 
            NomeServico.HeaderText = "Nome Serviço";
            NomeServico.Name = "NomeServico";
            // 
            // Profissional
            // 
            Profissional.HeaderText = "Profissional";
            Profissional.Name = "Profissional";
            // 
            // Excluir
            // 
            Excluir.HeaderText = "Excluir";
            Excluir.Name = "Excluir";
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Dock = DockStyle.Right;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(652, 378);
            button2.Name = "button2";
            button2.Size = new Size(120, 44);
            button2.TabIndex = 3;
            button2.Text = "Fechar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tableLayoutPanel2.Controls.Add(btnAdicionarServico, 2, 0);
            tableLayoutPanel2.Controls.Add(txtNomeServico, 0, 0);
            tableLayoutPanel2.Controls.Add(txtProfissional, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(28, 78);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(744, 39);
            tableLayoutPanel2.TabIndex = 4;
            // 
            // btnAdicionarServico
            // 
            btnAdicionarServico.BackColor = Color.FromArgb(33, 150, 243);
            btnAdicionarServico.Dock = DockStyle.Left;
            btnAdicionarServico.FlatAppearance.BorderSize = 0;
            btnAdicionarServico.FlatStyle = FlatStyle.Flat;
            btnAdicionarServico.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionarServico.ForeColor = Color.White;
            btnAdicionarServico.Location = new Point(567, 3);
            btnAdicionarServico.Name = "btnAdicionarServico";
            btnAdicionarServico.Size = new Size(160, 33);
            btnAdicionarServico.TabIndex = 2;
            btnAdicionarServico.Text = "Novo Serviço";
            btnAdicionarServico.UseVisualStyleBackColor = false;
            btnAdicionarServico.Click += btnAdicionarServico_Click_1;
            // 
            // txtNomeServico
            // 
            txtNomeServico.Dock = DockStyle.Fill;
            txtNomeServico.Location = new Point(3, 3);
            txtNomeServico.Name = "txtNomeServico";
            txtNomeServico.PlaceholderText = "Insira o nome do serviço";
            txtNomeServico.Size = new Size(276, 23);
            txtNomeServico.TabIndex = 0;
            // 
            // txtProfissional
            // 
            txtProfissional.Dock = DockStyle.Fill;
            txtProfissional.Location = new Point(285, 3);
            txtProfissional.Name = "txtProfissional";
            txtProfissional.PlaceholderText = "Insira o nome da profissional";
            txtProfissional.Size = new Size(276, 23);
            txtProfissional.TabIndex = 1;
            txtProfissional.KeyDown += txtProfissional_KeyDown;
            // 
            // AdicionarServico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "AdicionarServico";
            Text = "AdicionarServico";
            Load += AdicionarServico_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvServicos).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private DataGridView dgvServicos;
        private Button button2;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn NomeServico;
        private DataGridViewTextBoxColumn Profissional;
        private DataGridViewButtonColumn Excluir;
        private TableLayoutPanel tableLayoutPanel2;
        private TextBox txtNomeServico;
        private Button btnAdicionarServico;
        private TextBox txtProfissional;
    }
}