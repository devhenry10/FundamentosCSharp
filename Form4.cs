using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Teste
{
    public partial class Frm_Eleicoes : Form
    {
        int idade;
        int cont_Facul, cont_Obrigatorio, cont_total;


        public Frm_Eleicoes()
        {
            InitializeComponent();
        }

        private void Btn_Voltar_Click(object sender, EventArgs e)
        {
            Frm_Teste telamenu = new Frm_Teste();
            telamenu.Show();
            this.Hide();
        }

        private void Txt_Idade_TextChanged(object sender, EventArgs e)
        {

        }

        private void Txt_Idade_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar)&& !char.IsControl(e.KeyChar))
            {
               e.Handled = true;
                MessageBox.Show("Somente Numeros !!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (e.KeyChar == 13)
            {
                if (Txt_Idade.Text != "" )
                {

                    idade = int.Parse(Txt_Idade.Text);


                    if (idade < 16)
                    {
                        MessageBox.Show("Você Não Tem Idade Para Votar!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        Txt_Idade.Text = "";   
                        Txt_Idade.Focus();

                    }

                    else if (idade == 16 | idade ==17)
                    {
                        MessageBox.Show("Voto Facultativo!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cont_Facul++;
                        Txt_Idade.Clear();
                        Txt_Idade.Focus();
                        Lbl_Total_Votos_Facultativos.Text = cont_Facul.ToString();
                    }

                    else if (idade >70)
                    {
                        MessageBox.Show("Voto Facultativo!!!\"", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cont_Facul++;
                        Txt_Idade.Clear();
                        Txt_Idade.Focus();
                        Lbl_Total_Votos_Facultativos.Text =cont_Facul.ToString();
                    }
                    else if (idade >=18)
                    {
                        MessageBox.Show("Voto Obrigatorio!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cont_Obrigatorio++;
                        Txt_Idade.Clear();
                        Txt_Idade.Focus();
                        Lbl_Total_Votos_Obrigatorios.Text = cont_Obrigatorio.ToString();


                    }
                    cont_total = cont_Obrigatorio + cont_Facul;
                    Lbl_Total_Eleitores2.Text=cont_total.ToString();

                    
                }
                else
                {
                    MessageBox.Show("Por favor, digite uma idade!",
                        "Campo Vazio",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Txt_Idade.Focus();
                }


            }




        }

    }
}
