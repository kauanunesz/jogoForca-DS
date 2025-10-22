using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Org.BouncyCastle.Bcpg.Attr.ImageAttrib;
using static System.Windows.Forms.DataFormats;
using JogoDaForcaDS.Properties;


namespace JogoDaForcaDS
{
    public partial class Jogo1P : Form
    {
        int erros = 0;
        int qtLetras;
        string palavra, dica, Player;
        HashSet<char> letrasTentadas = new HashSet<char>();
        string[] acentos = new string[] { "ç", "Ç", "á", "é", "í", "ó", "ú", "ý", "Á", "É", "Í", "Ó", "Ú", "Ý", "à", "è", "ì", "ò", "ù", "À", "È", "Ì", "Ò", "Ù", "ã", "õ", "ñ", "ä", "ë", "ï", "ö", "ü", "ÿ", "Ä", "Ë", "Ï", "Ö", "Ü", "Ã", "Õ", "Ñ", "â", "ê", "î", "ô", "û", "Â", "Ê", "Î", "Ô", "Û" };
        string[] semAcento = new string[] { "c", "C", "a", "e", "i", "o", "u", "y", "A", "E", "I", "O", "U", "Y", "a", "e", "i", "o", "u", "A", "E", "I", "O", "U", "a", "o", "n", "a", "e", "i", "o", "u", "y", "A", "E", "I", "O", "U", "A", "O", "N", "a", "e", "i", "o", "u", "A", "E", "I", "O", "U" };
        Image[] imgForca = new Image[8];
        Label[] labels;

        private void IniciarImagens()
        {
            for (int i = 0; i < imgForca.Length; i++)
            {
                imgForca[i] = (Image)Resources.ResourceManager.GetObject($"forca{i}");
            }
        }
        private void IniciarLabels()
        {
            flpPalavra.Controls.Clear();

            int baseFont = 36;
            if (palavra.Length > 8) baseFont = 28;
            if (palavra.Length > 12) baseFont = 22;
            if (palavra.Length > 16) baseFont = 18;

            labels = palavra.Select(c =>
            {
                var lbl = new Label
                {
                    Font = new Font("Arial", baseFont, FontStyle.Bold),
                    ForeColor = SystemColors.ActiveCaption,
                    Size = new Size(baseFont + 10, baseFont + 15),
                    Text = c == ' ' ? "-" : "_",
                    TextAlign = ContentAlignment.MiddleCenter
                };
                return lbl;
            }).ToArray();
            flpPalavra.Controls.AddRange(labels);
        }

        private void txt_Letra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((!char.IsLetter(e.KeyChar)) && (!char.IsControl(e.KeyChar)) && (!char.IsWhiteSpace(e.KeyChar)) && (e.KeyChar != '-'))
                e.Handled = true;
        }
        public Jogo1P()
        {
            InitializeComponent();
            IniciarImagens();
        }
        private void btn_appDie_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost; Database=jogoForca;Uid=root;Pwd=root;";
            using (MySqlConnection connection = new MySqlConnection(conexao))
            {
                try
                {
                    connection.Open();
                    string query = "truncate jogador";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex);
                }
            }
            Application.Exit();
        }

        private void btn_gerarPalavra_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost; Database=jogoForca;Uid=root;Pwd=root;";
            string query = "select palavra, dica from palavra order by rand() limit 1;";
            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    conn.Open();

                    MySqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string palavraBanco = reader["palavra"].ToString();
                        string dicaBanco = reader["dica"].ToString();
                        palavra = palavraBanco;
                        dica = dicaBanco;
                        qtLetras = palavra.Length;
                    }
                    else
                    {
                        MessageBox.Show("Erro ao carregar");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
            labels = new Label[qtLetras];
            IniciarLabels();
            btn_gerarPalavra.Visible = false;
            btn_salvarTent.Visible = txt_Letra.Visible = lbl_dica.Visible = lbl_errosRestantes.Visible = lbl_tentativas.Visible = true;
            lbl_errosRestantes.Text = $"Erros restantes: {7 - erros}";
            lbl_dica.Text = $"Dica: {dica}";
            pictureBox1.Image = imgForca[0];
        }

        private void btn_salvarTent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Letra.Text)) return;

            string letraDigitada = txt_Letra.Text.ToLower();
            bool acertou = false;

            if (letrasTentadas.Contains(Convert.ToChar(letraDigitada)))
            {
                MessageBox.Show("Você já tentou essa letra!");
                txt_Letra.Clear();
                return;
            }
            letrasTentadas.Add(Convert.ToChar(letraDigitada));

            for (int i = 0; i < acentos.Length; i++)
            {
                palavra = palavra.Replace(acentos[i], semAcento[i]);
            }

            for (int i = 0; i < palavra.Length; i++)
            {
                string letraPalavra = palavra[i].ToString().ToLower();
                if (letraPalavra == letraDigitada)
                {
                    labels[i].Text = palavra[i].ToString();
                    acertou = true;
                }
            }
            if (!acertou)
            {
                erros++;
                pictureBox1.Image = imgForca[Math.Min(erros, imgForca.Length - 1)];
                lbl_errosRestantes.Text = $"Erros restantes: {7 - erros}";
            }
            lbl_tentativas.Text = string.Join(" ", letrasTentadas
            .Where(c => !palavra.ToLower().Contains(c))
            .OrderBy(c => c));

            txt_Letra.Clear();
            txt_Letra.Focus();
            checarFinal();
        }

        private void checarFinal()
        {
            if (erros == 7)
            {
                string conexao = "Server=localhost; Database=jogoForca;Uid=root;Pwd=root;";
                string query = "UPDATE jogador SET qt_derrotas = qt_derrotas + 1 WHERE nm_jogador = @nome";
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    try
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@nome", Player);
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro: " + ex.Message);
                    }
                    MessageBox.Show($"Você perdeu. A resposta era {palavra}");
                    JogarNovamente();
                }
            }
            else if (labels.All(lbl => lbl.Text != "_"))
            {
                string conexao = "Server=localhost; Database=jogoForca;Uid=root;Pwd=root;";
                string query = "UPDATE jogador SET qt_vitorias = qt_vitorias + 1 WHERE nm_jogador = @nome";
                using (MySqlConnection conn = new MySqlConnection(conexao))
                {
                    try
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@nome", Player);
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro: " + ex.Message);
                    }
                    MessageBox.Show("Parabéns!! Você venceu!");
                    JogarNovamente();
                }
            }
        }
        private void JogarNovamente()
        {
            DialogResult msg = MessageBox.Show("Deseja jogar novamente?", "Diálogo", MessageBoxButtons.YesNo);
            if (msg == DialogResult.Yes)
            {
                resetar();
            }
            else
            {
                Application.Exit();
            }
        }
        private void resetar()
        {
            erros = 0;
            palavra = "";
            dica = "";
            qtLetras = 0;
            flpPalavra.Controls.Clear();
            lbl_tentativas.Text = "Tentativas erradas: ";
            lbl_errosRestantes.Text = $"Erros restantes: {7 - erros}";
            lbl_dica.Text = "Dica: ";
            txt_Letra.Clear();
            pictureBox1.Image = imgForca[0];
            btn_gerarPalavra.Visible = true;
            btn_salvarTent.Visible = false;
            txt_Letra.Visible = false;
            lbl_dica.Visible = false;
            lbl_errosRestantes.Visible = false;
            lbl_tentativas.Visible = false;
            letrasTentadas.Clear();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            resetar();
        }

        private void btn_salvarNome_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost;Database=jogoForca;Uid=root;Pwd=root;";
            Player = txt_nome.Text.Trim();
            if (string.IsNullOrEmpty(Player))
            {
                MessageBox.Show("Digite um nome antes de continuar!");
                return;
            }

            using (MySqlConnection con = new MySqlConnection(conexao))
            {
                con.Open();
                string queryCheck = "SELECT COUNT(*) FROM jogador WHERE nm_jogador = @nome";
                MySqlCommand cmdCheck = new MySqlCommand(queryCheck, con);
                cmdCheck.Parameters.AddWithValue("@nome", Player);
                int qtPlayers = Convert.ToInt32(cmdCheck.ExecuteScalar());

                if (qtPlayers > 0)
                {
                    MessageBox.Show("Jogador já cadastrado! Continue jogando :)");
                }
                else
                {
                    try
                    {
                        string queryInsert = "INSERT INTO jogador (nm_jogador, qt_vitorias, qt_derrotas) VALUES (@nome, 0, 0)";
                        MySqlCommand cmdInsert = new MySqlCommand(queryInsert, con);
                        cmdInsert.Parameters.AddWithValue("@nome", Player);
                        cmdInsert.ExecuteNonQuery();

                        MessageBox.Show("Cadastro realizado com sucesso!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao cadastrar: " + ex.Message);
                    }
                }
                txt_nome.Visible = lbl_nome.Visible = btn_salvarNome.Visible = false;
                btn_ranking.Visible = btn_reset.Visible = btn_gerarPalavra.Visible = btn_appDie.Visible = pictureBox1.Visible = btn_gerarPalavra.Visible =  true;
            }
        }

        private void btn_ranking_Click(object sender, EventArgs e)
        {
            btn_pontuacao.Visible = btn_voltar.Visible = true;
            btn_salvarTent.Visible = txt_Letra.Visible = lbl_dica.Visible = lbl_errosRestantes.Visible = lbl_tentativas.Visible = btn_reset.Visible = btn_ranking.Visible = btn_appDie.Visible = btn_gerarPalavra.Visible = false;
            flpPalavra.Controls.Clear();
        }

        private void btn_pontuacao_Click(object sender, EventArgs e)
        {
            string conexao = "Server=localhost; Database=jogoForca;Uid=root;Pwd=root;";
            string query = "SELECT ROW_NUMBER() OVER(ORDER BY qt_vitorias desc) AS Posição, nm_jogador as Jogador, qt_vitorias as Vitórias, qt_derrotas as Derrotas FROM jogador Order By nm_jogador Desc;";
            using (MySqlConnection conn = new MySqlConnection(conexao))
            {
                try
                {
                    conn.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.Visible = true;
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro: " + ex.Message);
                }
            }
        }

        private void btn_voltar_Click(object sender, EventArgs e)
        {
            txt_nome.Visible = lbl_nome.Visible = btn_salvarNome.Visible = btn_pontuacao.Visible = btn_voltar.Visible = dataGridView1.Visible = false;
            btn_ranking.Visible = btn_reset.Visible = btn_gerarPalavra.Visible = btn_appDie.Visible = pictureBox1.Visible = true;
        }
    }
}