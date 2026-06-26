using System.CodeDom;
using System.Numerics;
using calculadora.services;

namespace calculadora
{
    public partial class Form1 : Form
    {
        //variaveis
        double primeiroNumero = 0;
        double segundoNumero = 0;
        double resultado = 0;
        string operador;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //Principal---------------------------------------------------------
        private void buttonNumeroClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender; //pegando botao q esta sendo pressionado
            txtDisplay.Text += btn.Text; //display vai ser igual esse numero
        }
        private void buttonOperador_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            //vai tentar transoformar o primeiro numero em double
            if (double.TryParse(txtDisplay.Text, out double valor))
            {
                primeiroNumero = valor; //vai pegar o valor do display e colocar no primeiro numero
                operador = btn.Text; //operador e igual a o texto do botao apertado
                txtDisplay.Clear(); //vai limpar display

            }
        }
        private void buttonPontoClick(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains(","))
            {
                txtDisplay.Text += ",";
            }
        }

        private void buttonLimparClick(object sender, EventArgs e)
        {
            txtDisplay.Text = "";
        }

        private void buttonResultado(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operador))
            {
                MessageBox.Show("Escolha uma operação.");
                return;
            }

            if (double.TryParse(txtDisplay.Text, out double valor))
            {
                segundoNumero = Convert.ToDouble(valor);
            }

            switch (operador)
            {
                case "+":
                    resultado = primeiroNumero + segundoNumero;
                    break;

                case "-":
                    resultado = primeiroNumero - segundoNumero;
                    break;

                case "*":
                    resultado = primeiroNumero * segundoNumero;
                    break;

                case "÷":
                    if (segundoNumero == 0)
                    {
                        MessageBox.Show("Não é possível dividir por zero.");
                        return;
                    }
                    resultado = primeiroNumero / segundoNumero;
                    break;
            }

            txtDisplay.Text = resultado.ToString();
            primeiroNumero = resultado;
            segundoNumero = 0;
            operador = "";
        }

        //sen,cos,tan
        private void buttonSinClick(object sender, EventArgs e)
        {
            if(double.TryParse(txtDisplay.Text, out double valor))
            {
                double radiano = valor * Math.PI / 180;
                //double resultado = Math.Round(Math.Sin(radiano), 10);
                txtDisplay.Text = Math.Round(Math.Sin(radiano), 10).ToString();
            }
        }
        private void buttonCosClick(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double valor))
            {
                double radiano = valor * Math.PI / 180;
                //double resultado = Math.Round(Math.Sin(radiano), 10);
                txtDisplay.Text = Math.Round(Math.Cos(radiano), 10).ToString();
            }
        }
        private void buttonTanClick(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double valor))
            {
                double radiano = valor * Math.PI / 180;
                //double resultado = Math.Round(Math.Sin(radiano), 10);
                txtDisplay.Text = Math.Round(Math.Tan(radiano), 10).ToString();
            }
        }

        //ESPECIAIS 67 --------------------------------------------------------------
        private void buttonFatorialClick(object sender, EventArgs e)
        {
            if (int.TryParse(txtDisplay.Text, out int numero))
            {
                if (numero < 0)
                {
                    MessageBox.Show("O fatorial só é definido para números positivos.");
                    return;
                }

                BigInteger fatorial = 1;

                for (int i = 2; i <= numero; i++)
                {
                    fatorial *= i;
                }

                txtDisplay.Text = fatorial.ToString();
            }
            else
            {
                MessageBox.Show("Digite um número inteiro.");
            }
        }
        private void buttonConverterBinarioClick(object sender, EventArgs e)
        {
            if (int.TryParse(txtDisplay.Text, out int numero))
            {
                txtDisplay.Text = Convert.ToString(numero, 2); //converte o numero inteiro para uma string na base 2
            }
            else
            {
                MessageBox.Show("Digite um número inteiro.");
            }
        }
    }
}
