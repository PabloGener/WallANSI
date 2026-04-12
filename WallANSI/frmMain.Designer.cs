namespace WallANSI
{
    partial class frmMain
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
            this.gbAreaTrabajo = new System.Windows.Forms.GroupBox();
            this.gbBoveda = new System.Windows.Forms.GroupBox();
            this.cmdPegar = new System.Windows.Forms.Button();
            this.cmdGuardarBoveda = new System.Windows.Forms.Button();
            this.cmdCerrarBoveda = new System.Windows.Forms.Button();
            this.rtfBoveda = new System.Windows.Forms.RichTextBox();
            this.txtSecuencia = new System.Windows.Forms.RichTextBox();
            this.gbColores = new System.Windows.Forms.GroupBox();
            this.cmdBlancoB = new System.Windows.Forms.Button();
            this.cmdCianB = new System.Windows.Forms.Button();
            this.cmdMagentaB = new System.Windows.Forms.Button();
            this.cmdAzulB = new System.Windows.Forms.Button();
            this.cmdAmarilloB = new System.Windows.Forms.Button();
            this.cmdVerdeB = new System.Windows.Forms.Button();
            this.cmdRojoB = new System.Windows.Forms.Button();
            this.cmdBlanco = new System.Windows.Forms.Button();
            this.cmdCian = new System.Windows.Forms.Button();
            this.cmdMagenta = new System.Windows.Forms.Button();
            this.cmdAzul = new System.Windows.Forms.Button();
            this.cmdAmarillo = new System.Windows.Forms.Button();
            this.cmdVerde = new System.Windows.Forms.Button();
            this.cmdRojo = new System.Windows.Forms.Button();
            this.cmdNegro = new System.Windows.Forms.Button();
            this.nmrEspaciado = new System.Windows.Forms.NumericUpDown();
            this.lblEspaciado = new System.Windows.Forms.Label();
            this.rtfFondo = new System.Windows.Forms.RichTextBox();
            this.cmdHacer = new System.Windows.Forms.Button();
            this.lblSecuencia = new System.Windows.Forms.Label();
            this.gbAreaTrabajo.SuspendLayout();
            this.gbBoveda.SuspendLayout();
            this.gbColores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nmrEspaciado)).BeginInit();
            this.SuspendLayout();
            // 
            // gbAreaTrabajo
            // 
            this.gbAreaTrabajo.Controls.Add(this.gbBoveda);
            this.gbAreaTrabajo.Controls.Add(this.txtSecuencia);
            this.gbAreaTrabajo.Controls.Add(this.gbColores);
            this.gbAreaTrabajo.Controls.Add(this.nmrEspaciado);
            this.gbAreaTrabajo.Controls.Add(this.lblEspaciado);
            this.gbAreaTrabajo.Controls.Add(this.rtfFondo);
            this.gbAreaTrabajo.Controls.Add(this.cmdHacer);
            this.gbAreaTrabajo.Controls.Add(this.lblSecuencia);
            this.gbAreaTrabajo.Location = new System.Drawing.Point(12, 40);
            this.gbAreaTrabajo.Name = "gbAreaTrabajo";
            this.gbAreaTrabajo.Size = new System.Drawing.Size(776, 398);
            this.gbAreaTrabajo.TabIndex = 0;
            this.gbAreaTrabajo.TabStop = false;
            // 
            // gbBoveda
            // 
            this.gbBoveda.Controls.Add(this.cmdPegar);
            this.gbBoveda.Controls.Add(this.cmdGuardarBoveda);
            this.gbBoveda.Controls.Add(this.cmdCerrarBoveda);
            this.gbBoveda.Controls.Add(this.rtfBoveda);
            this.gbBoveda.Location = new System.Drawing.Point(263, 87);
            this.gbBoveda.Name = "gbBoveda";
            this.gbBoveda.Size = new System.Drawing.Size(212, 265);
            this.gbBoveda.TabIndex = 9;
            this.gbBoveda.TabStop = false;
            this.gbBoveda.Visible = false;
            // 
            // cmdPegar
            // 
            this.cmdPegar.Image = global::WallANSI.Properties.Resources.pegar;
            this.cmdPegar.Location = new System.Drawing.Point(10, 19);
            this.cmdPegar.Name = "cmdPegar";
            this.cmdPegar.Size = new System.Drawing.Size(31, 31);
            this.cmdPegar.TabIndex = 3;
            this.cmdPegar.UseVisualStyleBackColor = true;
            this.cmdPegar.Click += new System.EventHandler(this.cmdPegar_Click);
            // 
            // cmdGuardarBoveda
            // 
            this.cmdGuardarBoveda.Image = global::WallANSI.Properties.Resources.guardar;
            this.cmdGuardarBoveda.Location = new System.Drawing.Point(10, 230);
            this.cmdGuardarBoveda.Name = "cmdGuardarBoveda";
            this.cmdGuardarBoveda.Size = new System.Drawing.Size(31, 31);
            this.cmdGuardarBoveda.TabIndex = 2;
            this.cmdGuardarBoveda.UseVisualStyleBackColor = true;
            this.cmdGuardarBoveda.Click += new System.EventHandler(this.cmdGuardarBoveda_Click);
            // 
            // cmdCerrarBoveda
            // 
            this.cmdCerrarBoveda.Location = new System.Drawing.Point(175, 4);
            this.cmdCerrarBoveda.Name = "cmdCerrarBoveda";
            this.cmdCerrarBoveda.Size = new System.Drawing.Size(31, 19);
            this.cmdCerrarBoveda.TabIndex = 1;
            this.cmdCerrarBoveda.Text = "X";
            this.cmdCerrarBoveda.UseVisualStyleBackColor = true;
            this.cmdCerrarBoveda.Click += new System.EventHandler(this.cmdCerrarBoveda_Click);
            // 
            // rtfBoveda
            // 
            this.rtfBoveda.BackColor = System.Drawing.Color.Black;
            this.rtfBoveda.Font = new System.Drawing.Font("Courier New", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtfBoveda.ForeColor = System.Drawing.Color.White;
            this.rtfBoveda.Location = new System.Drawing.Point(10, 49);
            this.rtfBoveda.Name = "rtfBoveda";
            this.rtfBoveda.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtfBoveda.Size = new System.Drawing.Size(196, 176);
            this.rtfBoveda.TabIndex = 0;
            this.rtfBoveda.Text = "";
            this.rtfBoveda.WordWrap = false;
            // 
            // txtSecuencia
            // 
            this.txtSecuencia.BackColor = System.Drawing.Color.Black;
            this.txtSecuencia.Font = new System.Drawing.Font("Courier New", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSecuencia.ForeColor = System.Drawing.Color.White;
            this.txtSecuencia.Location = new System.Drawing.Point(147, 13);
            this.txtSecuencia.MaxLength = 15;
            this.txtSecuencia.Name = "txtSecuencia";
            this.txtSecuencia.Size = new System.Drawing.Size(138, 23);
            this.txtSecuencia.TabIndex = 8;
            this.txtSecuencia.Text = "";
            // 
            // gbColores
            // 
            this.gbColores.Controls.Add(this.cmdBlancoB);
            this.gbColores.Controls.Add(this.cmdCianB);
            this.gbColores.Controls.Add(this.cmdMagentaB);
            this.gbColores.Controls.Add(this.cmdAzulB);
            this.gbColores.Controls.Add(this.cmdAmarilloB);
            this.gbColores.Controls.Add(this.cmdVerdeB);
            this.gbColores.Controls.Add(this.cmdRojoB);
            this.gbColores.Controls.Add(this.cmdBlanco);
            this.gbColores.Controls.Add(this.cmdCian);
            this.gbColores.Controls.Add(this.cmdMagenta);
            this.gbColores.Controls.Add(this.cmdAzul);
            this.gbColores.Controls.Add(this.cmdAmarillo);
            this.gbColores.Controls.Add(this.cmdVerde);
            this.gbColores.Controls.Add(this.cmdRojo);
            this.gbColores.Controls.Add(this.cmdNegro);
            this.gbColores.Location = new System.Drawing.Point(291, 156);
            this.gbColores.Name = "gbColores";
            this.gbColores.Size = new System.Drawing.Size(163, 129);
            this.gbColores.TabIndex = 7;
            this.gbColores.TabStop = false;
            this.gbColores.Visible = false;
            // 
            // cmdBlancoB
            // 
            this.cmdBlancoB.BackColor = System.Drawing.Color.White;
            this.cmdBlancoB.Location = new System.Drawing.Point(120, 96);
            this.cmdBlancoB.Name = "cmdBlancoB";
            this.cmdBlancoB.Size = new System.Drawing.Size(32, 23);
            this.cmdBlancoB.TabIndex = 15;
            this.cmdBlancoB.UseVisualStyleBackColor = false;
            this.cmdBlancoB.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdCianB
            // 
            this.cmdCianB.BackColor = System.Drawing.Color.Cyan;
            this.cmdCianB.Location = new System.Drawing.Point(82, 96);
            this.cmdCianB.Name = "cmdCianB";
            this.cmdCianB.Size = new System.Drawing.Size(32, 23);
            this.cmdCianB.TabIndex = 14;
            this.cmdCianB.UseVisualStyleBackColor = false;
            this.cmdCianB.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdMagentaB
            // 
            this.cmdMagentaB.BackColor = System.Drawing.Color.Magenta;
            this.cmdMagentaB.Location = new System.Drawing.Point(44, 96);
            this.cmdMagentaB.Name = "cmdMagentaB";
            this.cmdMagentaB.Size = new System.Drawing.Size(32, 23);
            this.cmdMagentaB.TabIndex = 13;
            this.cmdMagentaB.UseVisualStyleBackColor = false;
            this.cmdMagentaB.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdAzulB
            // 
            this.cmdAzulB.BackColor = System.Drawing.Color.Blue;
            this.cmdAzulB.Location = new System.Drawing.Point(6, 96);
            this.cmdAzulB.Name = "cmdAzulB";
            this.cmdAzulB.Size = new System.Drawing.Size(32, 23);
            this.cmdAzulB.TabIndex = 12;
            this.cmdAzulB.UseVisualStyleBackColor = false;
            this.cmdAzulB.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdAmarilloB
            // 
            this.cmdAmarilloB.BackColor = System.Drawing.Color.Yellow;
            this.cmdAmarilloB.Location = new System.Drawing.Point(120, 67);
            this.cmdAmarilloB.Name = "cmdAmarilloB";
            this.cmdAmarilloB.Size = new System.Drawing.Size(32, 23);
            this.cmdAmarilloB.TabIndex = 11;
            this.cmdAmarilloB.UseVisualStyleBackColor = false;
            this.cmdAmarilloB.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdVerdeB
            // 
            this.cmdVerdeB.BackColor = System.Drawing.Color.Lime;
            this.cmdVerdeB.Location = new System.Drawing.Point(82, 67);
            this.cmdVerdeB.Name = "cmdVerdeB";
            this.cmdVerdeB.Size = new System.Drawing.Size(32, 23);
            this.cmdVerdeB.TabIndex = 10;
            this.cmdVerdeB.UseVisualStyleBackColor = false;
            this.cmdVerdeB.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdRojoB
            // 
            this.cmdRojoB.BackColor = System.Drawing.Color.Red;
            this.cmdRojoB.Location = new System.Drawing.Point(44, 67);
            this.cmdRojoB.Name = "cmdRojoB";
            this.cmdRojoB.Size = new System.Drawing.Size(32, 23);
            this.cmdRojoB.TabIndex = 9;
            this.cmdRojoB.UseVisualStyleBackColor = false;
            this.cmdRojoB.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdBlanco
            // 
            this.cmdBlanco.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmdBlanco.Location = new System.Drawing.Point(120, 38);
            this.cmdBlanco.Name = "cmdBlanco";
            this.cmdBlanco.Size = new System.Drawing.Size(32, 23);
            this.cmdBlanco.TabIndex = 7;
            this.cmdBlanco.UseVisualStyleBackColor = false;
            this.cmdBlanco.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdCian
            // 
            this.cmdCian.BackColor = System.Drawing.Color.DarkCyan;
            this.cmdCian.Location = new System.Drawing.Point(82, 38);
            this.cmdCian.Name = "cmdCian";
            this.cmdCian.Size = new System.Drawing.Size(32, 23);
            this.cmdCian.TabIndex = 6;
            this.cmdCian.UseVisualStyleBackColor = false;
            this.cmdCian.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdMagenta
            // 
            this.cmdMagenta.BackColor = System.Drawing.Color.DarkMagenta;
            this.cmdMagenta.Location = new System.Drawing.Point(44, 38);
            this.cmdMagenta.Name = "cmdMagenta";
            this.cmdMagenta.Size = new System.Drawing.Size(32, 23);
            this.cmdMagenta.TabIndex = 5;
            this.cmdMagenta.UseVisualStyleBackColor = false;
            this.cmdMagenta.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdAzul
            // 
            this.cmdAzul.BackColor = System.Drawing.Color.DarkBlue;
            this.cmdAzul.Location = new System.Drawing.Point(6, 38);
            this.cmdAzul.Name = "cmdAzul";
            this.cmdAzul.Size = new System.Drawing.Size(32, 23);
            this.cmdAzul.TabIndex = 4;
            this.cmdAzul.UseVisualStyleBackColor = false;
            this.cmdAzul.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdAmarillo
            // 
            this.cmdAmarillo.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.cmdAmarillo.Location = new System.Drawing.Point(120, 9);
            this.cmdAmarillo.Name = "cmdAmarillo";
            this.cmdAmarillo.Size = new System.Drawing.Size(32, 23);
            this.cmdAmarillo.TabIndex = 3;
            this.cmdAmarillo.UseVisualStyleBackColor = false;
            this.cmdAmarillo.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdVerde
            // 
            this.cmdVerde.BackColor = System.Drawing.Color.DarkGreen;
            this.cmdVerde.Location = new System.Drawing.Point(82, 9);
            this.cmdVerde.Name = "cmdVerde";
            this.cmdVerde.Size = new System.Drawing.Size(32, 23);
            this.cmdVerde.TabIndex = 2;
            this.cmdVerde.UseVisualStyleBackColor = false;
            this.cmdVerde.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdRojo
            // 
            this.cmdRojo.BackColor = System.Drawing.Color.DarkRed;
            this.cmdRojo.Location = new System.Drawing.Point(44, 9);
            this.cmdRojo.Name = "cmdRojo";
            this.cmdRojo.Size = new System.Drawing.Size(32, 23);
            this.cmdRojo.TabIndex = 1;
            this.cmdRojo.UseVisualStyleBackColor = false;
            this.cmdRojo.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // cmdNegro
            // 
            this.cmdNegro.BackColor = System.Drawing.Color.Black;
            this.cmdNegro.Location = new System.Drawing.Point(6, 9);
            this.cmdNegro.Name = "cmdNegro";
            this.cmdNegro.Size = new System.Drawing.Size(32, 23);
            this.cmdNegro.TabIndex = 0;
            this.cmdNegro.UseVisualStyleBackColor = false;
            this.cmdNegro.Click += new System.EventHandler(this.cambiarColorCaracter);
            // 
            // nmrEspaciado
            // 
            this.nmrEspaciado.Location = new System.Drawing.Point(440, 16);
            this.nmrEspaciado.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nmrEspaciado.Name = "nmrEspaciado";
            this.nmrEspaciado.Size = new System.Drawing.Size(120, 20);
            this.nmrEspaciado.TabIndex = 6;
            // 
            // lblEspaciado
            // 
            this.lblEspaciado.AutoSize = true;
            this.lblEspaciado.Location = new System.Drawing.Point(373, 16);
            this.lblEspaciado.Name = "lblEspaciado";
            this.lblEspaciado.Size = new System.Drawing.Size(60, 13);
            this.lblEspaciado.TabIndex = 5;
            this.lblEspaciado.Text = "Espaciado:";
            // 
            // rtfFondo
            // 
            this.rtfFondo.BackColor = System.Drawing.Color.Black;
            this.rtfFondo.Font = new System.Drawing.Font("Lucida Console", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtfFondo.ForeColor = System.Drawing.Color.White;
            this.rtfFondo.Location = new System.Drawing.Point(9, 49);
            this.rtfFondo.Name = "rtfFondo";
            this.rtfFondo.Size = new System.Drawing.Size(761, 343);
            this.rtfFondo.TabIndex = 4;
            this.rtfFondo.Text = "";
            this.rtfFondo.WordWrap = false;
            this.rtfFondo.MouseUp += new System.Windows.Forms.MouseEventHandler(this.rtfFondo_MouseUp);
            // 
            // cmdHacer
            // 
            this.cmdHacer.Location = new System.Drawing.Point(292, 13);
            this.cmdHacer.Name = "cmdHacer";
            this.cmdHacer.Size = new System.Drawing.Size(75, 23);
            this.cmdHacer.TabIndex = 2;
            this.cmdHacer.Text = "Hacer";
            this.cmdHacer.UseVisualStyleBackColor = true;
            this.cmdHacer.Click += new System.EventHandler(this.cmdHacer_Click);
            // 
            // lblSecuencia
            // 
            this.lblSecuencia.AutoSize = true;
            this.lblSecuencia.Location = new System.Drawing.Point(6, 16);
            this.lblSecuencia.Name = "lblSecuencia";
            this.lblSecuencia.Size = new System.Drawing.Size(135, 13);
            this.lblSecuencia.TabIndex = 0;
            this.lblSecuencia.Text = "Secuenciad de carácteres:";
            // 
            // frmMain
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbAreaTrabajo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.Text = "WallANSI v0.01";
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.frmMain_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.frmMain_DragEnter);
            this.gbAreaTrabajo.ResumeLayout(false);
            this.gbAreaTrabajo.PerformLayout();
            this.gbBoveda.ResumeLayout(false);
            this.gbColores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nmrEspaciado)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAreaTrabajo;
        private System.Windows.Forms.Label lblSecuencia;
        private System.Windows.Forms.Button cmdHacer;
        private System.Windows.Forms.RichTextBox rtfFondo;
        private System.Windows.Forms.NumericUpDown nmrEspaciado;
        private System.Windows.Forms.Label lblEspaciado;
        private System.Windows.Forms.GroupBox gbColores;
        private System.Windows.Forms.Button cmdRojo;
        private System.Windows.Forms.Button cmdNegro;
        private System.Windows.Forms.Button cmdVerde;
        private System.Windows.Forms.Button cmdBlancoB;
        private System.Windows.Forms.Button cmdCianB;
        private System.Windows.Forms.Button cmdMagentaB;
        private System.Windows.Forms.Button cmdAzulB;
        private System.Windows.Forms.Button cmdAmarilloB;
        private System.Windows.Forms.Button cmdVerdeB;
        private System.Windows.Forms.Button cmdRojoB;
        private System.Windows.Forms.Button cmdBlanco;
        private System.Windows.Forms.Button cmdCian;
        private System.Windows.Forms.Button cmdMagenta;
        private System.Windows.Forms.Button cmdAzul;
        private System.Windows.Forms.Button cmdAmarillo;
        private System.Windows.Forms.RichTextBox txtSecuencia;
        private System.Windows.Forms.GroupBox gbBoveda;
        private System.Windows.Forms.RichTextBox rtfBoveda;
        private System.Windows.Forms.Button cmdGuardarBoveda;
        private System.Windows.Forms.Button cmdCerrarBoveda;
        private System.Windows.Forms.Button cmdPegar;
    }
}

