namespace JogoDaForcaDS
{
    partial class Jogo1P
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
            pictureBox1 = new PictureBox();
            btn_reset = new Button();
            btn_ranking = new Button();
            btn_appDie = new Button();
            lbl_tentativas = new Label();
            lbl_errosRestantes = new Label();
            lbl_dica = new Label();
            txt_Letra = new TextBox();
            btn_salvarTent = new Button();
            flpPalavra = new FlowLayoutPanel();
            btn_gerarPalavra = new Button();
            lbl_nome = new Label();
            txt_nome = new TextBox();
            btn_salvarNome = new Button();
            dataGridView1 = new DataGridView();
            btn_voltar = new Button();
            btn_pontuacao = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.forca0;
            pictureBox1.Location = new Point(30, 37);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(148, 222);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // btn_reset
            // 
            btn_reset.Font = new Font("Arial", 15F, FontStyle.Bold);
            btn_reset.Location = new Point(60, 286);
            btn_reset.Name = "btn_reset";
            btn_reset.Size = new Size(178, 51);
            btn_reset.TabIndex = 1;
            btn_reset.Text = "Reset";
            btn_reset.UseVisualStyleBackColor = true;
            btn_reset.Visible = false;
            btn_reset.Click += btn_reset_Click;
            // 
            // btn_ranking
            // 
            btn_ranking.Font = new Font("Arial", 15F, FontStyle.Bold);
            btn_ranking.Location = new Point(310, 286);
            btn_ranking.Name = "btn_ranking";
            btn_ranking.Size = new Size(178, 51);
            btn_ranking.TabIndex = 2;
            btn_ranking.Text = "Ranking";
            btn_ranking.UseVisualStyleBackColor = true;
            btn_ranking.Visible = false;
            btn_ranking.Click += btn_ranking_Click;
            // 
            // btn_appDie
            // 
            btn_appDie.Font = new Font("Arial", 15F, FontStyle.Bold);
            btn_appDie.Location = new Point(566, 286);
            btn_appDie.Name = "btn_appDie";
            btn_appDie.Size = new Size(178, 51);
            btn_appDie.TabIndex = 3;
            btn_appDie.Text = "Sair";
            btn_appDie.UseVisualStyleBackColor = true;
            btn_appDie.Visible = false;
            btn_appDie.Click += btn_appDie_Click;
            // 
            // lbl_tentativas
            // 
            lbl_tentativas.AutoSize = true;
            lbl_tentativas.Font = new Font("Segoe UI", 13F);
            lbl_tentativas.Location = new Point(247, 193);
            lbl_tentativas.Name = "lbl_tentativas";
            lbl_tentativas.Size = new Size(98, 25);
            lbl_tentativas.TabIndex = 4;
            lbl_tentativas.Text = "Tentativas: ";
            lbl_tentativas.Visible = false;
            // 
            // lbl_errosRestantes
            // 
            lbl_errosRestantes.AutoSize = true;
            lbl_errosRestantes.Font = new Font("Segoe UI", 13F);
            lbl_errosRestantes.Location = new Point(566, 193);
            lbl_errosRestantes.Name = "lbl_errosRestantes";
            lbl_errosRestantes.Size = new Size(137, 25);
            lbl_errosRestantes.TabIndex = 5;
            lbl_errosRestantes.Text = "Erros restantes: ";
            lbl_errosRestantes.Visible = false;
            // 
            // lbl_dica
            // 
            lbl_dica.AutoSize = true;
            lbl_dica.Font = new Font("Segoe UI", 13F);
            lbl_dica.Location = new Point(247, 234);
            lbl_dica.Name = "lbl_dica";
            lbl_dica.Size = new Size(55, 25);
            lbl_dica.TabIndex = 6;
            lbl_dica.Text = "Dica: ";
            lbl_dica.Visible = false;
            // 
            // txt_Letra
            // 
            txt_Letra.Font = new Font("Segoe UI", 12F);
            txt_Letra.Location = new Point(247, 141);
            txt_Letra.MaxLength = 1;
            txt_Letra.Name = "txt_Letra";
            txt_Letra.PlaceholderText = "Digite a letra:";
            txt_Letra.Size = new Size(241, 29);
            txt_Letra.TabIndex = 7;
            txt_Letra.Visible = false;
            txt_Letra.KeyPress += txt_Letra_KeyPress;
            // 
            // btn_salvarTent
            // 
            btn_salvarTent.Font = new Font("Segoe UI", 12F);
            btn_salvarTent.Location = new Point(566, 141);
            btn_salvarTent.Name = "btn_salvarTent";
            btn_salvarTent.Size = new Size(98, 29);
            btn_salvarTent.TabIndex = 8;
            btn_salvarTent.Text = "Salvar";
            btn_salvarTent.UseVisualStyleBackColor = true;
            btn_salvarTent.Visible = false;
            btn_salvarTent.Click += btn_salvarTent_Click;
            // 
            // flpPalavra
            // 
            flpPalavra.AutoSize = true;
            flpPalavra.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpPalavra.Location = new Point(247, 37);
            flpPalavra.Name = "flpPalavra";
            flpPalavra.Size = new Size(0, 0);
            flpPalavra.TabIndex = 9;
            // 
            // btn_gerarPalavra
            // 
            btn_gerarPalavra.Font = new Font("Segoe UI", 12F);
            btn_gerarPalavra.Location = new Point(325, 119);
            btn_gerarPalavra.Name = "btn_gerarPalavra";
            btn_gerarPalavra.Size = new Size(260, 51);
            btn_gerarPalavra.TabIndex = 10;
            btn_gerarPalavra.Text = "Gerar Palavra";
            btn_gerarPalavra.UseVisualStyleBackColor = true;
            btn_gerarPalavra.Visible = false;
            btn_gerarPalavra.Click += btn_gerarPalavra_Click;
            // 
            // lbl_nome
            // 
            lbl_nome.AutoSize = true;
            lbl_nome.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            lbl_nome.Location = new Point(247, 116);
            lbl_nome.Name = "lbl_nome";
            lbl_nome.Size = new Size(166, 25);
            lbl_nome.TabIndex = 11;
            lbl_nome.Text = "Digite seu nome: ";
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(419, 118);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(177, 23);
            txt_nome.TabIndex = 12;
            // 
            // btn_salvarNome
            // 
            btn_salvarNome.Font = new Font("Arial", 15F, FontStyle.Bold);
            btn_salvarNome.Location = new Point(310, 234);
            btn_salvarNome.Name = "btn_salvarNome";
            btn_salvarNome.Size = new Size(178, 51);
            btn_salvarNome.TabIndex = 13;
            btn_salvarNome.Text = "Salvar";
            btn_salvarNome.UseVisualStyleBackColor = true;
            btn_salvarNome.Click += btn_salvarNome_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(247, 74);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(364, 185);
            dataGridView1.TabIndex = 14;
            dataGridView1.Visible = false;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Arial", 15F, FontStyle.Bold);
            btn_voltar.Location = new Point(419, 310);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(178, 51);
            btn_voltar.TabIndex = 15;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Visible = false;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // btn_pontuacao
            // 
            btn_pontuacao.Font = new Font("Arial", 15F, FontStyle.Bold);
            btn_pontuacao.Location = new Point(212, 310);
            btn_pontuacao.Name = "btn_pontuacao";
            btn_pontuacao.Size = new Size(178, 51);
            btn_pontuacao.TabIndex = 16;
            btn_pontuacao.Text = "Pontuação";
            btn_pontuacao.UseVisualStyleBackColor = true;
            btn_pontuacao.Visible = false;
            btn_pontuacao.Click += btn_pontuacao_Click;
            // 
            // Jogo1P
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_pontuacao);
            Controls.Add(btn_voltar);
            Controls.Add(dataGridView1);
            Controls.Add(btn_salvarNome);
            Controls.Add(txt_nome);
            Controls.Add(lbl_nome);
            Controls.Add(btn_gerarPalavra);
            Controls.Add(flpPalavra);
            Controls.Add(btn_salvarTent);
            Controls.Add(txt_Letra);
            Controls.Add(lbl_dica);
            Controls.Add(lbl_errosRestantes);
            Controls.Add(lbl_tentativas);
            Controls.Add(btn_appDie);
            Controls.Add(btn_ranking);
            Controls.Add(btn_reset);
            Controls.Add(pictureBox1);
            Name = "Jogo1P";
            Text = "Jogo1P";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        internal PictureBox pictureBox1;
        internal Button btn_reset;
        internal Button btn_ranking;
        internal Button btn_appDie;
        internal Label lbl_tentativas;
        internal Label lbl_errosRestantes;
        internal Label lbl_dica;
        internal TextBox txt_Letra;
        internal Button btn_salvarTent;
        internal FlowLayoutPanel flpPalavra;
        internal Button btn_gerarPalavra;
        internal Label lbl_nome;
        internal TextBox txt_nome;
        internal Button btn_salvarNome;
        private DataGridView dataGridView1;
        internal Button btn_voltar;
        internal Button btn_pontuacao;
    }
}