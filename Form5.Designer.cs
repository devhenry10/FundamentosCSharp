namespace Projeto_Teste
{
    partial class Frm_Financiamento
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Financiamento));
            this.label1 = new System.Windows.Forms.Label();
            this.Lbl_Frase = new System.Windows.Forms.Label();
            this.Lbl_Nome = new System.Windows.Forms.Label();
            this.Lbl_Renda = new System.Windows.Forms.Label();
            this.Lbl_Valor_Compra = new System.Windows.Forms.Label();
            this.Txt_Nome = new System.Windows.Forms.TextBox();
            this.Txt_Renda = new System.Windows.Forms.TextBox();
            this.Txt_Valor_Compra = new System.Windows.Forms.TextBox();
            this.Btn_Alterar = new System.Windows.Forms.Button();
            this.Lbl_CashBack = new System.Windows.Forms.Label();
            this.Lbl_Atendidos = new System.Windows.Forms.Label();
            this.Lbl_Bloqueados = new System.Windows.Forms.Label();
            this.Lbl_Liberados = new System.Windows.Forms.Label();
            this.Lbl_CashBack2 = new System.Windows.Forms.Label();
            this.Lbl_Total_Atendidos = new System.Windows.Forms.Label();
            this.Lbl_Total_Bloqueados = new System.Windows.Forms.Label();
            this.Lbl_Total_Liberados = new System.Windows.Forms.Label();
            this.Btn_Voltar = new Guna.UI2.WinForms.Guna2ImageButton();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(119, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(241, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Financiamento";
            // 
            // Lbl_Frase
            // 
            this.Lbl_Frase.AutoSize = true;
            this.Lbl_Frase.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Frase.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Frase.Location = new System.Drawing.Point(81, 101);
            this.Lbl_Frase.Name = "Lbl_Frase";
            this.Lbl_Frase.Size = new System.Drawing.Size(311, 60);
            this.Lbl_Frase.TabIndex = 2;
            this.Lbl_Frase.Text = "Descubra se Voce esta Apto para Realizar\r\n                            Compras\r\n\r\n" +
    "";
            // 
            // Lbl_Nome
            // 
            this.Lbl_Nome.AutoSize = true;
            this.Lbl_Nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Nome.Location = new System.Drawing.Point(45, 185);
            this.Lbl_Nome.Name = "Lbl_Nome";
            this.Lbl_Nome.Size = new System.Drawing.Size(68, 25);
            this.Lbl_Nome.TabIndex = 3;
            this.Lbl_Nome.Text = "Nome";
            // 
            // Lbl_Renda
            // 
            this.Lbl_Renda.AutoSize = true;
            this.Lbl_Renda.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Renda.Location = new System.Drawing.Point(38, 236);
            this.Lbl_Renda.Name = "Lbl_Renda";
            this.Lbl_Renda.Size = new System.Drawing.Size(75, 25);
            this.Lbl_Renda.TabIndex = 4;
            this.Lbl_Renda.Text = "Renda";
            // 
            // Lbl_Valor_Compra
            // 
            this.Lbl_Valor_Compra.AutoSize = true;
            this.Lbl_Valor_Compra.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Valor_Compra.Location = new System.Drawing.Point(12, 301);
            this.Lbl_Valor_Compra.Name = "Lbl_Valor_Compra";
            this.Lbl_Valor_Compra.Size = new System.Drawing.Size(173, 25);
            this.Lbl_Valor_Compra.TabIndex = 5;
            this.Lbl_Valor_Compra.Text = "Valor da Compra";
            // 
            // Txt_Nome
            // 
            this.Txt_Nome.Location = new System.Drawing.Point(138, 191);
            this.Txt_Nome.Name = "Txt_Nome";
            this.Txt_Nome.Size = new System.Drawing.Size(183, 20);
            this.Txt_Nome.TabIndex = 6;
            this.Txt_Nome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Nome_KeyPress_1);
            // 
            // Txt_Renda
            // 
            this.Txt_Renda.Location = new System.Drawing.Point(138, 236);
            this.Txt_Renda.Name = "Txt_Renda";
            this.Txt_Renda.Size = new System.Drawing.Size(183, 20);
            this.Txt_Renda.TabIndex = 7;
            // 
            // Txt_Valor_Compra
            // 
            this.Txt_Valor_Compra.Location = new System.Drawing.Point(209, 301);
            this.Txt_Valor_Compra.Name = "Txt_Valor_Compra";
            this.Txt_Valor_Compra.Size = new System.Drawing.Size(183, 20);
            this.Txt_Valor_Compra.TabIndex = 8;
            // 
            // Btn_Alterar
            // 
            this.Btn_Alterar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.Btn_Alterar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.Btn_Alterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btn_Alterar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Alterar.Location = new System.Drawing.Point(346, 182);
            this.Btn_Alterar.Name = "Btn_Alterar";
            this.Btn_Alterar.Size = new System.Drawing.Size(86, 34);
            this.Btn_Alterar.TabIndex = 9;
            this.Btn_Alterar.Text = "Alterar";
            this.Btn_Alterar.UseVisualStyleBackColor = true;
            // 
            // Lbl_CashBack
            // 
            this.Lbl_CashBack.AutoSize = true;
            this.Lbl_CashBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_CashBack.Location = new System.Drawing.Point(12, 431);
            this.Lbl_CashBack.Name = "Lbl_CashBack";
            this.Lbl_CashBack.Size = new System.Drawing.Size(88, 20);
            this.Lbl_CashBack.TabIndex = 10;
            this.Lbl_CashBack.Text = "Cashback";
            // 
            // Lbl_Atendidos
            // 
            this.Lbl_Atendidos.AutoSize = true;
            this.Lbl_Atendidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Atendidos.Location = new System.Drawing.Point(122, 431);
            this.Lbl_Atendidos.Name = "Lbl_Atendidos";
            this.Lbl_Atendidos.Size = new System.Drawing.Size(120, 20);
            this.Lbl_Atendidos.TabIndex = 11;
            this.Lbl_Atendidos.Text = "Atendimentos";
            // 
            // Lbl_Bloqueados
            // 
            this.Lbl_Bloqueados.AutoSize = true;
            this.Lbl_Bloqueados.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Bloqueados.Location = new System.Drawing.Point(258, 431);
            this.Lbl_Bloqueados.Name = "Lbl_Bloqueados";
            this.Lbl_Bloqueados.Size = new System.Drawing.Size(102, 20);
            this.Lbl_Bloqueados.TabIndex = 12;
            this.Lbl_Bloqueados.Text = "bloqueados";
            // 
            // Lbl_Liberados
            // 
            this.Lbl_Liberados.AutoSize = true;
            this.Lbl_Liberados.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Liberados.Location = new System.Drawing.Point(382, 431);
            this.Lbl_Liberados.Name = "Lbl_Liberados";
            this.Lbl_Liberados.Size = new System.Drawing.Size(88, 20);
            this.Lbl_Liberados.TabIndex = 13;
            this.Lbl_Liberados.Text = "Liberados";
            // 
            // Lbl_CashBack2
            // 
            this.Lbl_CashBack2.AutoSize = true;
            this.Lbl_CashBack2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_CashBack2.Location = new System.Drawing.Point(38, 460);
            this.Lbl_CashBack2.Name = "Lbl_CashBack2";
            this.Lbl_CashBack2.Size = new System.Drawing.Size(24, 25);
            this.Lbl_CashBack2.TabIndex = 14;
            this.Lbl_CashBack2.Text = "0";
            // 
            // Lbl_Total_Atendidos
            // 
            this.Lbl_Total_Atendidos.AutoSize = true;
            this.Lbl_Total_Atendidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Atendidos.Location = new System.Drawing.Point(170, 460);
            this.Lbl_Total_Atendidos.Name = "Lbl_Total_Atendidos";
            this.Lbl_Total_Atendidos.Size = new System.Drawing.Size(24, 25);
            this.Lbl_Total_Atendidos.TabIndex = 15;
            this.Lbl_Total_Atendidos.Text = "0";
            // 
            // Lbl_Total_Bloqueados
            // 
            this.Lbl_Total_Bloqueados.AutoSize = true;
            this.Lbl_Total_Bloqueados.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Bloqueados.Location = new System.Drawing.Point(297, 460);
            this.Lbl_Total_Bloqueados.Name = "Lbl_Total_Bloqueados";
            this.Lbl_Total_Bloqueados.Size = new System.Drawing.Size(24, 25);
            this.Lbl_Total_Bloqueados.TabIndex = 16;
            this.Lbl_Total_Bloqueados.Text = "0";
            // 
            // Lbl_Total_Liberados
            // 
            this.Lbl_Total_Liberados.AutoSize = true;
            this.Lbl_Total_Liberados.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Liberados.Location = new System.Drawing.Point(408, 460);
            this.Lbl_Total_Liberados.Name = "Lbl_Total_Liberados";
            this.Lbl_Total_Liberados.Size = new System.Drawing.Size(24, 25);
            this.Lbl_Total_Liberados.TabIndex = 17;
            this.Lbl_Total_Liberados.Text = "0";
            // 
            // Btn_Voltar
            // 
            this.Btn_Voltar.BackColor = System.Drawing.Color.Transparent;
            this.Btn_Voltar.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.Btn_Voltar.HoverState.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.Btn_Voltar.HoverState.ImageSize = new System.Drawing.Size(70, 70);
            this.Btn_Voltar.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Voltar.Image")));
            this.Btn_Voltar.ImageOffset = new System.Drawing.Point(0, 0);
            this.Btn_Voltar.ImageRotate = 0F;
            this.Btn_Voltar.IndicateFocus = true;
            this.Btn_Voltar.Location = new System.Drawing.Point(12, 2);
            this.Btn_Voltar.Name = "Btn_Voltar";
            this.Btn_Voltar.PressedState.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.Btn_Voltar.PressedState.ImageSize = new System.Drawing.Size(70, 70);
            this.Btn_Voltar.Size = new System.Drawing.Size(59, 49);
            this.Btn_Voltar.TabIndex = 25;
            this.Btn_Voltar.UseTransparentBackground = true;
            this.Btn_Voltar.Click += new System.EventHandler(this.Btn_Voltar_Click);
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackgroundImage = global::Projeto_Teste.Properties.Resources.Acordo;
            this.guna2Panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.guna2Panel1.Location = new System.Drawing.Point(476, -7);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(538, 587);
            this.guna2Panel1.TabIndex = 0;
            this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
            // 
            // Frm_Financiamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(962, 552);
            this.Controls.Add(this.Btn_Voltar);
            this.Controls.Add(this.Lbl_Total_Liberados);
            this.Controls.Add(this.Lbl_Total_Bloqueados);
            this.Controls.Add(this.Lbl_Total_Atendidos);
            this.Controls.Add(this.Lbl_CashBack2);
            this.Controls.Add(this.Lbl_Liberados);
            this.Controls.Add(this.Lbl_Bloqueados);
            this.Controls.Add(this.Lbl_Atendidos);
            this.Controls.Add(this.Lbl_CashBack);
            this.Controls.Add(this.Btn_Alterar);
            this.Controls.Add(this.Txt_Valor_Compra);
            this.Controls.Add(this.Txt_Renda);
            this.Controls.Add(this.Txt_Nome);
            this.Controls.Add(this.Lbl_Valor_Compra);
            this.Controls.Add(this.Lbl_Renda);
            this.Controls.Add(this.Lbl_Nome);
            this.Controls.Add(this.Lbl_Frase);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_Financiamento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form5";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Lbl_Frase;
        private System.Windows.Forms.Label Lbl_Nome;
        private System.Windows.Forms.Label Lbl_Renda;
        private System.Windows.Forms.Label Lbl_Valor_Compra;
        private System.Windows.Forms.TextBox Txt_Nome;
        private System.Windows.Forms.TextBox Txt_Renda;
        private System.Windows.Forms.TextBox Txt_Valor_Compra;
        private System.Windows.Forms.Button Btn_Alterar;
        private System.Windows.Forms.Label Lbl_CashBack;
        private System.Windows.Forms.Label Lbl_Atendidos;
        private System.Windows.Forms.Label Lbl_Bloqueados;
        private System.Windows.Forms.Label Lbl_Liberados;
        private System.Windows.Forms.Label Lbl_CashBack2;
        private System.Windows.Forms.Label Lbl_Total_Atendidos;
        private System.Windows.Forms.Label Lbl_Total_Bloqueados;
        private System.Windows.Forms.Label Lbl_Total_Liberados;
        private Guna.UI2.WinForms.Guna2ImageButton Btn_Voltar;
    }
}