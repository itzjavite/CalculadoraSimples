namespace CalculadoraSimples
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
            this.txbn1 = new System.Windows.Forms.TextBox();
            this.txbn2 = new System.Windows.Forms.TextBox();
            this.lbln1 = new System.Windows.Forms.Label();
            this.lbln2 = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.cmbOperacao = new System.Windows.Forms.ComboBox();
            this.lblOperacao = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txbn1
            // 
            this.txbn1.Location = new System.Drawing.Point(379, 63);
            this.txbn1.Name = "txbn1";
            this.txbn1.Size = new System.Drawing.Size(100, 20);
            this.txbn1.TabIndex = 0;
            // 
            // txbn2
            // 
            this.txbn2.Location = new System.Drawing.Point(379, 116);
            this.txbn2.Name = "txbn2";
            this.txbn2.Size = new System.Drawing.Size(100, 20);
            this.txbn2.TabIndex = 1;
            // 
            // lbln1
            // 
            this.lbln1.AutoSize = true;
            this.lbln1.BackColor = System.Drawing.SystemColors.Window;
            this.lbln1.Location = new System.Drawing.Point(317, 66);
            this.lbln1.Name = "lbln1";
            this.lbln1.Size = new System.Drawing.Size(56, 13);
            this.lbln1.TabIndex = 2;
            this.lbln1.Text = "Número 1:";
            // 
            // lbln2
            // 
            this.lbln2.AutoSize = true;
            this.lbln2.BackColor = System.Drawing.SystemColors.Window;
            this.lbln2.Location = new System.Drawing.Point(317, 119);
            this.lbln2.Name = "lbln2";
            this.lbln2.Size = new System.Drawing.Size(56, 13);
            this.lbln2.TabIndex = 3;
            this.lbln2.Text = "Número 2:";
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(320, 213);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(159, 26);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // cmbOperacao
            // 
            this.cmbOperacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperacao.FormattingEnabled = true;
            this.cmbOperacao.Items.AddRange(new object[] {
            "Adição",
            "Subtração",
            "Multiplicação",
            "Divisão"});
            this.cmbOperacao.Location = new System.Drawing.Point(379, 166);
            this.cmbOperacao.Name = "cmbOperacao";
            this.cmbOperacao.Size = new System.Drawing.Size(100, 21);
            this.cmbOperacao.TabIndex = 5;
            // 
            // lblOperacao
            // 
            this.lblOperacao.AutoSize = true;
            this.lblOperacao.BackColor = System.Drawing.SystemColors.Window;
            this.lblOperacao.Location = new System.Drawing.Point(316, 169);
            this.lblOperacao.Name = "lblOperacao";
            this.lblOperacao.Size = new System.Drawing.Size(57, 13);
            this.lblOperacao.TabIndex = 6;
            this.lblOperacao.Text = "Operacão:";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.BackColor = System.Drawing.SystemColors.Window;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.lblResultado.Location = new System.Drawing.Point(325, 278);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(154, 33);
            this.lblResultado.TabIndex = 7;
            this.lblResultado.Text = "Resultado:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::CalculadoraSimples.Properties.Resources._95865f5748f567aa6644ea03dd5d25ba;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblOperacao);
            this.Controls.Add(this.cmbOperacao);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.lbln2);
            this.Controls.Add(this.lbln1);
            this.Controls.Add(this.txbn2);
            this.Controls.Add(this.txbn1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txbn1;
        private System.Windows.Forms.TextBox txbn2;
        private System.Windows.Forms.Label lbln1;
        private System.Windows.Forms.Label lbln2;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ComboBox cmbOperacao;
        private System.Windows.Forms.Label lblOperacao;
        private System.Windows.Forms.Label lblResultado;
    }
}

