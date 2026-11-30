namespace HospitalDeLaSolidaridadDeLosOlivos
{
    partial class cuReportes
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnReporte_Actualizar = new System.Windows.Forms.Button();
            this.txtReporte = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnReporte_Actualizar
            // 
            this.btnReporte_Actualizar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReporte_Actualizar.Font = new System.Drawing.Font("Arial", 10F);
            this.btnReporte_Actualizar.Location = new System.Drawing.Point(0, 0);
            this.btnReporte_Actualizar.Name = "btnReporte_Actualizar";
            this.btnReporte_Actualizar.Size = new System.Drawing.Size(732, 40);
            this.btnReporte_Actualizar.TabIndex = 16;
            this.btnReporte_Actualizar.Text = "Actualizar reporte";
            this.btnReporte_Actualizar.UseVisualStyleBackColor = true;
            this.btnReporte_Actualizar.Click += new System.EventHandler(this.btnReporte_Actualizar_Click);
            // 
            // txtReporte
            // 
            this.txtReporte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReporte.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtReporte.Location = new System.Drawing.Point(0, 40);
            this.txtReporte.Name = "txtReporte";
            this.txtReporte.Size = new System.Drawing.Size(732, 27);
            this.txtReporte.TabIndex = 17;
            // 
            // cuReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtReporte);
            this.Controls.Add(this.btnReporte_Actualizar);
            this.Name = "cuReportes";
            this.Size = new System.Drawing.Size(732, 553);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReporte_Actualizar;
        private System.Windows.Forms.TextBox txtReporte;
    }
}
