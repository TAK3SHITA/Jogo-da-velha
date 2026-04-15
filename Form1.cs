using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JogoDaVelha
{
    public partial class Form1 : Form
    {
        bool turnoX = true;
        int jogadas = 0;

        public Form1()
        {
            InitializeComponent();
            AtualizarTurno();
        }

        private void CliqueBotao(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (btn.Text != "")
                return;

            if (turnoX)
                btn.Text = "X";
            else
                btn.Text = "O";

            jogadas++;
            VerificarVencedor();

            turnoX = !turnoX;
            AtualizarTurno();
        }

        private void AtualizarTurno()
        {
            if (turnoX)
                lblTurno.Text = "Turno: X";
            else
                lblTurno.Text = "Turno: O";
        }

        private void VerificarVencedor()
        {
            if (btn1.Text != "" && btn1.Text == btn2.Text && btn2.Text == btn3.Text)
                Vencedor(btn1.Text);
            else if (btn4.Text != "" && btn4.Text == btn5.Text && btn5.Text == btn6.Text)
                Vencedor(btn4.Text);
            else if (btn7.Text != "" && btn7.Text == btn8.Text && btn8.Text == btn9.Text)
                Vencedor(btn7.Text);

            else if (btn1.Text != "" && btn1.Text == btn4.Text && btn4.Text == btn7.Text)
                Vencedor(btn1.Text);
            else if (btn2.Text != "" && btn2.Text == btn5.Text && btn5.Text == btn8.Text)
                Vencedor(btn2.Text);
            else if (btn3.Text != "" && btn3.Text == btn6.Text && btn6.Text == btn9.Text)
                Vencedor(btn3.Text);

            else if (btn1.Text != "" && btn1.Text == btn5.Text && btn5.Text == btn9.Text)
                Vencedor(btn1.Text);
            else if (btn3.Text != "" && btn3.Text == btn5.Text && btn5.Text == btn7.Text)
                Vencedor(btn3.Text);

            else if (jogadas == 9)
                lblResultado.Text = "Empate!";
        }

        private void Vencedor(string jogador)
        {
            lblResultado.Text = "Vencedor: " + jogador;

            foreach (Control c in this.Controls)
            {
                if (c is Button && c.Name != "btnReset")
                    c.Enabled = false;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is Button && c.Name != "btnReset")
                {
                    c.Text = "";
                    c.Enabled = true;
                }
            }

            jogadas = 0;
            turnoX = true;
            lblResultado.Text = "";
            AtualizarTurno();
        }
    }
}