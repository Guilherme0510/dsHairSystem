using dsHairSystem.Database;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace dsHairSystem
{
    public partial class MainScreen : Form
    {
        public MainScreen()
        {
            InitializeComponent();
        }

        private void MainScreen_Load(object sender, EventArgs e)
        {

            dgvFinalizacao.Columns["Valor"].DefaultCellStyle.Format = "C2";
            dgvFinalizacao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFinalizacao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFinalizacao.AllowUserToAddRows = false;

            CarregarServicosGerais();
            CarregarRegistrosDiarios();

            foreach (Control control in tableLayoutPanel4.Controls)
            {
                if (control is CheckBox cb)
                {
                    EstilizarCheckBox(cb);
                }
            }
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSelecionarServico_Click(object sender, EventArgs e)
        {
            if (dgvServicos.CurrentRow != null)
            {
                string nomeServico = dgvServicos.CurrentRow.Cells["NomeServico"].Value.ToString();
                string profissional = dgvServicos.CurrentRow.Cells["ProfissionalServico"].Value.ToString();

                ValorModal modal = new ValorModal();

                if (modal.ShowDialog() == DialogResult.OK)
                {
                    decimal valor = modal.ValorDigitado;

                    dgvFinalizacao.Rows.Add(nomeServico, profissional, valor);

                    AtualizarTotal();
                }
            }
        }

        private void dgvFinalizacao_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvFinalizacao.Columns[e.ColumnIndex].Name == "Excluir")
            {
                dgvFinalizacao.Rows.RemoveAt(e.RowIndex);

                AtualizarTotal();
                AtualizarVisibilidadeFinalizacao();
            }
        }


        private void AtualizarVisibilidadeFinalizacao()
        {
            bool temItens = dgvFinalizacao.Rows.Count > 0;

            lblServicoSelecionado.Visible = !temItens;
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void AtualizarTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvFinalizacao.Rows)
            {
                if (row.Cells["Valor"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["Valor"].Value);
                }
            }

            lblTotal.Text = "Total: " + total.ToString("C2");
        }

        private void btnConfirmarCliente_Click(object sender, EventArgs e)
        {
            btnConfirmarCliente.Enabled = false;

            try
            {
                string nomeCliente = txtNomeCliente.Text.Trim();
                string dataAtual = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                decimal totalAtendimento = CalcularTotal();

                if (!ValidarPagamento())
                    return;

                using var conn = DatabaseConnection.GetConnection();
                conn.Open();

                if (!VerificarPendencia(conn, nomeCliente))
                    return;

                using var transaction = conn.BeginTransaction();

                long atendimentoId = SalvarAtendimento(conn, transaction, nomeCliente, dataAtual, totalAtendimento);

                long clienteId = SalvarCliente(conn, transaction, nomeCliente, dataAtual, totalAtendimento);

                SalvarItens(conn, transaction, atendimentoId);

                SalvarPagamentos(conn, transaction, clienteId, totalAtendimento);

                transaction.Commit();

                FinalizarTela();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
            finally
            {
                btnConfirmarCliente.Enabled = true;
            }
        }

        private bool ValidarPagamento()
        {
            string pagamento = ObterFormaPagamento();

            if (string.IsNullOrEmpty(pagamento))
            {
                MessageBox.Show("Selecione a forma de pagamento.");
                return false;
            }

            return true;
        }

        private bool VerificarPendencia(SqliteConnection conn, string nomeCliente)
        {
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
SELECT COUNT(*)
FROM clientes c
LEFT JOIN (
    SELECT ClienteId, SUM(Valor) AS TotalPago
    FROM pagamentos
    GROUP BY ClienteId
) p ON p.ClienteId = c.Id
WHERE c.NomeCliente = @NomeCliente
AND IFNULL(p.TotalPago, 0) < c.Valor;";

            cmd.Parameters.AddWithValue("@NomeCliente", nomeCliente);

            long existePendente = (long)cmd.ExecuteScalar();

            if (existePendente > 0)
            {
                var resultado = MessageBox.Show(
                    "Este cliente já possui pagamento pendente.\n\nDeseja continuar?",
                    "Cliente com Pendência",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                return resultado == DialogResult.Yes;
            }

            return true;
        }

        private long SalvarAtendimento(SqliteConnection conn, SqliteTransaction transaction,
                               string nomeCliente, string data, decimal total)
        {
            using var cmd = conn.CreateCommand();

            cmd.Transaction = transaction;

            cmd.CommandText = @"
INSERT INTO Atendimentos (NomeCliente, Data, Total)
VALUES (@NomeCliente, @Data, @Total);
SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("@NomeCliente", nomeCliente);
            cmd.Parameters.AddWithValue("@Data", data);
            cmd.Parameters.AddWithValue("@Total", total);

            return (long)cmd.ExecuteScalar();
        }

        private long SalvarCliente(SqliteConnection conn, SqliteTransaction transaction,
                           string nomeCliente, string dataAtual, decimal total)
        {
            List<string> servicos = new();

            foreach (DataGridViewRow row in dgvFinalizacao.Rows)
            {
                if (row.IsNewRow) continue;

                string servico = row.Cells["Servico"].Value?.ToString();

                if (!string.IsNullOrWhiteSpace(servico))
                    servicos.Add(servico);
            }

            string servicosTexto = string.Join(" + ", servicos.Distinct());

            using var cmd = conn.CreateCommand();

            cmd.Transaction = transaction;

            cmd.CommandText = @"
INSERT INTO clientes
(NomeCliente, Servico, Valor, Finalizado_em)
VALUES (@NomeCliente, @Servico, @Valor, @Finalizado_em);
SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("@NomeCliente", nomeCliente);
            cmd.Parameters.AddWithValue("@Servico", servicosTexto);
            cmd.Parameters.AddWithValue("@Valor", total);
            cmd.Parameters.AddWithValue("@Finalizado_em", dataAtual);

            return (long)cmd.ExecuteScalar();
        }

        private void SalvarItens(SqliteConnection conn, SqliteTransaction transaction, long atendimentoId)
        {
            foreach (DataGridViewRow row in dgvFinalizacao.Rows)
            {
                if (row.IsNewRow) continue;

                string servico = row.Cells["Servico"].Value?.ToString();
                string profissional = row.Cells["Profissional"].Value?.ToString();
                decimal valor = Convert.ToDecimal(row.Cells["Valor"].Value);

                using var cmd = conn.CreateCommand();

                cmd.Transaction = transaction;

                cmd.CommandText = @"
INSERT INTO ItensAtendimento
(AtendimentoId, NomeServico, Profissional, Valor)
VALUES (@AtendimentoId, @Servico, @Profissional, @Valor);";

                cmd.Parameters.AddWithValue("@AtendimentoId", atendimentoId);
                cmd.Parameters.AddWithValue("@Servico", servico);
                cmd.Parameters.AddWithValue("@Profissional", profissional);
                cmd.Parameters.AddWithValue("@Valor", valor);

                cmd.ExecuteNonQuery();
            }
        }

        private void SalvarPagamentos(SqliteConnection conn, SqliteTransaction transaction,
                              long clienteId, decimal total)
        {
            var pagamentos = new List<(string Metodo, decimal Valor)>();

            if (Pendente.Checked)
            {
                pagamentos.Add(("Pendente", total));
            }
            else
            {
                if (!string.IsNullOrEmpty(txtPix.Text))
                    pagamentos.Add(("Pix", Convert.ToDecimal(txtPix.Text)));

                if (!string.IsNullOrEmpty(txtDinheiro.Text))
                    pagamentos.Add(("Dinheiro", Convert.ToDecimal(txtDinheiro.Text)));

                if (!string.IsNullOrEmpty(txtCredito.Text))
                    pagamentos.Add(("Crédito", Convert.ToDecimal(txtCredito.Text)));

                if (!string.IsNullOrEmpty(txtDebito.Text))
                    pagamentos.Add(("Débito", Convert.ToDecimal(txtDebito.Text)));
            }

            foreach (var pagamento in pagamentos)
            {
                using var cmd = conn.CreateCommand();

                cmd.Transaction = transaction;

                cmd.CommandText = @"
INSERT INTO pagamentos
(ClienteId, Metodo, Valor)
VALUES (@ClienteId, @Metodo, @Valor);";

                cmd.Parameters.AddWithValue("@ClienteId", clienteId);
                cmd.Parameters.AddWithValue("@Metodo", pagamento.Metodo);
                cmd.Parameters.AddWithValue("@Valor", pagamento.Valor);

                cmd.ExecuteNonQuery();
            }
        }

        private void FinalizarTela()
        {
            CarregarRegistrosDiarios();
            CarregarResumoDia();
            LimparTela();

            MessageBox.Show("Atendimento salvo com sucesso!", "Sucesso!");
        }

        private decimal CalcularTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvFinalizacao.Rows)
            {
                if (row.Cells["Valor"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["Valor"].Value);
                }
            }

            return total;
        }

        private void LimparTela()
        {
            dgvFinalizacao.Rows.Clear();
            txtNomeCliente.Clear();
            lblTotal.Text = "Total: R$ 0,00";
            AtualizarVisibilidadeFinalizacao();
        }

        private void lblServicoSelecionado_Click(object sender, EventArgs e)
        {

        }
        private void dgvServicos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvServicos.CurrentRow != null)
            {
                string nomeServico = dgvServicos.CurrentRow.Cells["NomeServico"].Value.ToString();
                string profissional = dgvServicos.CurrentRow.Cells["ProfissionalServico"].Value.ToString();

                ValorModal modal = new ValorModal();

                if (modal.ShowDialog() == DialogResult.OK)
                {
                    decimal valor = modal.ValorDigitado;

                    dgvFinalizacao.Rows.Add(nomeServico, profissional, valor);

                    AtualizarTotal();
                }
            }
        }

        private void CarregarRegistrosDiarios()
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT 
             strftime('%H:%M', A.Data) AS Hora,
            I.NomeServico,
            I.Valor
        FROM ItensAtendimento I
        INNER JOIN Atendimentos A 
            ON I.AtendimentoId = A.Id
        WHERE date(A.Data) = date('now')
        ORDER BY A.Data DESC;
        ";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        dgvRelatorioDia.Rows.Clear();

                        while (reader.Read())
                        {
                            dgvRelatorioDia.Rows.Add(
                                reader["NomeServico"],
                                reader["Valor"],
                                reader["Hora"]
                            );
                        }
                    }
                }
            }
        }

        private void CarregarServicosGerais()
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT nome as NomeServico, profissional as Profissional FROM Servicos";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        dgvServicos.Rows.Clear();

                        while (reader.Read())
                        {
                            dgvServicos.Rows.Add(
                                reader["NomeServico"],
                                reader["Profissional"]
                            );
                        }
                    }
                }
            }
            CarregarResumoDia();
        }
        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void adicionarServico_Click(object sender, EventArgs e)
        {
            using (AdicionarServico tela = new AdicionarServico())
            {
                if (tela.ShowDialog() == DialogResult.OK)
                {
                    CarregarServicosGerais();
                }
            }
        }

        private void txtBuscaServico_TextChanged(object sender, EventArgs e)
        {
            string texto = txtBuscaServico.Text.ToLower();

            foreach (DataGridViewRow row in dgvServicos.Rows)
            {
                if (row.IsNewRow) continue;

                bool visible =
                    row.Cells["NomeServico"].Value.ToString().ToLower().Contains(texto) ||
                    row.Cells["ProfissionalServico"].Value.ToString().ToLower().Contains(texto);

                row.Visible = visible;
            }
        }

        private void CarregarResumoDia()
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
        SELECT 
            COUNT(I.Id) AS Quantidade,
            IFNULL(SUM(I.Valor), 0) AS Total
        FROM ItensAtendimento I
        INNER JOIN Atendimentos A 
            ON I.AtendimentoId = A.Id
        WHERE date(A.Data) = date('now')
        ";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int quantidade = Convert.ToInt32(reader["Quantidade"]);
                            decimal total = Convert.ToDecimal(reader["Total"]);

                            lblQuantidadeDia.Text = $"{quantidade} serviços";
                            lblTotalDia.Text = $"Total: R$ {total:N2}";
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM clientes";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nome = reader["NomeCliente"].ToString();
                            string servico = reader["Servico"].ToString();

                            MessageBox.Show($"Nome: {nome}\nTelefone: {servico}");
                        }
                        else
                        {
                            MessageBox.Show("Nenhum cliente encontrado.");
                        }
                    }
                }
            }
        }

        private string ObterFormaPagamento()
        {
            foreach (Control c in tableLayoutPanel4.Controls)
            {
                if (c is CheckBox cb && cb.Checked)
                {
                    return cb.Text;
                }
            }

            return null;
        }
        private void EstilizarCheckBox(CheckBox cb)
        {
            cb.AutoSize = false;
            cb.Dock = DockStyle.Fill;
            cb.TextAlign = ContentAlignment.MiddleLeft;
            cb.Font = new Font("Segoe UI", 11);
            cb.ForeColor = Color.FromArgb(51, 51, 51);
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = Color.Transparent;
            cb.Padding = new Padding(10, 0, 0, 0);
            cb.Cursor = Cursors.Hand;
        }

        private void relatorioClientes_Click(object sender, EventArgs e)
        {
            using (RelatorioClientes relatorioClientes = new RelatorioClientes())
            {
                relatorioClientes.ShowDialog(this);
            }
        }

        private void Credito_CheckedChanged(object sender, EventArgs e)
        {
            txtCredito.Enabled = Credito.Checked;
            if (!Credito.Checked)
            {
                txtCredito.Text = "";
            }
        }
        private void Debito_CheckedChanged(object sender, EventArgs e)
        {
            txtDebito.Enabled = Debito.Checked;
            if (!Debito.Checked)
            {
                txtDebito.Text = "";
            }
        }
        private void Pix_CheckedChanged(object sender, EventArgs e)
        {
            txtPix.Enabled = Pix.Checked;
            if (!Pix.Checked)
            {
                txtPix.Text = "";
            }
        }
        private void Dinheiro_CheckedChanged(object sender, EventArgs e)
        {
            txtDinheiro.Enabled = Dinheiro.Checked;
            if (!Dinheiro.Checked)
            {
                txtDinheiro.Text = "";
            }
        }
    }
}