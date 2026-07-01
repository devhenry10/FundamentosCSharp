namespace Projeto_Teste
{
    partial class Frm_Futebol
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Futebol));
            this.Lbl_Futebol = new System.Windows.Forms.Label();
            this.Txt_Nome = new System.Windows.Forms.TextBox();
            this.Lbl_Nome = new System.Windows.Forms.Label();
            this.Lbl_Idade = new System.Windows.Forms.Label();
            this.Txt_Idade = new System.Windows.Forms.TextBox();
            this.Lbl_Categorias = new System.Windows.Forms.Label();
            this.Lbl_Inscritos = new System.Windows.Forms.Label();
            this.Lbl_Infantil = new System.Windows.Forms.Label();
            this.Lbl_Juvenil = new System.Windows.Forms.Label();
            this.Lbl_Junior = new System.Windows.Forms.Label();
            this.Lbl_Profissional = new System.Windows.Forms.Label();
            this.Lbl_Total_Inscritos = new System.Windows.Forms.Label();
            this.Lbl_Total_Juvenil = new System.Windows.Forms.Label();
            this.Lbl_Total_Infantil = new System.Windows.Forms.Label();
            this.Lbl_Total_Junior = new System.Windows.Forms.Label();
            this.Lbl_Total_Profissional = new System.Windows.Forms.Label();
            this.Btn_Voltar = new Guna.UI2.WinForms.Guna2ImageButton();
            this.SuspendLayout();
            // 
            // Lbl_Futebol
            // 
            this.Lbl_Futebol.AutoSize = true;
            this.Lbl_Futebol.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Futebol.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Futebol.ForeColor = System.Drawing.Color.LimeGreen;
            this.Lbl_Futebol.Location = new System.Drawing.Point(314, 71);
            this.Lbl_Futebol.Name = "Lbl_Futebol";
            this.Lbl_Futebol.Size = new System.Drawing.Size(414, 55);
            this.Lbl_Futebol.TabIndex = 0;
            this.Lbl_Futebol.Text = "Clube De Futebol";
            this.Lbl_Futebol.Click += new System.EventHandler(this.label1_Click);
            // 
            // Txt_Nome
            // 
            this.Txt_Nome.Location = new System.Drawing.Point(312, 244);
            this.Txt_Nome.MaxLength = 80;
            this.Txt_Nome.Name = "Txt_Nome";
            this.Txt_Nome.Size = new System.Drawing.Size(294, 20);
            this.Txt_Nome.TabIndex = 1;
            this.Txt_Nome.TextChanged += new System.EventHandler(this.Txt_Nome_TextChanged);
            this.Txt_Nome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Nome_KeyPress);
            // 
            // Lbl_Nome
            // 
            this.Lbl_Nome.AutoSize = true;
            this.Lbl_Nome.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Nome.ForeColor = System.Drawing.Color.White;
            this.Lbl_Nome.Location = new System.Drawing.Point(308, 208);
            this.Lbl_Nome.Name = "Lbl_Nome";
            this.Lbl_Nome.Size = new System.Drawing.Size(66, 24);
            this.Lbl_Nome.TabIndex = 2;
            this.Lbl_Nome.Text = "Nome";
            // 
            // Lbl_Idade
            // 
            this.Lbl_Idade.AutoSize = true;
            this.Lbl_Idade.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Idade.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Idade.ForeColor = System.Drawing.Color.White;
            this.Lbl_Idade.Location = new System.Drawing.Point(675, 208);
            this.Lbl_Idade.Name = "Lbl_Idade";
            this.Lbl_Idade.Size = new System.Drawing.Size(62, 24);
            this.Lbl_Idade.TabIndex = 10;
            this.Lbl_Idade.Text = "Idade";
            // 
            // Txt_Idade
            // 
            this.Txt_Idade.Enabled = false;
            this.Txt_Idade.Location = new System.Drawing.Point(679, 244);
            this.Txt_Idade.MaxLength = 2;
            this.Txt_Idade.Name = "Txt_Idade";
            this.Txt_Idade.Size = new System.Drawing.Size(58, 20);
            this.Txt_Idade.TabIndex = 11;
            this.Txt_Idade.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Idade_KeyPress);
            // 
            // Lbl_Categorias
            // 
            this.Lbl_Categorias.AutoSize = true;
            this.Lbl_Categorias.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Categorias.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Categorias.ForeColor = System.Drawing.Color.Yellow;
            this.Lbl_Categorias.Location = new System.Drawing.Point(450, 359);
            this.Lbl_Categorias.Name = "Lbl_Categorias";
            this.Lbl_Categorias.Size = new System.Drawing.Size(156, 31);
            this.Lbl_Categorias.TabIndex = 12;
            this.Lbl_Categorias.Text = "Categorias";
            // 
            // Lbl_Inscritos
            // 
            this.Lbl_Inscritos.AutoSize = true;
            this.Lbl_Inscritos.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Inscritos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Inscritos.ForeColor = System.Drawing.Color.White;
            this.Lbl_Inscritos.Location = new System.Drawing.Point(166, 447);
            this.Lbl_Inscritos.Name = "Lbl_Inscritos";
            this.Lbl_Inscritos.Size = new System.Drawing.Size(101, 25);
            this.Lbl_Inscritos.TabIndex = 13;
            this.Lbl_Inscritos.Text = "Inscritos";
            // 
            // Lbl_Infantil
            // 
            this.Lbl_Infantil.AutoSize = true;
            this.Lbl_Infantil.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Infantil.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Infantil.ForeColor = System.Drawing.Color.White;
            this.Lbl_Infantil.Location = new System.Drawing.Point(349, 447);
            this.Lbl_Infantil.Name = "Lbl_Infantil";
            this.Lbl_Infantil.Size = new System.Drawing.Size(83, 25);
            this.Lbl_Infantil.TabIndex = 14;
            this.Lbl_Infantil.Text = "Infantil";
            // 
            // Lbl_Juvenil
            // 
            this.Lbl_Juvenil.AutoSize = true;
            this.Lbl_Juvenil.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Juvenil.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Juvenil.ForeColor = System.Drawing.Color.White;
            this.Lbl_Juvenil.Location = new System.Drawing.Point(519, 447);
            this.Lbl_Juvenil.Name = "Lbl_Juvenil";
            this.Lbl_Juvenil.Size = new System.Drawing.Size(87, 25);
            this.Lbl_Juvenil.TabIndex = 15;
            this.Lbl_Juvenil.Text = "Juvenil";
            // 
            // Lbl_Junior
            // 
            this.Lbl_Junior.AutoSize = true;
            this.Lbl_Junior.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Junior.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Junior.ForeColor = System.Drawing.Color.White;
            this.Lbl_Junior.Location = new System.Drawing.Point(674, 447);
            this.Lbl_Junior.Name = "Lbl_Junior";
            this.Lbl_Junior.Size = new System.Drawing.Size(77, 25);
            this.Lbl_Junior.TabIndex = 16;
            this.Lbl_Junior.Text = "Júnior";
            // 
            // Lbl_Profissional
            // 
            this.Lbl_Profissional.AutoSize = true;
            this.Lbl_Profissional.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Profissional.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Profissional.ForeColor = System.Drawing.Color.White;
            this.Lbl_Profissional.Location = new System.Drawing.Point(807, 447);
            this.Lbl_Profissional.Name = "Lbl_Profissional";
            this.Lbl_Profissional.Size = new System.Drawing.Size(136, 25);
            this.Lbl_Profissional.TabIndex = 17;
            this.Lbl_Profissional.Text = "Profissional";
            // 
            // Lbl_Total_Inscritos
            // 
            this.Lbl_Total_Inscritos.AutoSize = true;
            this.Lbl_Total_Inscritos.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Inscritos.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Inscritos.ForeColor = System.Drawing.Color.White;
            this.Lbl_Total_Inscritos.Location = new System.Drawing.Point(192, 484);
            this.Lbl_Total_Inscritos.Name = "Lbl_Total_Inscritos";
            this.Lbl_Total_Inscritos.Size = new System.Drawing.Size(30, 31);
            this.Lbl_Total_Inscritos.TabIndex = 18;
            this.Lbl_Total_Inscritos.Text = "0";
            // 
            // Lbl_Total_Juvenil
            // 
            this.Lbl_Total_Juvenil.AutoSize = true;
            this.Lbl_Total_Juvenil.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Juvenil.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Juvenil.ForeColor = System.Drawing.Color.White;
            this.Lbl_Total_Juvenil.Location = new System.Drawing.Point(545, 484);
            this.Lbl_Total_Juvenil.Name = "Lbl_Total_Juvenil";
            this.Lbl_Total_Juvenil.Size = new System.Drawing.Size(30, 31);
            this.Lbl_Total_Juvenil.TabIndex = 19;
            this.Lbl_Total_Juvenil.Text = "0";
            // 
            // Lbl_Total_Infantil
            // 
            this.Lbl_Total_Infantil.AutoSize = true;
            this.Lbl_Total_Infantil.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Infantil.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Infantil.ForeColor = System.Drawing.Color.White;
            this.Lbl_Total_Infantil.Location = new System.Drawing.Point(377, 484);
            this.Lbl_Total_Infantil.Name = "Lbl_Total_Infantil";
            this.Lbl_Total_Infantil.Size = new System.Drawing.Size(30, 31);
            this.Lbl_Total_Infantil.TabIndex = 20;
            this.Lbl_Total_Infantil.Text = "0";
            // 
            // Lbl_Total_Junior
            // 
            this.Lbl_Total_Junior.AutoSize = true;
            this.Lbl_Total_Junior.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Junior.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Junior.ForeColor = System.Drawing.Color.White;
            this.Lbl_Total_Junior.Location = new System.Drawing.Point(698, 484);
            this.Lbl_Total_Junior.Name = "Lbl_Total_Junior";
            this.Lbl_Total_Junior.Size = new System.Drawing.Size(30, 31);
            this.Lbl_Total_Junior.TabIndex = 21;
            this.Lbl_Total_Junior.Text = "0";
            // 
            // Lbl_Total_Profissional
            // 
            this.Lbl_Total_Profissional.AutoSize = true;
            this.Lbl_Total_Profissional.BackColor = System.Drawing.Color.Transparent;
            this.Lbl_Total_Profissional.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Total_Profissional.ForeColor = System.Drawing.Color.White;
            this.Lbl_Total_Profissional.Location = new System.Drawing.Point(865, 484);
            this.Lbl_Total_Profissional.Name = "Lbl_Total_Profissional";
            this.Lbl_Total_Profissional.Size = new System.Drawing.Size(30, 31);
            this.Lbl_Total_Profissional.TabIndex = 22;
            this.Lbl_Total_Profissional.Text = "0";
            // 
            // Btn_Voltar
            // 
            this.Btn_Voltar.BackColor = System.Drawing.Color.Transparent;
            this.Btn_Voltar.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.Btn_Voltar.HoverState.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.Btn_Voltar.HoverState.ImageSize = new System.Drawing.Size(0, 0);
            this.Btn_Voltar.Image = ((System.Drawing.Image)(resources.GetObject("Btn_Voltar.Image")));
            this.Btn_Voltar.ImageOffset = new System.Drawing.Point(0, 0);
            this.Btn_Voltar.ImageRotate = 0F;
            this.Btn_Voltar.Location = new System.Drawing.Point(27, 12);
            this.Btn_Voltar.Name = "Btn_Voltar";
            this.Btn_Voltar.PressedState.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.Btn_Voltar.PressedState.ImageSize = new System.Drawing.Size(70, 70);
            this.Btn_Voltar.Size = new System.Drawing.Size(59, 49);
            this.Btn_Voltar.TabIndex = 25;
            this.Btn_Voltar.Click += new System.EventHandler(this.Btn_Voltar_Click);
            // 
            // Frm_Futebol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1005, 562);
            this.Controls.Add(this.Btn_Voltar);
            this.Controls.Add(this.Lbl_Total_Profissional);
            this.Controls.Add(this.Lbl_Total_Junior);
            this.Controls.Add(this.Lbl_Total_Infantil);
            this.Controls.Add(this.Lbl_Total_Juvenil);
            this.Controls.Add(this.Lbl_Total_Inscritos);
            this.Controls.Add(this.Lbl_Profissional);
            this.Controls.Add(this.Lbl_Junior);
            this.Controls.Add(this.Lbl_Juvenil);
            this.Controls.Add(this.Lbl_Infantil);
            this.Controls.Add(this.Lbl_Inscritos);
            this.Controls.Add(this.Lbl_Categorias);
            this.Controls.Add(this.Txt_Idade);
            this.Controls.Add(this.Lbl_Idade);
            this.Controls.Add(this.Lbl_Nome);
            this.Controls.Add(this.Txt_Nome);
            this.Controls.Add(this.Lbl_Futebol);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_Futebol";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Lbl_Futebol;
        private System.Windows.Forms.TextBox Txt_Nome;
        private System.Windows.Forms.Label Lbl_Nome;
        private System.Windows.Forms.Label Lbl_Idade;
        private System.Windows.Forms.TextBox Txt_Idade;
        private System.Windows.Forms.Label Lbl_Categorias;
        private System.Windows.Forms.Label Lbl_Inscritos;
        private System.Windows.Forms.Label Lbl_Infantil;
        private System.Windows.Forms.Label Lbl_Juvenil;
        private System.Windows.Forms.Label Lbl_Junior;
        private System.Windows.Forms.Label Lbl_Profissional;
        private System.Windows.Forms.Label Lbl_Total_Inscritos;
        private System.Windows.Forms.Label Lbl_Total_Juvenil;
        private System.Windows.Forms.Label Lbl_Total_Infantil;
        private System.Windows.Forms.Label Lbl_Total_Junior;
        private System.Windows.Forms.Label Lbl_Total_Profissional;
        private Guna.UI2.WinForms.Guna2ImageButton Btn_Voltar;
    }
}