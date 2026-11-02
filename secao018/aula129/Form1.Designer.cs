namespace aula129
{
    partial class Form1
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
            this.picColor = new System.Windows.Forms.PictureBox();
            this.btnGerar = new System.Windows.Forms.Button();
            this.btnTrocar = new System.Windows.Forms.Button();
            this.iptTransparencia = new System.Windows.Forms.TextBox();
            this.iptVermelho = new System.Windows.Forms.TextBox();
            this.iptVerde = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.iptAzul = new System.Windows.Forms.TextBox();
            this.txtErro = new System.Windows.Forms.Label();
            this.txtViaNome = new System.Windows.Forms.Label();
            this.txtViaKnown = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtViaNomeSistema = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picColor)).BeginInit();
            this.SuspendLayout();
            // 
            // picColor
            // 
            this.picColor.Location = new System.Drawing.Point(12, 12);
            this.picColor.Name = "picColor";
            this.picColor.Size = new System.Drawing.Size(156, 126);
            this.picColor.TabIndex = 0;
            this.picColor.TabStop = false;
            // 
            // btnGerar
            // 
            this.btnGerar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGerar.Location = new System.Drawing.Point(12, 164);
            this.btnGerar.Name = "btnGerar";
            this.btnGerar.Size = new System.Drawing.Size(75, 42);
            this.btnGerar.TabIndex = 1;
            this.btnGerar.Text = "Gerar";
            this.btnGerar.UseVisualStyleBackColor = true;
            this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);
            // 
            // btnTrocar
            // 
            this.btnTrocar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTrocar.Location = new System.Drawing.Point(319, 137);
            this.btnTrocar.Name = "btnTrocar";
            this.btnTrocar.Size = new System.Drawing.Size(75, 41);
            this.btnTrocar.TabIndex = 2;
            this.btnTrocar.Text = "Trocar";
            this.btnTrocar.UseVisualStyleBackColor = true;
            this.btnTrocar.Click += new System.EventHandler(this.btnTrocar_Click);
            // 
            // iptTransparencia
            // 
            this.iptTransparencia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iptTransparencia.Location = new System.Drawing.Point(294, 9);
            this.iptTransparencia.Name = "iptTransparencia";
            this.iptTransparencia.Size = new System.Drawing.Size(100, 26);
            this.iptTransparencia.TabIndex = 3;
            // 
            // iptVermelho
            // 
            this.iptVermelho.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iptVermelho.Location = new System.Drawing.Point(294, 41);
            this.iptVermelho.Name = "iptVermelho";
            this.iptVermelho.Size = new System.Drawing.Size(100, 26);
            this.iptVermelho.TabIndex = 4;
            // 
            // iptVerde
            // 
            this.iptVerde.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iptVerde.Location = new System.Drawing.Point(294, 73);
            this.iptVerde.Name = "iptVerde";
            this.iptVerde.Size = new System.Drawing.Size(100, 26);
            this.iptVerde.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(174, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Transparência:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(207, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "Vermelho:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(232, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Verde:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(244, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 20);
            this.label4.TabIndex = 9;
            this.label4.Text = "Azul:";
            // 
            // iptAzul
            // 
            this.iptAzul.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.iptAzul.Location = new System.Drawing.Point(294, 105);
            this.iptAzul.Name = "iptAzul";
            this.iptAzul.Size = new System.Drawing.Size(100, 26);
            this.iptAzul.TabIndex = 10;
            // 
            // txtErro
            // 
            this.txtErro.AutoSize = true;
            this.txtErro.ForeColor = System.Drawing.SystemColors.Desktop;
            this.txtErro.Location = new System.Drawing.Point(175, 193);
            this.txtErro.Name = "txtErro";
            this.txtErro.Size = new System.Drawing.Size(0, 13);
            this.txtErro.TabIndex = 11;
            // 
            // txtViaNome
            // 
            this.txtViaNome.AutoSize = true;
            this.txtViaNome.Location = new System.Drawing.Point(9, 255);
            this.txtViaNome.Name = "txtViaNome";
            this.txtViaNome.Size = new System.Drawing.Size(53, 13);
            this.txtViaNome.TabIndex = 12;
            this.txtViaNome.Text = "Via Nome";
            // 
            // txtViaKnown
            // 
            this.txtViaKnown.AutoSize = true;
            this.txtViaKnown.Location = new System.Drawing.Point(9, 279);
            this.txtViaKnown.Name = "txtViaKnown";
            this.txtViaKnown.Size = new System.Drawing.Size(58, 13);
            this.txtViaKnown.TabIndex = 13;
            this.txtViaKnown.Text = "Via Known";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 231);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(160, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Outras formas de se colocar cor:";
            // 
            // txtViaNomeSistema
            // 
            this.txtViaNomeSistema.AutoSize = true;
            this.txtViaNomeSistema.Location = new System.Drawing.Point(12, 301);
            this.txtViaNomeSistema.Name = "txtViaNomeSistema";
            this.txtViaNomeSistema.Size = new System.Drawing.Size(109, 13);
            this.txtViaNomeSistema.TabIndex = 15;
            this.txtViaNomeSistema.Text = "Via sistema de nomes";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(407, 332);
            this.Controls.Add(this.txtViaNomeSistema);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtViaKnown);
            this.Controls.Add(this.txtViaNome);
            this.Controls.Add(this.txtErro);
            this.Controls.Add(this.iptAzul);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.iptVerde);
            this.Controls.Add(this.iptVermelho);
            this.Controls.Add(this.iptTransparencia);
            this.Controls.Add(this.btnTrocar);
            this.Controls.Add(this.btnGerar);
            this.Controls.Add(this.picColor);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picColor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picColor;
        private System.Windows.Forms.Button btnGerar;
        private System.Windows.Forms.Button btnTrocar;
        private System.Windows.Forms.TextBox iptTransparencia;
        private System.Windows.Forms.TextBox iptVermelho;
        private System.Windows.Forms.TextBox iptVerde;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox iptAzul;
        private System.Windows.Forms.Label txtErro;
        private System.Windows.Forms.Label txtViaNome;
        private System.Windows.Forms.Label txtViaKnown;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label txtViaNomeSistema;
    }
}

