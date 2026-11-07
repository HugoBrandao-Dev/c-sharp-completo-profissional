namespace aula134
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
            this.btnPrinc = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.txtContador = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnPrinc
            // 
            this.btnPrinc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrinc.Location = new System.Drawing.Point(13, 145);
            this.btnPrinc.Name = "btnPrinc";
            this.btnPrinc.Size = new System.Drawing.Size(194, 76);
            this.btnPrinc.TabIndex = 0;
            this.btnPrinc.Text = "Principal";
            this.btnPrinc.UseVisualStyleBackColor = true;
            this.btnPrinc.Click += new System.EventHandler(this.btnPrinc_Click);
            // 
            // btnStart
            // 
            this.btnStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(213, 145);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(194, 76);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "Iniciar";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // txtContador
            // 
            this.txtContador.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.txtContador.Font = new System.Drawing.Font("Franklin Gothic Medium", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContador.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtContador.Location = new System.Drawing.Point(13, 13);
            this.txtContador.Name = "txtContador";
            this.txtContador.Size = new System.Drawing.Size(394, 110);
            this.txtContador.TabIndex = 2;
            this.txtContador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(419, 233);
            this.Controls.Add(this.txtContador);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnPrinc);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPrinc;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label txtContador;
    }
}

