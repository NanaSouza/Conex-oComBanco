using MySql.Data.MySqlClient;
using System.Data;

namespace READ
{
    public partial class Form1 : Form
    {
        string escola = "server=localhost;uid=root;password=;database=escola_db;";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(escola);
            string sql = "INSERT INTO aluno (nome, email) VALUES (@nome, @email)";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            try
            {
                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Aluno cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao executar banco" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
        }
        private void AtualizarGrid()
        {
            MySqlConnection conn = new MySqlConnection(escola);
            try
            {
                conn.Open();
                string sql = "SELECT * FROM aluno";
                MySqlCommand adp = new MySqlCommand(sql, conn);

                DataTable tabelaAluno = new DataTable();
                MySqlDataAdapter adapter = new MySqlDataAdapter(adp);
                adapter.Fill(tabelaAluno);

                dataGridView1.DataSource = tabelaAluno;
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
    }
}
