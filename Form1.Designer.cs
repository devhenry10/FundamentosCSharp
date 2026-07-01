namespace Projeto_Teste
{
    partial class Frm_Teste
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Teste));
            this.Lbl_Teste = new System.Windows.Forms.Label();
            this.guna2AnimateWindow1 = new Guna.UI2.WinForms.Guna2AnimateWindow(this.components);
            this.Btn_Fechar = new Guna.UI2.WinForms.Guna2ImageButton();
            this.Pic_2026 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.Pic_Futebol = new Guna.UI2.WinForms.Guna2PictureBox();
            this.Pic_Financiamento = new Guna.UI2.WinForms.Guna2PictureBox();
            this.Pic_Eleicoes = new Guna.UI2.WinForms.Guna2PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_2026)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Futebol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Financiamento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Eleicoes)).BeginInit();
            this.SuspendLayout();
            // 
            // Lbl_Teste
            // 
            this.Lbl_Teste.AutoSize = true;
            this.Lbl_Teste.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Teste.Location = new System.Drawing.Point(403, 22);
            this.Lbl_Teste.Name = "Lbl_Teste";
            this.Lbl_Teste.Size = new System.Drawing.Size(189, 31);
            this.Lbl_Teste.TabIndex = 4;
            this.Lbl_Teste.Text = "Projeto Teste";
            // 
            // Btn_Fechar
            // 
            this.Btn_Fechar.BackColor = System.Drawing.Color.Transparent;
            this.Btn_Fechar.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.Btn_Fechar.HoverState.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.Btn_Fechar.HoverState.ImageSize = new System.Drawing.Size(68, 68);
            this.Btn_Fechar.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Fechar.Image")));
            this.Btn_Fechar.ImageOffset = new System.Drawing.Point(0, 0);
            this.Btn_Fechar.ImageRotate = 0F;
            this.Btn_Fechar.Location = new System.Drawing.Point(921, 3);
            this.Btn_Fechar.Name = "Btn_Fechar";
            this.Btn_Fechar.PressedState.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.Btn_Fechar.PressedState.ImageSize = new System.Drawing.Size(68, 68);
            this.Btn_Fechar.Size = new System.Drawing.Size(82, 73);
            this.Btn_Fechar.TabIndex = 25;
            this.Btn_Fechar.Click += new System.EventHandler(this.guna2ImageButton1_Click);
            // 
            // Pic_2026
            // 
            this.Pic_2026.Image = global::Projeto_Teste.Properties.Resources._2026;
            this.Pic_2026.ImageRotate = 0F;
            this.Pic_2026.Location = new System.Drawing.Point(69, 69);
            this.Pic_2026.Name = "Pic_2026";
            this.Pic_2026.Size = new System.Drawing.Size(300, 200);
            this.Pic_2026.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_2026.TabIndex = 8;
            this.Pic_2026.TabStop = false;
            this.Pic_2026.Click += new System.EventHandler(this.Pic_2026_Click);
            // 
            // Pic_Futebol
            // 
            this.Pic_Futebol.Image = ((System.Drawing.Image)(resources.GetObject("Pic_Futebol.Image")));
            this.Pic_Futebol.ImageRotate = 0F;
            this.Pic_Futebol.Location = new System.Drawing.Point(69, 335);
            this.Pic_Futebol.Name = "Pic_Futebol";
            this.Pic_Futebol.Size = new System.Drawing.Size(300, 200);
            this.Pic_Futebol.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_Futebol.TabIndex = 7;
            this.Pic_Futebol.TabStop = false;
            this.Pic_Futebol.Click += new System.EventHandler(this.Pic_Futebol_Click);
            // 
            // Pic_Financiamento
            // 
            this.Pic_Financiamento.Image = global::Projeto_Teste.Properties.Resources.Acordo;
            this.Pic_Financiamento.ImageRotate = 0F;
            this.Pic_Financiamento.Location = new System.Drawing.Point(605, 335);
            this.Pic_Financiamento.Name = "Pic_Financiamento";
            this.Pic_Financiamento.Size = new System.Drawing.Size(300, 200);
            this.Pic_Financiamento.TabIndex = 6;
            this.Pic_Financiamento.TabStop = false;
            this.Pic_Financiamento.Click += new System.EventHandler(this.Pic_Financiamento_Click);
            // 
            // Pic_Eleicoes
            // 
            this.Pic_Eleicoes.Image = global::Projeto_Teste.Properties.Resources.Urna2_2;
            this.Pic_Eleicoes.ImageRotate = 0F;
            this.Pic_Eleicoes.Location = new System.Drawing.Point(605, 69);
            this.Pic_Eleicoes.Name = "Pic_Eleicoes";
            this.Pic_Eleicoes.Size = new System.Drawing.Size(300, 200);
            this.Pic_Eleicoes.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_Eleicoes.TabIndex = 5;
            this.Pic_Eleicoes.TabStop = false;
            this.Pic_Eleicoes.Click += new System.EventHandler(this.Pic_Eleicoes_Click);
            // 
            // Frm_Teste
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1005, 562);
            this.Controls.Add(this.Btn_Fechar);
            this.Controls.Add(this.Pic_2026);
            this.Controls.Add(this.Pic_Futebol);
            this.Controls.Add(this.Pic_Financiamento);
            this.Controls.Add(this.Pic_Eleicoes);
            this.Controls.Add(this.Lbl_Teste);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_Teste";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.Pic_2026)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Futebol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Financiamento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Eleicoes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label Lbl_Teste;
        private Guna.UI2.WinForms.Guna2AnimateWindow guna2AnimateWindow1;
        private Guna.UI2.WinForms.Guna2PictureBox Pic_Eleicoes;
        private Guna.UI2.WinForms.Guna2PictureBox Pic_Financiamento;
        private Guna.UI2.WinForms.Guna2PictureBox Pic_Futebol;
        private Guna.UI2.WinForms.Guna2PictureBox Pic_2026;
        private Guna.UI2.WinForms.Guna2ImageButton Btn_Fechar;
    }
}

