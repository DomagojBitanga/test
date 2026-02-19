namespace test
{
    partial class Form2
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
            this.txtNaziv = new System.Windows.Forms.TextBox();
            this.txtRedatelj = new System.Windows.Forms.TextBox();
            this.dtpGodina = new System.Windows.Forms.DateTimePicker();
            this.cmbZanr = new System.Windows.Forms.ComboBox();
            this.numTrajanje = new System.Windows.Forms.NumericUpDown();
            this.chkPogledano = new System.Windows.Forms.CheckBox();
            this.btnSpremi = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numTrajanje)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNaziv
            // 
            this.txtNaziv.Location = new System.Drawing.Point(139, 12);
            this.txtNaziv.Name = "txtNaziv";
            this.txtNaziv.Size = new System.Drawing.Size(183, 20);
            this.txtNaziv.TabIndex = 0;
            this.txtNaziv.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtRedatelj
            // 
            this.txtRedatelj.Location = new System.Drawing.Point(137, 50);
            this.txtRedatelj.Name = "txtRedatelj";
            this.txtRedatelj.Size = new System.Drawing.Size(182, 20);
            this.txtRedatelj.TabIndex = 1;
            this.txtRedatelj.TextChanged += new System.EventHandler(this.txtRedatelj_TextChanged);
            // 
            // dtpGodina
            // 
            this.dtpGodina.Location = new System.Drawing.Point(139, 86);
            this.dtpGodina.Name = "dtpGodina";
            this.dtpGodina.Size = new System.Drawing.Size(183, 20);
            this.dtpGodina.TabIndex = 2;
            // 
            // cmbZanr
            // 
            this.cmbZanr.FormattingEnabled = true;
            this.cmbZanr.Items.AddRange(new object[] {
            "Akcija",
            "Komedija",
            "Horor",
            "Drama",
            "SF"});
            this.cmbZanr.Location = new System.Drawing.Point(139, 128);
            this.cmbZanr.Name = "cmbZanr";
            this.cmbZanr.Size = new System.Drawing.Size(182, 21);
            this.cmbZanr.TabIndex = 3;
            // 
            // numTrajanje
            // 
            this.numTrajanje.Location = new System.Drawing.Point(139, 167);
            this.numTrajanje.Name = "numTrajanje";
            this.numTrajanje.Size = new System.Drawing.Size(180, 20);
            this.numTrajanje.TabIndex = 4;
            // 
            // chkPogledano
            // 
            this.chkPogledano.AutoSize = true;
            this.chkPogledano.Location = new System.Drawing.Point(139, 202);
            this.chkPogledano.Name = "chkPogledano";
            this.chkPogledano.Size = new System.Drawing.Size(77, 17);
            this.chkPogledano.TabIndex = 5;
            this.chkPogledano.Text = "Pogledano";
            this.chkPogledano.UseVisualStyleBackColor = true;
            // 
            // btnSpremi
            // 
            this.btnSpremi.Location = new System.Drawing.Point(150, 240);
            this.btnSpremi.Name = "btnSpremi";
            this.btnSpremi.Size = new System.Drawing.Size(108, 31);
            this.btnSpremi.TabIndex = 6;
            this.btnSpremi.Text = "Spremi";
            this.btnSpremi.UseVisualStyleBackColor = true;
            this.btnSpremi.Click += new System.EventHandler(this.btnSpremi_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(96, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Naziv:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(84, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Redatelj:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(96, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Datum:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(96, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Žanr:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(88, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Trajanje";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSpremi);
            this.Controls.Add(this.chkPogledano);
            this.Controls.Add(this.numTrajanje);
            this.Controls.Add(this.cmbZanr);
            this.Controls.Add(this.dtpGodina);
            this.Controls.Add(this.txtRedatelj);
            this.Controls.Add(this.txtNaziv);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.numTrajanje)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNaziv;
        private System.Windows.Forms.TextBox txtRedatelj;
        private System.Windows.Forms.DateTimePicker dtpGodina;
        private System.Windows.Forms.ComboBox cmbZanr;
        private System.Windows.Forms.NumericUpDown numTrajanje;
        private System.Windows.Forms.CheckBox chkPogledano;
        private System.Windows.Forms.Button btnSpremi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}