namespace EJERCICIO8
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtOracion = new System.Windows.Forms.TextBox();
            this.btncontar = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "ESCRIBE UNA ORACION";
            // 
            // txtOracion
            // 
            this.txtOracion.Location = new System.Drawing.Point(47, 101);
            this.txtOracion.Multiline = true;
            this.txtOracion.Name = "txtOracion";
            this.txtOracion.Size = new System.Drawing.Size(193, 26);
            this.txtOracion.TabIndex = 1;
            this.txtOracion.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btncontar
            // 
            this.btncontar.Location = new System.Drawing.Point(47, 152);
            this.btncontar.Name = "btncontar";
            this.btncontar.Size = new System.Drawing.Size(75, 43);
            this.btncontar.TabIndex = 2;
            this.btncontar.Text = "contar palabra";
            this.btncontar.UseVisualStyleBackColor = true;
            this.btncontar.Click += new System.EventHandler(this.btncontar_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Location = new System.Drawing.Point(43, 217);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(82, 20);
            this.lblResultado.TabIndex = 3;
            this.lblResultado.Text = "Resultado";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 450);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btncontar);
            this.Controls.Add(this.txtOracion);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOracion;
        private System.Windows.Forms.Button btncontar;
        private System.Windows.Forms.Label lblResultado;
    }
}

