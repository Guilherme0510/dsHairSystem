using dsHairSystem.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace dsHairSystem
{
    public partial class RelatorioClientes : Form
    {
        public RelatorioClientes()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void RelatorioClientes_Load(object sender, EventArgs e)
        {
            cmbPagamento.Items.Add("Todos");
            cmbPagamento.Items.Add("Pix");
            cmbPagamento.Items.Add("Crédito");
            cmbPagamento.Items.Add("Débito");
            cmbPagamento.Items.Add("Dinheiro");
            cmbPagamento.Items.Add("Pendente");

            cmbPagamento.SelectedIndex = 0;

            // Datas padrão
            dtpDataInicial.Value = DateTime.Today.AddDays(-30);
            dtpDataFinal.Value = DateTime.Today;

            CarregarClientes();
            carregarTotalGeral();
            carregartotalPendente();
        }

        private bool carregando = false;

        private void CarregarClientes()
        {
            carregando = true;
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = @"
SELECT 
    c.Id,
    c.NomeCliente,
    c.Servico,
    c.Valor,
    IFNULL(SUM(CASE WHEN p.Metodo != 'Pendente' THEN p.Valor ELSE 0 END), 0) AS TotalPago,
    (c.Valor - IFNULL(SUM(CASE WHEN p.Metodo != 'Pendente' THEN p.Valor ELSE 0 END), 0)) AS Restante,
    IFNULL(GROUP_CONCAT(p.Metodo, ' + '), '—') AS Metodos,
    c.Finalizado_em
FROM clientes c
LEFT JOIN pagamentos p ON p.ClienteId = c.Id
WHERE 1=1 ";

                using (var cmd = conn.CreateCommand())
                {
                    // 🔎 Filtro por nome
                    if (!string.IsNullOrWhiteSpace(txtPesquisarNome.Text))
                    {
                        sql += " AND c.NomeCliente LIKE @Nome ";
                        cmd.Parameters.AddWithValue("@Nome", "%" + txtPesquisarNome.Text.Trim() + "%");
                    }

                    // 📅 Filtro por data
                    sql += " AND date(c.Finalizado_em) BETWEEN @DataInicial AND @DataFinal ";
                    cmd.Parameters.AddWithValue("@DataInicial", dtpDataInicial.Value.Date);
                    cmd.Parameters.AddWithValue("@DataFinal", dtpDataFinal.Value.Date);

                    sql += " GROUP BY c.Id ";

                    // 💳 Filtro pagamento
                    if (cmbPagamento.SelectedItem != null &&
                        cmbPagamento.SelectedItem.ToString() != "Todos")
                    {
                        string filtro = cmbPagamento.SelectedItem.ToString();

                        if (filtro == "Pendente")
                        {
                            sql += " HAVING Restante > 0 ";
                        }
                        else if (filtro == "Pago")
                        {
                            sql += " HAVING Restante = 0 ";
                        }
                        else
                        {
                            sql += " HAVING Metodos LIKE @Metodo ";
                            cmd.Parameters.AddWithValue("@Metodo", "%" + filtro + "%");
                        }
                    }

                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        dgvClientes.Rows.Clear();

                        while (reader.Read())
                        {
                            string metodos = reader["Metodos"].ToString();

                            decimal valor = Convert.ToDecimal(reader["Valor"]);
                            decimal totalPago = Convert.ToDecimal(reader["TotalPago"]);
                            decimal restante = Convert.ToDecimal(reader["Restante"]);

                            string status = metodos.Contains("Pendente") ? "Pendente" : "Pago";

                            dgvClientes.Rows.Add(
                                reader["Id"],
                                reader["NomeCliente"],
                                reader["Servico"],
                                valor.ToString("C"),
                                totalPago.ToString("C"),
                                restante.ToString("C"),
                                reader["Metodos"],
                                status,
                                Convert.ToDateTime(reader["Finalizado_em"]).ToString("dd/MM/yyyy HH:mm")
                            );
                        }
                    }
                }
                carregando = false;
            }

            ColorirPendentes();
        }
        private void ColorirPendentes()
        {
            foreach (DataGridViewRow row in dgvClientes.Rows)
            {
                if (row.Cells["status"].Value != null &&
                    row.Cells["status"].Value.ToString() == "Pendente")
                {
                    row.DefaultCellStyle.BackColor = Color.DarkRed;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }

        private void txtPesquisarNome_TextChanged(object sender, EventArgs e)
        {
            CarregarClientes();
        }

        private void dtpDataInicial_ValueChanged(object sender, EventArgs e)
        {
            CarregarClientes();
        }

        private void dtpDataFinal_ValueChanged(object sender, EventArgs e)
        {
            CarregarClientes();
        }

        private void cmbPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarClientes();
        }

        private void dgvClientes_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (carregando) return;
            var row = dgvClientes.Rows[e.RowIndex];
            int id = Convert.ToInt32(row.Cells["Id"].Value);

            string coluna = dgvClientes.Columns[e.ColumnIndex].Name;

            switch (coluna)
            {
                case "NomeCliente":
                    AtualizarNome(id, row.Cells["NomeCliente"].Value.ToString());
                    break;


                case "totalPago":
                    AtualizarPagamentosMultiplo(id, row.Cells["totalPago"].Value?.ToString());
                    break;

                case "Pagamento":
                    AtualizarMetodo(id, row.Cells["Pagamento"].Value.ToString());
                    break;
            }

        }
        private void AtualizarNome(int id, string novoNome)
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE clientes SET NomeCliente = @Nome WHERE Id = @Id";
                    cmd.Parameters.AddWithValue("@Nome", novoNome);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void AtualizarMetodo(int id, string novoMetodo)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
        UPDATE pagamentos 
        SET Metodo = @Metodo 
        WHERE ClienteId = @Id";

            cmd.Parameters.AddWithValue("@Metodo", novoMetodo);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
        private void AtualizarPagamentosMultiplo(int id, string texto)
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();

            using var transaction = conn.BeginTransaction();

            // Apaga pagamentos antigos
            var cmdDelete = conn.CreateCommand();
            cmdDelete.Transaction = transaction;
            cmdDelete.CommandText = "DELETE FROM pagamentos WHERE ClienteId = @Id";
            cmdDelete.Parameters.AddWithValue("@Id", id);
            cmdDelete.ExecuteNonQuery();

            // Separar por +
            var partes = texto.Split('+');

            foreach (var parte in partes)
            {
                var dados = parte.Split(':');

                if (dados.Length == 2 &&
                    decimal.TryParse(dados[1],
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal valor))
                {
                    var cmdInsert = conn.CreateCommand();
                    cmdInsert.Transaction = transaction;
                    cmdInsert.CommandText = @"
INSERT INTO pagamentos (ClienteId, Metodo, Valor, Criado_em)
VALUES (@Id, @Metodo, @Valor, datetime('now'))";

                    cmdInsert.Parameters.AddWithValue("@Id", id);
                    cmdInsert.Parameters.AddWithValue("@Metodo", dados[0].Trim());
                    cmdInsert.Parameters.AddWithValue("@Valor", valor);

                    cmdInsert.ExecuteNonQuery();
                }
            }

            transaction.Commit();
        }

        private void carregarTotalGeral()
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT IFNULL(SUM(Valor),0) from pagamentos";

            decimal valorTotal = Convert.ToDecimal(cmd.ExecuteScalar());
            totalGeral.Text = $"Total Geral: R$ {valorTotal:N2}";
        }

        private void carregartotalPendente()
        {
            using var conn = DatabaseConnection.GetConnection();
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT IFNULL(SUM(Valor),0) FROM pagamentos where Metodo = 'Pendente'";

            decimal valorPendente = Convert.ToDecimal(cmd.ExecuteScalar());
            pendente.Text = $"Pendente: R$ {valorPendente:N2}";
        }
    }
}
