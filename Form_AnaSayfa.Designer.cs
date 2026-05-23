namespace kurs_otomasyonu
{
    partial class Form_AnaSayfa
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
            this.btn_ogr = new System.Windows.Forms.Button();
            this.btn_ogrkur = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_ogr
            // 
            this.btn_ogr.Location = new System.Drawing.Point(65, 228);
            this.btn_ogr.Name = "btn_ogr";
            this.btn_ogr.Size = new System.Drawing.Size(116, 53);
            this.btn_ogr.TabIndex = 0;
            this.btn_ogr.Text = "Öğrenci İşlemleri";
            this.btn_ogr.UseVisualStyleBackColor = true;
            this.btn_ogr.Click += new System.EventHandler(this.btn_ogr_Click);
            // 
            // btn_ogrkur
            // 
            this.btn_ogrkur.Location = new System.Drawing.Point(280, 243);
            this.btn_ogrkur.Name = "btn_ogrkur";
            this.btn_ogrkur.Size = new System.Drawing.Size(75, 23);
            this.btn_ogrkur.TabIndex = 1;
            this.btn_ogrkur.Text = "Kurs İşlemleri";
            this.btn_ogrkur.UseVisualStyleBackColor = true;
            this.btn_ogrkur.Click += new System.EventHandler(this.btn_ogrkur_Click);
            // 
            // Form_AnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_ogrkur);
            this.Controls.Add(this.btn_ogr);
            this.Name = "Form_AnaSayfa";
            this.Text = "Form_AnaSayfa";
            this.Load += new System.EventHandler(this.Form_AnaSayfa_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_ogr;
        private System.Windows.Forms.Button btn_ogrkur;
    }
}