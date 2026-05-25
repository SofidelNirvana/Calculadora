using System;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class CalculadoraForm : Form
    {
        
        private double _valorAnterior = 0;
        private string _operacionActual = string.Empty;
        private bool _esperaNuevaEntrada = true;

        public CalculadoraForm()
        {
            InitializeComponent();
            ConfigurarEventos();
            txtDisplay.Text = "0";
        }

        private void ConfigurarEventos()
        {
            btn0.Click += BtnNumero_Click;
            btn1.Click += BtnNumero_Click;
            btn2.Click += BtnNumero_Click;
            btn3.Click += BtnNumero_Click;
            btn4.Click += BtnNumero_Click;
            btn5.Click += BtnNumero_Click;
            btn6.Click += BtnNumero_Click;
            btn7.Click += BtnNumero_Click;
            btn8.Click += BtnNumero_Click;
            btn9.Click += BtnNumero_Click;

            
            btnSuma.Click += BtnOperador_Click;
            btnResta.Click += BtnOperador_Click;
            btnMultiplicacion.Click += BtnOperador_Click;
            btnDivision.Click += BtnOperador_Click;

          
            btnDecimal.Click += BtnDecimal_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            btnIgual.Click += BtnIgual_Click;
        }

        private void BtnNumero_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (_esperaNuevaEntrada)
            {
                txtDisplay.Clear();
                _esperaNuevaEntrada = false;
            }

            if (txtDisplay.Text == "0" && btn.Text == "0") return;
            if (txtDisplay.Text == "0") txtDisplay.Clear();

            txtDisplay.Text += btn.Text;
        }

        private void BtnDecimal_Click(object sender, EventArgs e)
        {
            if (_esperaNuevaEntrada)
            {
                txtDisplay.Text = "0";
                _esperaNuevaEntrada = false;
            }

            if (!txtDisplay.Text.Contains("."))
                txtDisplay.Text += ".";
        }

        private void BtnOperador_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            if (!string.IsNullOrEmpty(_operacionActual) && !_esperaNuevaEntrada)
            {
                EjecutarCalculo();
            }

            if (double.TryParse(txtDisplay.Text, out double valor))
                _valorAnterior = valor;

            _operacionActual = btn.Text;
            _esperaNuevaEntrada = true;
        }

        private void BtnIgual_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_operacionActual)) return;
            EjecutarCalculo();
            _operacionActual = string.Empty;
            _esperaNuevaEntrada = true;
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            _valorAnterior = 0;
            _operacionActual = string.Empty;
            _esperaNuevaEntrada = true;
            txtDisplay.Text = "0";
        }

        private void EjecutarCalculo()
        {
            if (!double.TryParse(txtDisplay.Text, out double valorActual))
            {
                MessageBox.Show("Entrada inválida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            double resultado = 0;

            switch (_operacionActual)
            {
                case "+": resultado = _valorAnterior + valorActual; break;
                case "-": resultado = _valorAnterior - valorActual; break;
                case "*": resultado = _valorAnterior * valorActual; break;
                case "/":
                    if (Math.Abs(valorActual) < 1e-10)
                    {
                        MessageBox.Show("No se puede dividir por cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    resultado = _valorAnterior / valorActual;
                    break;
            }

            txtDisplay.Text = resultado % 1 == 0 ? resultado.ToString("F0") : resultado.ToString("G10");
        }
    }
}