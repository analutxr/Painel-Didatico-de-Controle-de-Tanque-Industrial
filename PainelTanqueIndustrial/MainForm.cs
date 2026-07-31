using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PainelTanqueIndustrial
{
    public partial class MainForm : Form
    {
        private bool bombaLigada = false;
        private bool ventiladorLigado = false;
        private bool valvulaAberta = false;

        public MainForm()
        {
            InitializeComponent();
            AtualizarIndicadores();
            RegistrarEvento("Simulação iniciada.");
        }

        private void RegistrarEvento(string mensagem)
        {
            string horario = DateTime.Now.ToString("HH:mm:ss");
            lstEventos.Items.Insert(0, horario + " - " + mensagem);
        }

        private void AtualizarIndicadores()
        {
            lblStatusBomba.Text = bombaLigada
                ? "BOMBA: LIGADA" : "BOMBA: DESLIGADA";
            lblStatusBomba.BackColor = bombaLigada
                ? Color.LightGreen : Color.LightGray;

            lblStatusVentilador.Text = ventiladorLigado
                ? "VENTILADOR: LIGADO" : "VENTILADOR: DESLIGADO";
            lblStatusVentilador.BackColor = ventiladorLigado
                ? Color.LightGreen : Color.LightGray;

            lblStatusValvula.Text = valvulaAberta
                ? "VÁLVULA: ABERTA" : "VÁLVULA: FECHADA";
            lblStatusValvula.BackColor = valvulaAberta
                ? Color.LightSkyBlue : Color.LightGray;
        }

        private bool LerEntradas(out double temperatura, out double nivel)
        {
            temperatura = 0;
            nivel = 0;

            if (txtOperador.Text.Trim() == "")
            {
                MessageBox.Show("Informe o nome do operador.");
                txtOperador.Focus();
                return false;
            }

            if (!double.TryParse(txtTemperatura.Text, out temperatura))
            {
                MessageBox.Show("Digite uma temperatura numérica.");
                txtTemperatura.Focus();
                return false;
            }

            if (!double.TryParse(txtNivel.Text, out nivel))
            {
                MessageBox.Show("Digite um nível numérico.");
                txtNivel.Focus();
                return false;
            }

            if (temperatura < 0 || temperatura > 100)
            {
                MessageBox.Show("A temperatura deve estar entre 0 e 100 °C.");
                return false;
            }

            if (nivel < 0 || nivel > 100)
            {
                MessageBox.Show("O nível deve estar entre 0 e 100%.");
                return false;
            }

            return true;
        }

        private void AplicarRegrasAutomaticas(double temperatura, double nivel)
        {
            if (temperatura >= 70)
            {
                ventiladorLigado = true;
                lblCondicao.Text = "ATENÇÃO: temperatura alta.";
                lblCondicao.BackColor = Color.Orange;
            }
            else if (temperatura < 65)
            {
                ventiladorLigado = false;
                lblCondicao.Text = "Temperatura em faixa normal.";
                lblCondicao.BackColor = Color.LightGreen;
            }
            else
            {
                lblCondicao.Text = "Faixa de transição: estado mantido.";
                lblCondicao.BackColor = Color.Khaki;
            }

            if (nivel <= 20)
            {
                bombaLigada = true;
                valvulaAberta = false;
                RegistrarEvento("Nível baixo: bomba ligada e válvula fechada.");
            }
            else if (nivel >= 90)
            {
                bombaLigada = false;
                valvulaAberta = true;
                RegistrarEvento("Nível alto: bomba desligada e válvula aberta.");
            }

            AtualizarIndicadores();
        }

        void BtnProcessarClick(object sender, EventArgs e)
        {
            double temperatura;
            double nivel;

            if (!LerEntradas(out temperatura, out nivel))
                return;

            AplicarRegrasAutomaticas(temperatura, nivel);

            RegistrarEvento(
                "Operador " + txtOperador.Text +
                " processou T=" + temperatura + " °C e N=" + nivel + "%."
            );
        }

        void BtnLigarBombaClick(object sender, EventArgs e)
        {
            if (valvulaAberta)
            {
                MessageBox.Show("Feche a válvula antes de ligar a bomba.");
                return;
            }

            bombaLigada = true;
            AtualizarIndicadores();
            RegistrarEvento("Bomba ligada manualmente.");
        }

        void BtnDesligarBombaClick(object sender, EventArgs e)
        {
            bombaLigada = false;
            AtualizarIndicadores();
            RegistrarEvento("Bomba desligada manualmente.");
        }

        void BtnLigarVentiladorClick(object sender, EventArgs e)
        {
            ventiladorLigado = true;
            AtualizarIndicadores();
            RegistrarEvento("Ventilador ligado manualmente.");
        }

        void BtnDesligarVentiladorClick(object sender, EventArgs e)
        {
            ventiladorLigado = false;
            AtualizarIndicadores();
            RegistrarEvento("Ventilador desligado manualmente.");
        }

        void BtnAbrirValvulaClick(object sender, EventArgs e)
        {
            if (bombaLigada)
            {
                MessageBox.Show("Desligue a bomba antes de abrir a válvula.");
                return;
            }

            valvulaAberta = true;
            AtualizarIndicadores();
            RegistrarEvento("Válvula aberta manualmente.");
        }

        void BtnFecharValvulaClick(object sender, EventArgs e)
        {
            valvulaAberta = false;
            AtualizarIndicadores();
            RegistrarEvento("Válvula fechada manualmente.");
        }

        void BtnEmergenciaClick(object sender, EventArgs e)
        {
            bombaLigada = false;
            ventiladorLigado = false;
            valvulaAberta = false;

            lblCondicao.Text = "PARADA DE EMERGÊNCIA ACIONADA";
            lblCondicao.BackColor = Color.Red;
            lblCondicao.ForeColor = Color.White;

            AtualizarIndicadores();
            RegistrarEvento("Parada de emergência acionada.");
        }

        void BtnLimparClick(object sender, EventArgs e)
        {
            txtOperador.Clear();
            txtTemperatura.Clear();
            txtNivel.Clear();

            lblCondicao.Text = "Aguardando leituras...";
            lblCondicao.BackColor = SystemColors.Control;
            lblCondicao.ForeColor = Color.Black;

            txtOperador.Focus();
        }

        void BtnSairClick(object sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show(
                "Deseja encerrar a simulação?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resposta == DialogResult.Yes)
                Application.Exit();
        }
    }
}