namespace aula125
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
            this.btnMSB = new System.Windows.Forms.Button();
            this.btnMSBTitulo = new System.Windows.Forms.Button();
            this.btnMSBTituloPlusPlus = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.Label();
            this.btnYesNo = new System.Windows.Forms.Button();
            this.btnIcon = new System.Windows.Forms.Button();
            this.btnFocus = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnMSB
            // 
            this.btnMSB.Location = new System.Drawing.Point(14, 91);
            this.btnMSB.Name = "btnMSB";
            this.btnMSB.Size = new System.Drawing.Size(150, 50);
            this.btnMSB.TabIndex = 0;
            this.btnMSB.Text = "Msg";
            this.btnMSB.UseVisualStyleBackColor = true;
            this.btnMSB.Click += new System.EventHandler(this.btnMSB_Click);
            // 
            // btnMSBTitulo
            // 
            this.btnMSBTitulo.Location = new System.Drawing.Point(170, 91);
            this.btnMSBTitulo.Name = "btnMSBTitulo";
            this.btnMSBTitulo.Size = new System.Drawing.Size(150, 50);
            this.btnMSBTitulo.TabIndex = 1;
            this.btnMSBTitulo.Text = "MSG+Título";
            this.btnMSBTitulo.UseVisualStyleBackColor = true;
            this.btnMSBTitulo.Click += new System.EventHandler(this.btnMSBTitulo_Click);
            // 
            // btnMSBTituloPlusPlus
            // 
            this.btnMSBTituloPlusPlus.Location = new System.Drawing.Point(326, 91);
            this.btnMSBTituloPlusPlus.Name = "btnMSBTituloPlusPlus";
            this.btnMSBTituloPlusPlus.Size = new System.Drawing.Size(150, 50);
            this.btnMSBTituloPlusPlus.TabIndex = 2;
            this.btnMSBTituloPlusPlus.Text = "MSG+Título++";
            this.btnMSBTituloPlusPlus.UseVisualStyleBackColor = true;
            this.btnMSBTituloPlusPlus.Click += new System.EventHandler(this.btnMSBTituloPlusPlus_Click);
            // 
            // txtResult
            // 
            this.txtResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResult.Location = new System.Drawing.Point(13, 13);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(463, 62);
            this.txtResult.TabIndex = 3;
            this.txtResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnYesNo
            // 
            this.btnYesNo.Location = new System.Drawing.Point(14, 147);
            this.btnYesNo.Name = "btnYesNo";
            this.btnYesNo.Size = new System.Drawing.Size(150, 50);
            this.btnYesNo.TabIndex = 4;
            this.btnYesNo.Text = "Yes / No";
            this.btnYesNo.UseVisualStyleBackColor = true;
            this.btnYesNo.Click += new System.EventHandler(this.btnYesNo_Click);
            // 
            // btnIcon
            // 
            this.btnIcon.Location = new System.Drawing.Point(170, 145);
            this.btnIcon.Name = "btnIcon";
            this.btnIcon.Size = new System.Drawing.Size(150, 50);
            this.btnIcon.TabIndex = 5;
            this.btnIcon.Text = "Icon";
            this.btnIcon.UseVisualStyleBackColor = true;
            this.btnIcon.Click += new System.EventHandler(this.btnIcon_Click);
            // 
            // btnFocus
            // 
            this.btnFocus.Location = new System.Drawing.Point(326, 145);
            this.btnFocus.Name = "btnFocus";
            this.btnFocus.Size = new System.Drawing.Size(150, 50);
            this.btnFocus.TabIndex = 6;
            this.btnFocus.Text = "Focus";
            this.btnFocus.UseVisualStyleBackColor = true;
            this.btnFocus.Click += new System.EventHandler(this.btnFocus_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 207);
            this.Controls.Add(this.btnFocus);
            this.Controls.Add(this.btnIcon);
            this.Controls.Add(this.btnYesNo);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnMSBTituloPlusPlus);
            this.Controls.Add(this.btnMSBTitulo);
            this.Controls.Add(this.btnMSB);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMSB;
        private System.Windows.Forms.Button btnMSBTitulo;
        private System.Windows.Forms.Button btnMSBTituloPlusPlus;
        private System.Windows.Forms.Label txtResult;
        private System.Windows.Forms.Button btnYesNo;
        private System.Windows.Forms.Button btnIcon;
        private System.Windows.Forms.Button btnFocus;
    }
}

