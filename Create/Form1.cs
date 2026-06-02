using MySql.Data.MySqlClient;

namespace Create
{
    public partial class Form1 : Form
    {
        string dataStr = "server=localhost;uid=root;password=;database=db_agenda;";
        
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            MySqlConnection conexao = new MySqlConnection(dataStr);
            string sql = "INSERT INTO contato (nome, email, telefone)" +
                         "VALUES (@nome, @email, @telefone);";
            MySqlCommand cmd = new MySqlCommand(sql, conexao);

            try
            {
                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@telefone", txtTelefone);

                conexao.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Dados cadastrados com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro de banco de dados: " + ex.Message);
                //falha
            }
            finally
            {
                conexao.Close();
            }
        }
    }
}
