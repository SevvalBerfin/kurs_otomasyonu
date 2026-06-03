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
            this.components = new System.ComponentModel.Container();
            this.btn_ogr = new System.Windows.Forms.Button();
            this.btn_ogrkur = new System.Windows.Forms.Button();
            this.btn_kur = new System.Windows.Forms.Button();
            this.lbl_tarih = new System.Windows.Forms.Label();
            this.lbl_saat = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // btn_ogr
            // 
            this.btn_ogr.BackColor = System.Drawing.Color.Transparent;
            this.btn_ogr.FlatAppearance.BorderSize = 0;
            this.btn_ogr.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_ogr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ogr.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ogr.ForeColor = System.Drawing.Color.Ivory;
            this.btn_ogr.Location = new System.Drawing.Point(1086, 110);
            this.btn_ogr.Name = "btn_ogr";
            this.btn_ogr.Size = new System.Drawing.Size(185, 66);
            this.btn_ogr.TabIndex = 0;
            this.btn_ogr.Text = "Öğrenci Yönetimi";
            this.btn_ogr.UseVisualStyleBackColor = false;
            this.btn_ogr.Click += new System.EventHandler(this.btn_ogr_Click);
            // 
            // btn_ogrkur
            // 
            this.btn_ogrkur.BackColor = System.Drawing.Color.Transparent;
            this.btn_ogrkur.FlatAppearance.BorderSize = 0;
            this.btn_ogrkur.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_ogrkur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ogrkur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_ogrkur.ForeColor = System.Drawing.SystemColors.Info;
            this.btn_ogrkur.Location = new System.Drawing.Point(1095, 357);
            this.btn_ogrkur.Name = "btn_ogrkur";
            this.btn_ogrkur.Size = new System.Drawing.Size(157, 66);
            this.btn_ogrkur.TabIndex = 1;
            this.btn_ogrkur.Text = "Kurs İşlemleri";
            this.btn_ogrkur.UseVisualStyleBackColor = false;
            this.btn_ogrkur.Click += new System.EventHandler(this.btn_ogrkur_Click);
            // 
            // btn_kur
            // 
            this.btn_kur.BackColor = System.Drawing.Color.Transparent;
            this.btn_kur.FlatAppearance.BorderSize = 0;
            this.btn_kur.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_kur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_kur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_kur.ForeColor = System.Drawing.SystemColors.Info;
            this.btn_kur.Location = new System.Drawing.Point(1086, 233);
            this.btn_kur.Name = "btn_kur";
            this.btn_kur.Size = new System.Drawing.Size(166, 66);
            this.btn_kur.TabIndex = 2;
            this.btn_kur.Text = "Kurs Yönetimi";
            this.btn_kur.UseVisualStyleBackColor = false;
            this.btn_kur.Click += new System.EventHandler(this.btn_kur_Click);
            // 
            // lbl_tarih
            // 
            this.lbl_tarih.AutoSize = true;
            this.lbl_tarih.BackColor = System.Drawing.Color.Transparent;
            this.lbl_tarih.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_tarih.ForeColor = System.Drawing.Color.Ivory;
            this.lbl_tarih.Location = new System.Drawing.Point(75, 22);
            this.lbl_tarih.Name = "lbl_tarih";
            this.lbl_tarih.Size = new System.Drawing.Size(50, 25);
            this.lbl_tarih.TabIndex = 3;
            this.lbl_tarih.Text = "tarih";
            // 
            // lbl_saat
            // 
            this.lbl_saat.AutoSize = true;
            this.lbl_saat.BackColor = System.Drawing.Color.Transparent;
            this.lbl_saat.Font = new System.Drawing.Font("Bahnschrift", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_saat.ForeColor = System.Drawing.Color.Ivory;
            this.lbl_saat.Location = new System.Drawing.Point(84, 59);
            this.lbl_saat.Name = "lbl_saat";
            this.lbl_saat.Size = new System.Drawing.Size(56, 28);
            this.lbl_saat.TabIndex = 4;
            this.lbl_saat.Text = "saat";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form_AnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::kurs_otomasyonu.Properties.Resources.ChatGPT_Image_26_May_2026_19_42_50;
            this.ClientSize = new System.Drawing.Size(1466, 714);
            this.Controls.Add(this.lbl_saat);
            this.Controls.Add(this.lbl_tarih);
            this.Controls.Add(this.btn_kur);
            this.Controls.Add(this.btn_ogrkur);
            this.Controls.Add(this.btn_ogr);
            this.Name = "Form_AnaSayfa";
            this.Text = "Form_AnaSayfa";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form_AnaSayfa_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_ogr;
        private System.Windows.Forms.Button btn_ogrkur;
        private System.Windows.Forms.Button btn_kur;
        private System.Windows.Forms.Label lbl_tarih;
        private System.Windows.Forms.Label lbl_saat;
        private System.Windows.Forms.Timer timer1;
    }
}