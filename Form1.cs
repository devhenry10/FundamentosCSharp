using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Teste
{
    public partial class Frm_Teste : Form
    {

        int mes;  // declarando a variavel (mes) para guarda o numero do mes digitado 





        public Frm_Teste()
        {
            InitializeComponent();
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Quer encerrar o programa ? ", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();

            }






        }

        private void Pic_2026_Click(object sender, EventArgs e)
        {
            Frm_Mes tela2 = new Frm_Mes(); // trocando de tela ao clica a imagem
            tela2.Show();
            this.Hide();
            
        }

        private void Pic_Eleicoes_Click(object sender, EventArgs e)
        {
            Frm_Eleicoes tela4 = new Frm_Eleicoes(); // trocando de tela ao clica a imagem
            tela4.Show(); this.Hide();
        }

        private void Pic_Futebol_Click(object sender, EventArgs e)
        {
            Frm_Futebol tela3 = new Frm_Futebol(); // trocando de tela ao clica a imagem
            tela3.Show(); this.Hide(); 
        }

        private void Pic_Financiamento_Click(object sender, EventArgs e)
        {
            Frm_Financiamento tela5 = new Frm_Financiamento(); // trocando de tela ao clica a imagem
            tela5.Show(); this.Hide();
        }
    }
}
