namespace win96
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.pl = new System.Windows.Forms.Label();
            this.pt = new System.Windows.Forms.Label();
            this.lblPuntaje = new System.Windows.Forms.Label();
            this.lblTiempo = new System.Windows.Forms.Label();
            this.timerJuego = new System.Windows.Forms.Timer(this.components);
            this.lblNombre = new System.Windows.Forms.Label();
         //   this.btnPausa = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // pl
            // 
            this.pl.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pl.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pl.Location = new System.Drawing.Point(382, 193);
            this.pl.Name = "pl";
            this.pl.Size = new System.Drawing.Size(25, 24);
            this.pl.TabIndex = 0;
            this.pl.Text = "█";
            this.pl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pt
            // 
            this.pt.BackColor = System.Drawing.Color.Red;
            this.pt.Location = new System.Drawing.Point(127, 110);
            this.pt.Name = "pt";
            this.pt.Size = new System.Drawing.Size(25, 24);
            this.pt.TabIndex = 1;
            // 
            // lblPuntaje
            // 
            this.lblPuntaje.AutoSize = true;
            this.lblPuntaje.Location = new System.Drawing.Point(673, 13);
            this.lblPuntaje.Name = "lblPuntaje";
            this.lblPuntaje.Size = new System.Drawing.Size(35, 13);
            this.lblPuntaje.TabIndex = 2;
            this.lblPuntaje.Text = "label1";
            // 
            // lblTiempo
            // 
            this.lblTiempo.AutoSize = true;
            this.lblTiempo.Location = new System.Drawing.Point(13, 13);
            this.lblTiempo.Name = "lblTiempo";
            this.lblTiempo.Size = new System.Drawing.Size(35, 13);
            this.lblTiempo.TabIndex = 3;
            this.lblTiempo.Text = "label1";
            // 
            // timerJuego
            // 
            this.timerJuego.Interval = 1000;
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(372, 167);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(35, 13);
            this.lblNombre.TabIndex = 4;
            this.lblNombre.Text = "label1";
            // 
            // btnPausa
         
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(756, 450);
            this.Controls.Add(this.btnPausa);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblTiempo);
            this.Controls.Add(this.lblPuntaje);
            this.Controls.Add(this.pt);
            this.Controls.Add(this.pl);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label pl;
        private System.Windows.Forms.Label pt;
        private System.Windows.Forms.Label lblPuntaje;
        private System.Windows.Forms.Label lblTiempo;
        private System.Windows.Forms.Timer timerJuego;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnPausa;
    }
}

