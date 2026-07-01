using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Projeto_Teste
{
    public partial class Frm_Financiamento : Form
    {


        // Contadores
        int totalAtendidos = 0;
        int totalBloqueados = 0;
        int totalLiberados = 0;
        int totalCashBack = 10;


        double clienteRenda = 0;
        double clienteValorCompra = 0;
       
        string clienteNome = "";
        


        public Frm_Financiamento()
        {
            InitializeComponent();

            // Estado inicial: renda e valor da compra desativados e botão Alterar oculto
            Txt_Renda.Enabled = false;
            Txt_Valor_Compra.Enabled = false;
            Btn_Alterar.Visible = false;

            // Limite do nome
            Txt_Nome.MaxLength = 80;

            // Vincular eventos
            Txt_Nome.KeyPress += Txt_Nome_KeyPress;
            Txt_Renda.KeyPress += Txt_Renda_KeyPress;
            Txt_Valor_Compra.KeyPress += Txt_Valor_Compra_KeyPress;
            Btn_Alterar.Click += Btn_Alterar_Click;

            // Inicializar labels de contagem
            Lbl_Total_Atendidos.Text = totalAtendidos.ToString();
            Lbl_Total_Bloqueados.Text = totalBloqueados.ToString();
            Lbl_Total_Liberados.Text = totalLiberados.ToString();
            Lbl_CashBack2.Text = totalCashBack.ToString(); 
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Btn_Voltar_Click(object sender, EventArgs e)
        {
            Frm_Teste telamenu = new Frm_Teste();
            telamenu.Show();
            this.Hide();
        }

        // Tratamento do campo Nome
        private void Txt_Nome_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir teclas de controle (backspace, etc.) e espaço
            if (char.IsControl(e.KeyChar) || e.KeyChar == ' ')
            {
                
               
                    
                



                // Se for Enter, processar a confirmação do nome
                if (e.KeyChar == (char)Keys.Enter)
                {
                                        e.Handled = true; // evitar 
                    Txt_Nome.Text = Txt_Nome.Text.TrimStart();
                    ConfirmarNome();
                    return;
                   
                }

                // permitir outras teclas de controle
                return;
            }

            // Aceitar apenas letras
            if (!char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Só é permitido digitar letras.", "Entrada Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // permitir a tecla normalmente
        }

        private void ConfirmarNome()
        {
            string texto = Txt_Nome.Text ?? string.Empty;
            // Remover espaços em branco das extremidades e também compressão de múltiplos espaços
            string trim = texto.Trim();

            // Verificar mínimo de 2 caracteres e não aceitar somente espaços
            if (string.IsNullOrWhiteSpace(trim) || trim.Length < 2)
            {
                MessageBox.Show("Você Não Digitou o Nome do Cliente.", "Nome Inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Txt_Nome.Focus();
                return;
            }

            // Guardar na memória
            clienteNome = System.Text.RegularExpressions.Regex.Replace(trim, "\u00A0", " ").Trim();

            // Desativar onde foi digitado o nome
            Txt_Nome.Enabled = false;

            // Ativar a renda e posicionar o cursor
            Txt_Renda.Enabled = true;
            Txt_Renda.Focus();

            // Mostrar botão Alterar
            Btn_Alterar.Visible = true;
        }

        // Botão Alterar: ativa o nome e posiciona o cursor para edição
        private void Btn_Alterar_Click(object sender, EventArgs e)
        {
            Txt_Nome.Enabled = true;
            Txt_Nome.Focus();
        }

        // Tratamento do campo Renda
        private void Txt_Renda_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Enquanto estiver editando renda, esconder o botão Alterar
            Btn_Alterar.Visible = false;

            // Permitir teclas de controle
            if (char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    ConfirmarRenda();
                    return;
                }

                return;
            }

            // Permitir vírgula e ponto como separadores decimais
            if (e.KeyChar == ',' || e.KeyChar == '.')
            {
                return;
            }

            // Aceitar apenas números
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Só é permitido digitar números.", "Entrada Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void ConfirmarRenda()
        {
            string texto = Txt_Renda.Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(texto))
            {
                MessageBox.Show("Você Não Digitou a Renda.", "Renda Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Txt_Renda.Focus();
                return;
            }

            // Normalizar separador decimal: aceitar '.' ou ','
            string normalizado = texto.Trim().Replace('.', ',');

            // Tentar converter para decimal considerando cultura pt-BR
            if (!double.TryParse(normalizado, NumberStyles.Number, CultureInfo.GetCultureInfo("pt-BR"), out double renda))
            {
                MessageBox.Show("Você Não Digitou a Renda.", "Renda Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Txt_Renda.Clear();
                Txt_Renda.Focus();
                return;
            }

            // Guardar na memória
            clienteRenda = renda;

            // Aplicar o formato de moeda com 2 casas decimais
            Txt_Renda.Text = clienteRenda.ToString("c2", CultureInfo.GetCultureInfo("pt-BR"));

            // Validar faixa: mínimo 600 e máximo 15000
            if (clienteRenda < 600 || clienteRenda > 15000)
            {
                MessageBox.Show("Valor de Renda Incompatível.", "Renda Fora da Faixa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Txt_Renda.Clear();
                Txt_Renda.Focus();
                return;
            }

            // Desativar a renda
            Txt_Renda.Enabled = false;

            // Ativar o Valor da Compra e posicionar o cursor
            Txt_Valor_Compra.Enabled = true;
            Txt_Valor_Compra.Focus();
        }

        // Tratamento do campo Valor da Compra
        private void Txt_Valor_Compra_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Enquanto estiver editando o valor da compra, esconder o botão Alterar
            Btn_Alterar.Visible = false;

            // Permitir teclas de controle
            if (char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    ConfirmarValorCompra();
                    return;
                }

                return;
            }

            // Permitir vírgula e ponto como separadores decimais
            if (e.KeyChar == ',' || e.KeyChar == '.')
            {
                return;
            }

            // Aceitar apenas números
            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Só é permitido digitar números.", "Entrada Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private void ConfirmarValorCompra()
        {
            try
            {
                string texto = Txt_Valor_Compra.Text.Trim();

                if (string.IsNullOrWhiteSpace(texto)) // vendo se esta vazio 
                {
                    MessageBox.Show("Informe o valor da compra.",
                        "Valor Inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Txt_Valor_Compra.Focus();
                    return;
                }

                double valorCompra; //declarando variavel

                if (!double.TryParse(
                        texto,
                        NumberStyles.Number,
                        CultureInfo.GetCultureInfo("pt-BR"),
                        out valorCompra))
                {
                    MessageBox.Show("Digite um valor válido. Exemplo: 150,50", 
                        "Erro de Digitação", // condição para valor valido
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    Txt_Valor_Compra.Clear(); //resetando
                    Txt_Valor_Compra.Focus(); //resetando
                    return;
                }

                if (valorCompra < 100) // valor menor condição
                {
                    MessageBox.Show("Valor mínimo da compra é R$ 100,00",
                        "Valor Inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Txt_Valor_Compra.Focus(); //resetando
                    return;
                }

                clienteValorCompra = valorCompra;

                Txt_Valor_Compra.Text = clienteValorCompra.ToString("C2", CultureInfo.GetCultureInfo("pt-BR")); 
                Txt_Valor_Compra.Enabled = false;
                 
                totalAtendidos++; //contagem

                if (clienteValorCompra > clienteRenda)
                {
                    totalBloqueados++;//contagem
                    MessageBox.Show("Bloqueado(a)!!!", "Status", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    MessageBox.Show($"{clienteNome}, sua compra está acima da sua Renda.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Txt_Valor_Compra.Enabled = true;
                    Txt_Valor_Compra.Focus(); //resetando
                }
                else
                {
                    totalLiberados++;
                    //  Cashback só conta quando LIBERADO
                    totalCashBack--; //contagem
                    MessageBox.Show("Liberado(a)!!!", "Status", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show($"Parabéns {clienteNome}, desejando Boas Compras!!!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Atualizar todos os contadores
                Lbl_Total_Atendidos.Text = totalAtendidos.ToString();
                Lbl_Total_Bloqueados.Text = totalBloqueados.ToString();
                Lbl_Total_Liberados.Text = totalLiberados.ToString();
                if (totalCashBack == 0)
                {
                    totalCashBack = 0; // garante que não fique negativo
                    Lbl_CashBack2.Text = "Esgotado";
                }
                else
                {
                    Lbl_CashBack2.Text = totalCashBack.ToString();
                }


                    // Limpar e resetar tela
                    Txt_Nome.Clear();
                Txt_Renda.Clear();
                Txt_Valor_Compra.Clear();
                Txt_Nome.Enabled = true;
                Txt_Renda.Enabled = false;
                Txt_Valor_Compra.Enabled = false;
                Btn_Alterar.Visible = false;
                Txt_Nome.Focus();
            }
            catch (FormatException)
            {
                MessageBox.Show("Formato numérico inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Txt_Nome_KeyPress_1(object sender, KeyPressEventArgs e)
        {

        }
    }
}

