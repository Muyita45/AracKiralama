namespace AracKiralama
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
            this.btnMusteriGiris = new System.Windows.Forms.Button();
            this.btnYetkiliGiris = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnMusteriGiris
            // 
            this.btnMusteriGiris.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnMusteriGiris.BackColor = System.Drawing.Color.Transparent;
            this.btnMusteriGiris.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnMusteriGiris.Font = new System.Drawing.Font("Segoe UI", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnMusteriGiris.ForeColor = System.Drawing.Color.White;
            this.btnMusteriGiris.Location = new System.Drawing.Point(205, 151);
            this.btnMusteriGiris.Name = "btnMusteriGiris";
            this.btnMusteriGiris.Size = new System.Drawing.Size(175, 54);
            this.btnMusteriGiris.TabIndex = 0;
            this.btnMusteriGiris.Text = "Müsteri";
            this.btnMusteriGiris.UseVisualStyleBackColor = false;
            this.btnMusteriGiris.Click += new System.EventHandler(this.btnMusteriGiris_Click);
            // 
            // btnYetkiliGiris
            // 
            this.btnYetkiliGiris.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnYetkiliGiris.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnYetkiliGiris.Font = new System.Drawing.Font("Segoe UI", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYetkiliGiris.ForeColor = System.Drawing.Color.White;
            this.btnYetkiliGiris.Location = new System.Drawing.Point(205, 211);
            this.btnYetkiliGiris.Name = "btnYetkiliGiris";
            this.btnYetkiliGiris.Size = new System.Drawing.Size(175, 54);
            this.btnYetkiliGiris.TabIndex = 1;
            this.btnYetkiliGiris.Text = "Yetkili";
            this.btnYetkiliGiris.UseVisualStyleBackColor = true;
            this.btnYetkiliGiris.Click += new System.EventHandler(this.btnYetkiliGiris_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(147, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(290, 90);
            this.label1.TabIndex = 2;
            this.label1.Text = "Muyita Kiralama\r\n\r\n";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::AracKiralama.Properties.Resources._772869E9_5DF6_4DA9_991C_5BB83B375C68_;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(574, 467);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnYetkiliGiris);
            this.Controls.Add(this.btnMusteriGiris);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMusteriGiris;
        private System.Windows.Forms.Button btnYetkiliGiris;
        private System.Windows.Forms.Label label1;
    }
}

