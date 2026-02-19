namespace test
{
    partial class Form4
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
            this.btnStatistika = new System.Windows.Forms.Button();
            this.lstStatistika = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btnStatistika
            // 
            this.btnStatistika.Location = new System.Drawing.Point(148, 56);
            this.btnStatistika.Name = "btnStatistika";
            this.btnStatistika.Size = new System.Drawing.Size(193, 36);
            this.btnStatistika.TabIndex = 0;
            this.btnStatistika.Text = "Broj Filmova po žanrovima";
            this.btnStatistika.UseVisualStyleBackColor = true;
            // 
            // lstStatistika
            // 
            this.lstStatistika.FormattingEnabled = true;
            this.lstStatistika.Location = new System.Drawing.Point(148, 112);
            this.lstStatistika.Name = "lstStatistika";
            this.lstStatistika.Size = new System.Drawing.Size(193, 82);
            this.lstStatistika.TabIndex = 1;
            this.lstStatistika.SelectedIndexChanged += new System.EventHandler(this.lstStatistika_SelectedIndexChanged);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstStatistika);
            this.Controls.Add(this.btnStatistika);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnStatistika;
        private System.Windows.Forms.ListBox lstStatistika;
    }
}