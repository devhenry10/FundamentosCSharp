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
    public partial class Frm_Mes : Form
    {
        int mes;

        public Frm_Mes()
        {
            InitializeComponent();
            this.ActiveControl = Txt_Mes; // cursor amostra 
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Btn_Voltar_Click(object sender, EventArgs e)
        {
            Frm_Teste telamenu = new Frm_Teste();
            telamenu.Show();
            this.Hide();
        }

        private void Txt_Mes_KeyPress(object sender, KeyPressEventArgs e)
        {





        }















        private void __Enter(object sender, EventArgs e)
        {

        }

        private void Txt_Mes_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void Lbl_Mes_Click(object sender, EventArgs e)
        {

        }

        private void Txt_Mes_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar)) //condição do (if) que faz so aceita so numero na barra de texto - (e) variavel que guarda o que foi pressionado 
            {
                e.Handled = true; // (e) variavel que guardo o numero precionado e (hadled) mostra se tecla pressionada foi um numero

                MessageBox.Show("Somente Números !!!", "Aviso !!!", MessageBoxButtons.OK, MessageBoxIcon.Error); // caixa de msg para erros / avisos

            }


            if (e.KeyChar == 13) // condiçao do uso da tecla ENTER (cada tecla tem um numero o 13 e da tecla ENTER
            {
                if (Txt_Mes.Text != null) // condiçao para verificar se foi digitado um numero (!= significa diferente) 
                {

                    try
                    {
                        mes = int.Parse(Txt_Mes.Text); // variavel esta recebendo o numero da (textbox)  de forma convertida que foi de (string para int)


                        if (mes == 1 | mes == 01)
                        {
                            Lbl_Mes.Text = "Janeiro";
                        }
                        else if (mes == 2 | mes == 02)
                        {
                            Lbl_Mes.Text = "Fevereiro";
                        }
                        else if (mes == 3 | mes == 03)
                        {
                            Lbl_Mes.Text = "Março";
                        }
                        else if (mes == 4 | mes == 04)
                        {
                            Lbl_Mes.Text = "Abril";
                        }
                        else if (mes == 5 | mes == 05)
                        {
                            Lbl_Mes.Text = "Maio";
                        }
                        else if (mes == 6 | mes == 06)
                        {
                            Lbl_Mes.Text = "Junho";
                        }
                        else if (mes == 7 | mes == 07)
                        {
                            Lbl_Mes.Text = "Julho";
                        }
                        else if (mes == 8 | mes == 08)
                        {
                            Lbl_Mes.Text = "Agosto";
                        }
                        else if (mes == 9 | mes == 09)
                        {
                            Lbl_Mes.Text = "Setembro";
                        }
                        else if (mes == 10)
                        {
                            Lbl_Mes.Text = "Outubro";
                        }
                        else if (mes == 11)
                        {
                            Lbl_Mes.Text = "Novembro";
                        }
                        else if (mes == 12)
                        {
                            Lbl_Mes.Text = "Dezembro";
                        }
                        else
                        {
                            MessageBox.Show("Mês Inválido!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Lbl_Mes.Text = "2026";
                        }




                    }
                    catch
                    {
                        MessageBox.Show("Mês inválido!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
            }
        }

        private void Txt_Mes_TextChanged_1(object sender, EventArgs e)
        {
            if (Txt_Mes.Text == "") //  quando apaga tudo volta 2026
            {
                Lbl_Mes.Text = "2026";
            }
        }
    }
}
        
   

