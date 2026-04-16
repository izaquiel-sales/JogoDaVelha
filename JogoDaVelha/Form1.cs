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
        private bool _vezDoX = true;
       
        private int _jogadas = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void BotaoGrid_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;
            if (botaoClicado.Text != "") return;
            botaoClicado.Text = _vezDoX ? "X" : "O";
            _jogadas++;
            // Verifica se essa jogada fez alguém ganhar
            if (VerificarVencedor())
            {
                // Mostra a mensagem com o vencedor da rodada
                string vencedor = _vezDoX ? "X" : "O";
                MessageBox.Show($"Fim de jogo! O jogador {vencedor} venceu!", "Temos um Vencedor",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                ZerarTabuleiro(); // Limpa a tela para a próxima partida
            }
            // Se ninguém ganhou e já foram 9 jogadas, então deu velha!
            else if (_jogadas == 9)
            {
                MessageBox.Show("Deu Velha! O jogo empatou.", "Empate", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                ZerarTabuleiro();
            }
            // Se ninguém ganhou e ainda tem espaço, passa a vez para o outro
            else
            {
                _vezDoX = !_vezDoX; // Inverte: se era true vira false, se era false vira true
                lblVez.Text = $"Vez do Jogador: {(_vezDoX ? "X" : "O")}";
            }
        }

      
        // Método que checa todas as 8 possibilidades de vitória
        private bool VerificarVencedor()
        {
            // Verificação das 3 Linhas horizontais
            if (ChecarTrinca(btn1, btn2, btn3)) return true;
            if (ChecarTrinca(btn4, btn5, btn6)) return true;
            if (ChecarTrinca(btn7, btn8, btn9)) return true;
            // Verificação das 3 Colunas verticais
            if (ChecarTrinca(btn1, btn4, btn7)) return true;
            if (ChecarTrinca(btn2, btn5, btn8)) return true;
            if (ChecarTrinca(btn3, btn6, btn9)) return true;
            // Verificação das 2 Diagonais
            if (ChecarTrinca(btn1, btn5, btn9)) return true;
            if (ChecarTrinca(btn3, btn5, btn7)) return true;
            // Se não fechou nenhuma trinca, retorna falso
            return false;
        }
  

// Método auxiliar que recebe 3 botões e verifica se os 3 têm o mesmo texto (e não estão vazios)
private bool ChecarTrinca(Button b1, Button b2, Button b3)
        {
            // Se o primeiro botão estiver vazio, já sabemos que não tem trinca aqui
            if (b1.Text == "") return false;
            // Retorna verdadeiro apenas se B1 for igual a B2 E B2 for igual a B3
            return (b1.Text == b2.Text && b2.Text == b3.Text);
        }
        // Evento de clique do botão Reiniciar
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            ZerarTabuleiro();
        }
        // Método que limpa todos os botões e reseta as variáveis
        private void ZerarTabuleiro()
        {
            // Limpamos o texto de todos os botões manualmente
            btn1.Text = ""; btn2.Text = ""; btn3.Text = "";
            btn4.Text = ""; btn5.Text = ""; btn6.Text = "";
            btn7.Text = ""; btn8.Text = ""; btn9.Text = "";
            // Reseta para o jogador X começar de novo e zera a contagem
            _vezDoX = true;
            _jogadas = 0;
            lblVez.Text = "Vez do Jogador: X";

        }
    }
}
