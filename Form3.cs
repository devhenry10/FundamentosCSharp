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
    public partial class Frm_Futebol : Form
    {
        string nome; // declarando a variavel para guarda nomes
        int idade, cont_insc, cont_infan, cont_juv, cont_jr, cont_prof; // declarando as variaveis (int) que guarda so numeros 



        public Frm_Futebol()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {


        }

        private void Btn_Voltar_Click(object sender, EventArgs e)
        {
            Frm_Teste telamenu = new Frm_Teste();
            telamenu.Show();
            this.Hide();
        }

        private void Txt_Nome_TextChanged(object sender, EventArgs e)
        {

        }

        private void Txt_Nome_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsSeparator(e.KeyChar))

            {
                e.Handled = true; // (e) variavel que guardo o numero precionado e (hadled) mostra se tecla pressionada foi um numero

                MessageBox.Show("Digite Apenas Letras", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
            if (e.KeyChar == 13) // aceitando o ENTER
            {
                if (Txt_Nome.TextLength >= 2 && !string.IsNullOrWhiteSpace(Txt_Nome.Text)) // condição para  ter 2 ou mais letras  e não aceita espaços
                {
                    Txt_Nome.Text = Txt_Nome.Text.Trim(); // tirando os espaços em branco



                    nome = Txt_Nome.Text; // variavel recebe o nome digitado 

                    Txt_Nome.Enabled = false; //desativando a digitação do nome 

                    Txt_Idade.Enabled = true; // ativando a idade dentro do IF
                    Txt_Idade.Focus();  // para o cursor ir para barra de texto de idade 

                }
                else // caso contrario se o nome nao for digitado 
                {
                    MessageBox.Show("Voce Não Digitou o Nome do Jogador(a) !!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }




            }
        }

        private void Txt_Idade_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;

                MessageBox.Show("Digite Apenas Numeros", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            if (e.KeyChar == 13) // aceitando o ENTER
            {
                if (Txt_Idade.TextLength == 0 || string.IsNullOrWhiteSpace(Txt_Idade.Text))
                {
                    MessageBox.Show("Você Não Digitou a Idade!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                idade = int.Parse(Txt_Idade.Text);
                Txt_Idade.Enabled = false;

                if (idade > 5 && idade <= 10) // condição para aceitar jogadores em sua categoria 
                {

                    MessageBox.Show("Parabéns " + nome + "Voce Está Dentro da Categoria Infantil !!!", " Clube de Futebol", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cont_infan++; // variavel infantil e o (++) faz contar 1 em 1 
                    Lbl_Total_Infantil.Text = cont_infan.ToString(); // mostrando a contagem (tostring) conversão de um valor para texto // do (int) numeoros ou valor  para (string) texto


                }

                else if (idade > 10 && idade <= 15) // condição para aceitar jogadores em sua categoria
                {

                    MessageBox.Show("Parabéns " + nome + "Voce Está Dentro da Categoria Juvenil !!!", " Clube de Futebol", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cont_juv++; // variavel infantil e o (++) faz contar 1 em 1 
                    Lbl_Total_Juvenil.Text = cont_juv.ToString(); // mostrando a contagem (tostring) conversão de um valor para texto // do (int) numeoros ou valor  para (string) texto

                }
                else if (idade > 15 && idade <= 20) // condição para aceitar jogadores em sua categoria
                {
                    MessageBox.Show("Parabéns " + nome + "Voce Está Dentro da Categoria Junior !!!", " Clube de Futebol", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cont_jr++; // variavel infantil e o (++) faz contar 1 em 1 
                    Lbl_Total_Junior.Text = cont_jr.ToString(); // mostrando a contagem (tostring) conversão de um valor para texto // do (int) numeoros ou valor  para (string) texto

                }
                else if (idade > 20 && idade <= 51) // condição para aceitar jogadores em sua categoria
                {

                    MessageBox.Show("Parabéns " + nome + "Voce Está Dentro da Categoria Profissional !!!", " Clube de Futebol", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    cont_prof++; // variavel infantil e o (++) faz contar 1 em 1 
                    Lbl_Total_Profissional.Text = cont_prof.ToString(); // mostrando a contagem (tostring) conversão de um valor para texto // do (int) numeoros ou valor  para (string) texto

                }



                else // caso contrario, para todas as outras idades que estão fora das categorias 
                {
                    MessageBox.Show(nome + " Voce não está dentro de nenhum Clube de futebol", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                Txt_Idade.Clear(); // limpar a idade 

                Txt_Nome.Clear(); //Limpar o Nome do Jogador 
                Txt_Nome.Enabled = true; // Ativação do text do Nome
                Txt_Nome.Focus(); // Posicionando o cursor para proximo Jogador 
                Txt_Idade.Enabled = false; // desativando a idade de novo

                cont_insc = cont_infan + cont_prof + cont_jr + cont_juv; // somando tudo para inscritossss
                Lbl_Total_Inscritos.Text = cont_insc.ToString();  //conversão de um valor para texto




            }
        }

    }







}
    




