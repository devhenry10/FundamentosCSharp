namespace Projeto_Teste
{
    partial class Frm_Eleicoes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Eleicoes));
            this.lbl_Frase = new System.Windows.Forms.Label();
            this.lbl_fraseee = new System.Windows.Forms.Label();
            this.Lbl_Idade = new System.Windows.Forms.Label();
            this.Txt_Idade = new System.Windows.Forms.TextBox();
            this.Lbl_Votos_Obrigatorios = new System.Windows.Forms.Label();
            this.Lbl_Total_Votos_Obrigatorios = new System.Windows.Forms.Label();
            this.Lbl_Votos_Facultativos = new System.Windows.Forms.Label();
            this.Lbl_Total_Votos_Facultativos = new System.Windows.Forms.Label();
            this.Lbl_Total_Eleitores = new System.Windows.Forms.Label();
            this.Lbl_Total_Eleitores2 = new System.Windows.Forms.Label();
            this.Btn_Voltar = new Guna.UI2.WinForms.Guna2ImageButton();
            this.SuspendLayout();
            // 
            // lbl_Frase
            // 
            this.lbl_Frase.AutoSize = true;
            this.lbl_Frase.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Frase.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Frase.Location = new System.Drawing.Point(703, 61);
            this.lbl_Frase.Name = "lbl_Frase";
            this.lbl_Frase.Size = new System.Drawing.Size(144, 37);
            this.lbl_Frase.TabIndex = 0;
            this.lbl_Frase.Text = "Eleições";
            // 
            // lbl_fraseee
            // 
            this.lbl_fraseee.AutoSize = true;
            this.lbl_fraseee.BackColor = System.Drawing.Color.Transparent;
            this.lbl_fraseee.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_fraseee.ForeColor = System.Drawing.Color.Black;
            this.lbl_fraseee.Location = new System.Drawing.Point(585, 113);
            this.lbl_fraseee.Name = "lbl_fraseee";
            this.lbl_fraseee.Size = new System.Drawing.Size(389, 24);
            this.lbl_fraseee.TabIndex = 1;
            this.lbl_fraseee.Text = "Descubra se Voce esta Apto para Votar !";
            // 
            // Lbl_Idade
            // 
            this.Lbl_Idade.AutoSize = true;
            this.Lbl_Idade.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Idade.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Idade.ForeColor = System.Drawing.Color.White;
            this.Lbl_Idade.Location = new System.Drawing.Point(106, 217);
            this.Lbl_Idade.Name = "Lbl_Idade";
            this.Lbl_Idade.Size = new System.Drawing.Size(62, 24);
            this.Lbl_Idade.TabIndex = 2;
            this.Lbl_Idade.Text = "Idade";
            // 
            // Txt_Idade
            // 
            this.Txt_Idade.Location = new System.Drawing.Point(198, 217);
            this.Txt_Idade.MaxLength = 2;
            this.Txt_Idade.Name = "Txt_Idade";
            this.Txt_Idade.Size = new System.Drawing.Size(100, 20);
            this.Txt_Idade.TabIndex = 3;
            this.Txt_Idade.TextChanged += new System.EventHandler(this.Txt_Idade_TextChanged);
            this.Txt_Idade.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Idade_KeyPress);
            // 
            // Lbl_Votos_Obrigatorios
            // 
            this.Lbl_Votos_Obrigatorios.AutoSize = true;
            this.Lbl_Votos_Obrigatorios.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Votos_Obrigatorios.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Votos_Obrigatorios.ForeColor = System.Drawing.Color.White;
            this.Lbl_Votos_Obrigatorios.Location = new System.Drawing.Point(32, 270);
            this.Lbl_Votos_Obrigatorios.Name = "Lbl_Votos_Obrigatorios";
            this.Lbl_Votos_Obrigatorios.Size = new System.Drawing.Size(195, 24);
            this.Lbl_Votos_Obrigatorios.TabIndex = 4;
            this.Lbl_Votos_Obrigatorios.Text = "Votos Obrigatórios :";
            // 
            // Lbl_Total_Votos_Obrigatorios
            // 
            this.Lbl_Total_Votos_Obrigatorios.AutoSize = true;
            this.Lbl_Total_Votos_Obrigatorios.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Votos_Obrigatorios.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Votos_Obrigatorios.ForeColor = System.Drawing.Color.White;
            this.Lbl_Total_Votos_Obrigatorios.Location = new System.Drawing.Point(258, 270);
            this.Lbl_Total_Votos_Obrigatorios.Name = "Lbl_Total_Votos_Obrigatorios";
            this.Lbl_Total_Votos_Obrigatorios.Size = new System.Drawing.Size(21, 24);
            this.Lbl_Total_Votos_Obrigatorios.TabIndex = 5;
            this.Lbl_Total_Votos_Obrigatorios.Text = "0";
            // 
            // Lbl_Votos_Facultativos
            // 
            this.Lbl_Votos_Facultativos.AutoSize = true;
            this.Lbl_Votos_Facultativos.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Votos_Facultativos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Votos_Facultativos.ForeColor = System.Drawing.Color.White;
            this.Lbl_Votos_Facultativos.Location = new System.Drawing.Point(46, 317);
            this.Lbl_Votos_Facultativos.Name = "Lbl_Votos_Facultativos";
            this.Lbl_Votos_Facultativos.Size = new System.Drawing.Size(205, 24);
            this.Lbl_Votos_Facultativos.TabIndex = 6;
            this.Lbl_Votos_Facultativos.Text = " Votos Facultativo :   ";
            // 
            // Lbl_Total_Votos_Facultativos
            // 
            this.Lbl_Total_Votos_Facultativos.AutoSize = true;
            this.Lbl_Total_Votos_Facultativos.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Votos_Facultativos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Votos_Facultativos.ForeColor = System.Drawing.Color.White;
            this.Lbl_Total_Votos_Facultativos.Location = new System.Drawing.Point(258, 317);
            this.Lbl_Total_Votos_Facultativos.Name = "Lbl_Total_Votos_Facultativos";
            this.Lbl_Total_Votos_Facultativos.Size = new System.Drawing.Size(21, 24);
            this.Lbl_Total_Votos_Facultativos.TabIndex = 7;
            this.Lbl_Total_Votos_Facultativos.Text = "0";
            // 
            // Lbl_Total_Eleitores
            // 
            this.Lbl_Total_Eleitores.AutoSize = true;
            this.Lbl_Total_Eleitores.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Eleitores.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Eleitores.ForeColor = System.Drawing.Color.Black;
            this.Lbl_Total_Eleitores.Location = new System.Drawing.Point(788, 437);
            this.Lbl_Total_Eleitores.Name = "Lbl_Total_Eleitores";
            this.Lbl_Total_Eleitores.Size = new System.Drawing.Size(186, 24);
            this.Lbl_Total_Eleitores.TabIndex = 8;
            this.Lbl_Total_Eleitores.Text = "Total de Eleitores :";
            // 
            // Lbl_Total_Eleitores2
            // 
            this.Lbl_Total_Eleitores2.AutoSize = true;
            this.Lbl_Total_Eleitores2.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Eleitores2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Eleitores2.ForeColor = System.Drawing.Color.Black;
            this.Lbl_Total_Eleitores2.Location = new System.Drawing.Point(887, 473);
            this.Lbl_Total_Eleitores2.Name = "Lbl_Total_Eleitores2";
            this.Lbl_Total_Eleitores2.Size = new System.Drawing.Size(21, 24);
            this.Lbl_Total_Eleitores2.TabIndex = 9;
            this.Lbl_Total_Eleitores2.Text = "0";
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
            this.Btn_Voltar.Location = new System.Drawing.Point(12, 12);
            this.Btn_Voltar.Name = "Btn_Voltar";
            this.Btn_Voltar.PressedState.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.Btn_Voltar.PressedState.ImageSize = new System.Drawing.Size(70, 70);
            this.Btn_Voltar.Size = new System.Drawing.Size(59, 49);
            this.Btn_Voltar.TabIndex = 24;
            this.Btn_Voltar.UseTransparentBackground = true;
            this.Btn_Voltar.Click += new System.EventHandler(this.Btn_Voltar_Click);
            // 
            // Frm_Eleicoes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Projeto_Teste.Properties.Resources.Urna2_2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1005, 562);
            this.Controls.Add(this.Btn_Voltar);
            this.Controls.Add(this.Lbl_Total_Eleitores2);
            this.Controls.Add(this.Lbl_Total_Eleitores);
            this.Controls.Add(this.Lbl_Total_Votos_Facultativos);
            this.Controls.Add(this.Lbl_Votos_Facultativos);
            this.Controls.Add(this.Lbl_Total_Votos_Obrigatorios);
            this.Controls.Add(this.Lbl_Votos_Obrigatorios);
            this.Controls.Add(this.Txt_Idade);
            this.Controls.Add(this.Lbl_Idade);
            this.Controls.Add(this.lbl_fraseee);
            this.Controls.Add(this.lbl_Frase);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_Eleicoes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Frase;
        private System.Windows.Forms.Label lbl_fraseee;
        private System.Windows.Forms.Label Lbl_Idade;
        private System.Windows.Forms.TextBox Txt_Idade;
        private System.Windows.Forms.Label Lbl_Votos_Obrigatorios;
        private System.Windows.Forms.Label Lbl_Total_Votos_Obrigatorios;
        private System.Windows.Forms.Label Lbl_Votos_Facultativos;
        private System.Windows.Forms.Label Lbl_Total_Votos_Facultativos;
        private System.Windows.Forms.Label Lbl_Total_Eleitores;
        private System.Windows.Forms.Label Lbl_Total_Eleitores2;
        private Guna.UI2.WinForms.Guna2ImageButton Btn_Voltar;
    }
}