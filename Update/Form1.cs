using MySql.Data.MySqlClient;
using System.Data;

namespace Update
{
    public partial class Form1 : Form
    {
        string tabela = "server=localhost;password=;uid=root;database=produto_db;";
        int id = -1;
        public Form1()
        {
            InitializeComponent();
        }

        private void btsSalvar_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(tabela);
            string sql = "INSERT INTO lojinha (produto, preco) VALUES (@produto, @preco)";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            try
            {
                cmd.Parameters.AddWithValue("produto", txtProduto.Text);
                cmd.Parameters.AddWithValue("preco", txtPreco.Text);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Produto cadastrado!");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
            AtualizarDGV();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AtualizarDGV();
        }
        private void AtualizarDGV()
        {
            MySqlConnection conn = new MySqlConnection(tabela);
            try
            {
                conn.Open();
                string sql = "SELECT * FROM lojinha";
                MySqlCommand adp = new MySqlCommand(sql, conn);

                DataTable tabelaLoja = new DataTable();
                MySqlDataAdapter adapter = new MySqlDataAdapter(adp);
                adapter.Fill(tabelaLoja);

                dgvProduto.DataSource = tabelaLoja;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvProduto_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtProduto.Text = dgvProduto.Rows[e.RowIndex].Cells["produto"].Value.ToString();
            txtPreco.Text = dgvProduto.Rows[e.RowIndex].Cells["preco"].Value.ToString();
            id = Convert.ToInt32(dgvProduto.Rows[e.RowIndex].Cells["id"].Value);
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            string sql = "UPDATE produto SET nome = @nome, preco = @preco" +
                         "WHERE id = @id;";

            MySqlConnection conn = new MySqlConnection(tabela);
            try
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", txtProduto.Text);
                cmd.Parameters.AddWithValue("@preco", txtPreco.Text);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string sql = "DELETE FROM lojinha WHERE id = @id;";
            MySqlConnection conn = new MySqlConnection(tabela);

            try
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            AtualizarDGV();
        }
    }
}
