namespace test
{
    partial class Form3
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
            this.txtPretraga = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnPretrazi = new System.Windows.Forms.Button();
            this.lstFilmovi = new System.Windows.Forms.ListBox();
            this.Inm = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtPretraga
            // 
            this.txtPretraga.Location = new System.Drawing.Point(141, 34);
            this.txtPretraga.Name = "txtPretraga";
            this.txtPretraga.Size = new System.Drawing.Size(157, 20);
            this.txtPretraga.TabIndex = 0;
            this.txtPretraga.TextChanged += new System.EventHandler(this.txtPretraga_TextChanged);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // btnPretrazi
            // 
            this.btnPretrazi.Location = new System.Drawing.Point(141, 74);
            this.btnPretrazi.Name = "btnPretrazi";
            this.btnPretrazi.Size = new System.Drawing.Size(157, 28);
            this.btnPretrazi.TabIndex = 2;
            this.btnPretrazi.Text = "Pretraži / Osvježi";
            this.btnPretrazi.UseVisualStyleBackColor = true;
            this.btnPretrazi.Click += new System.EventHandler(this.btnPretrazi_Click);
            // 
            // lstFilmovi
            // 
            this.lstFilmovi.FormattingEnabled = true;
            this.lstFilmovi.Location = new System.Drawing.Point(141, 133);
            this.lstFilmovi.Name = "lstFilmovi";
            this.lstFilmovi.Size = new System.Drawing.Size(199, 82);
            this.lstFilmovi.TabIndex = 3;
            // 
            // Inm
            // 
            this.Inm.AutoSize = true;
            this.Inm.Location = new System.Drawing.Point(108, 37);
            this.Inm.Name = "Inm";
            this.Inm.Size = new System.Drawing.Size(27, 13);
            this.Inm.TabIndex = 4;
            this.Inm.Text = "Ime:";
            this.Inm.Click += new System.EventHandler(this.Inm_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Inm);
            this.Controls.Add(this.lstFilmovi);
            this.Controls.Add(this.btnPretrazi);
            this.Controls.Add(this.txtPretraga);
            this.Name = "Form3";
            this.Text = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPretraga;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btnPretrazi;
        private System.Windows.Forms.ListBox lstFilmovi;
        private System.Windows.Forms.Label Inm;
    }
}