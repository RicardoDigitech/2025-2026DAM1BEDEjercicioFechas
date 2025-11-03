namespace _2025_2026_DAM_1B_ED_Ejercicio_Fechas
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
            this.mcNacimiento = new System.Windows.Forms.MonthCalendar();
            this.SuspendLayout();
            // 
            // mcNacimiento
            // 
            this.mcNacimiento.Location = new System.Drawing.Point(18, 18);
            this.mcNacimiento.Name = "mcNacimiento";
            this.mcNacimiento.TabIndex = 0;
            this.mcNacimiento.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.mcNacimiento_DateChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mcNacimiento);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MonthCalendar mcNacimiento;
    }
}

