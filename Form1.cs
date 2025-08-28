namespace WinFormsApp1
{
    using WinFormsApp1.Operacoes;

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double numero1 = Convert.ToDouble(textBox1.Text);
            double numero2 = Convert.ToDouble(textBox2.Text);
            char operacao = Convert.ToChar(textBox3.Text);
            double resultado = Calculadora.Calcular(numero1, numero2, operacao);

            label2.Text += resultado.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
