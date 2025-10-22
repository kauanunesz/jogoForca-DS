namespace JogoDaForcaDS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_1P_Click(object sender, EventArgs e)
        {
            Jogo1P jogo1P = new Jogo1P();
            this.Hide();
            jogo1P.ShowDialog();
        }
    }
}
