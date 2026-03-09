using dsHairSystem.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace dsHairSystem
{
    public partial class AdicionarServico : Form
    {
        public AdicionarServico()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void AdicionarServico_Load(object sender, EventArgs e)
        {
            CarregarServicos();
        }

        private void dgvServicos_CellClick1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvServicos.Columns[e.ColumnIndex].Name == "Excluir")
            {
                int id = Convert.ToInt32(dgvServicos.Rows[e.RowIndex].Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "Deseja realmente excluir esse serviço?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                using (var conn = DatabaseConnection.GetConnection())
                {
                    conn.Open();

                    string sql = "DELETE FROM Servicos WHERE Id = @Id";

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                CarregarServicos();
            }
        }
        private void CarregarServicos()
        {
            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string sql = "SELECT Id, nome AS NomeServico, profissional AS Profissional FROM Servicos";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;

                    using (var reader = cmd.ExecuteReader())
                    {
                        dgvServicos.Rows.Clear();

                        while (reader.Read())
                        {
                            dgvServicos.Rows.Add(
                                reader["Id"],
                                reader["NomeServico"],
                                reader["Profissional"]
                            );
                        }
                    }
                }
            }
        }


        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtProfissional_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnAdicionarServico.PerformClick();
            }
        }

        private void btnAdicionarServico_Click_1(object sender, EventArgs e)
        {
            string nomeServico = txtNomeServico.Text.Trim();
            string profissional = txtProfissional.Text.Trim();

            // 1️⃣ Validação
            if (string.IsNullOrWhiteSpace(nomeServico) ||
                string.IsNullOrWhiteSpace(profissional))
            {
                MessageBox.Show("Preencha o nome do serviço e da profissional.",
                                "Atenção",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            using (var conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                // 2️⃣ Verificar se já existe (evita duplicado)
                string verificaSql = @"SELECT COUNT(*) 
                               FROM Servicos 
                               WHERE nome = @NomeServico 
                               AND profissional = @Profissional";

                using (var verificaCmd = conn.CreateCommand())
                {
                    verificaCmd.CommandText = verificaSql;
                    verificaCmd.Parameters.AddWithValue("@NomeServico", nomeServico);
                    verificaCmd.Parameters.AddWithValue("@Profissional", profissional);

                    long existe = (long)verificaCmd.ExecuteScalar();

                    if (existe > 0)
                    {
                        MessageBox.Show("Esse serviço já está cadastrado para essa profissional.",
                                        "Aviso",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                        return;
                    }
                }

                // 3️⃣ Inserir no banco
                string insertSql = @"INSERT INTO Servicos (nome, profissional, criado_em)
                             VALUES (@NomeServico, @Profissional, @CriadoEm)";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = insertSql;
                    cmd.Parameters.AddWithValue("@NomeServico", nomeServico);
                    cmd.Parameters.AddWithValue("@Profissional", profissional);
                    cmd.Parameters.AddWithValue("@CriadoEm", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
            }

            // 4️⃣ Limpar campos
            txtNomeServico.Clear();
            txtProfissional.Clear();

            txtNomeServico.Focus();

            // 5️⃣ Atualizar grid
            CarregarServicos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
