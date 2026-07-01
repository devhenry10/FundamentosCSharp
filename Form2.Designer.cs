namespace Projeto_Teste
{
    partial class Frm_Mes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Mes));
            this.Lbl_Titulo = new System.Windows.Forms.Label();
            this.Lbl_Numero_Mes = new System.Windows.Forms.Label();
            this._ = new System.Windows.Forms.GroupBox();
            this.Txt_Mes = new System.Windows.Forms.TextBox();
            this.Lbl_Mes = new System.Windows.Forms.Label();
            this.Btn_Voltar = new Guna.UI2.WinForms.Guna2ImageButton();
            this._.SuspendLayout();
            this.SuspendLayout();
            // 
            // Lbl_Titulo
            // 
            this.Lbl_Titulo.AutoSize = true;
            this.Lbl_Titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Titulo.Location = new System.Drawing.Point(107, 225);
            this.Lbl_Titulo.Name = "Lbl_Titulo";
            this.Lbl_Titulo.Size = new System.Drawing.Size(169, 25);
            this.Lbl_Titulo.TabIndex = 0;
            this.Lbl_Titulo.Text = " Meses do Ano";
            // 
            // Lbl_Numero_Mes
            // 
            this.Lbl_Numero_Mes.AutoSize = true;
            this.Lbl_Numero_Mes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Numero_Mes.Location = new System.Drawing.Point(99, 280);
            this.Lbl_Numero_Mes.Name = "Lbl_Numero_Mes";
            this.Lbl_Numero_Mes.Size = new System.Drawing.Size(215, 24);
            this.Lbl_Numero_Mes.TabIndex = 1;
            this.Lbl_Numero_Mes.Text = "Digite o Número do Mes";
            // 
            // _
            // 
            this._.Controls.Add(this.Txt_Mes);
            this._.Controls.Add(this.Lbl_Mes);
            this._.Controls.Add(this.Btn_Voltar);
            this._.Controls.Add(this.Lbl_Titulo);
            this._.Controls.Add(this.Lbl_Numero_Mes);
            this._.Location = new System.Drawing.Point(-5, -12);
            this._.Name = "_";
            this._.Size = new System.Drawing.Size(447, 662);
            this._.TabIndex = 4;
            this._.TabStop = false;
            this._.Enter += new System.EventHandler(this.@__Enter);
            // 
            // Txt_Mes
            // 
            this.Txt_Mes.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_Mes.Location = new System.Drawing.Point(156, 323);
            this.Txt_Mes.Name = "Txt_Mes";
            this.Txt_Mes.Size = new System.Drawing.Size(100, 26);
            this.Txt_Mes.TabIndex = 27;
            this.Txt_Mes.TextChanged += new System.EventHandler(this.Txt_Mes_TextChanged_1);
            this.Txt_Mes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Mes_KeyPress_1);
            // 
            // Lbl_Mes
            // 
            this.Lbl_Mes.AutoSize = true;
            this.Lbl_Mes.Font = new System.Drawing.Font("Microsoft Sans Serif", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Mes.ForeColor = System.Drawing.Color.IndianRed;
            this.Lbl_Mes.Location = new System.Drawing.Point(108, 374);
            this.Lbl_Mes.Name = "Lbl_Mes";
            this.Lbl_Mes.Size = new System.Drawing.Size(180, 73);
            this.Lbl_Mes.TabIndex = 26;
            this.Lbl_Mes.Text = "2026";
            this.Lbl_Mes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Lbl_Mes.Click += new System.EventHandler(this.Lbl_Mes_Click);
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
            this.Btn_Voltar.Location = new System.Drawing.Point(17, 24);
            this.Btn_Voltar.Name = "Btn_Voltar";
            this.Btn_Voltar.PressedState.ImageSize = new System.Drawing.Size(70, 70);
            this.Btn_Voltar.Size = new System.Drawing.Size(59, 49);
            this.Btn_Voltar.TabIndex = 25;
            this.Btn_Voltar.UseTransparentBackground = true;
            this.Btn_Voltar.Click += new System.EventHandler(this.Btn_Voltar_Click);
            // 
            // Frm_Mes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Projeto_Teste.Properties.Resources.Carlendario;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1017, 632);
            this.Controls.Add(this._);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Frm_Mes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form2_Load);
            this._.ResumeLayout(false);
            this._.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label Lbl_Titulo;
        private System.Windows.Forms.Label Lbl_Numero_Mes;
        private System.Windows.Forms.GroupBox _;
        private Guna.UI2.WinForms.Guna2ImageButton Btn_Voltar;
        private System.Windows.Forms.Label Lbl_Mes;
        private System.Windows.Forms.TextBox Txt_Mes;
    }
}