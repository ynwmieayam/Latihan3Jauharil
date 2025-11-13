namespace Latihan3Jauharil
{
    partial class Luas_persegi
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
            this.b_hitung = new System.Windows.Forms.Button();
            this.tsisi = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label_hasil = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // b_hitung
            // 
            this.b_hitung.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_hitung.Location = new System.Drawing.Point(333, 145);
            this.b_hitung.Name = "b_hitung";
            this.b_hitung.Size = new System.Drawing.Size(100, 35);
            this.b_hitung.TabIndex = 0;
            this.b_hitung.Text = "hitung";
            this.b_hitung.UseVisualStyleBackColor = true;
            this.b_hitung.Click += new System.EventHandler(this.b_hitung_Click);
            // 
            // tsisi
            // 
            this.tsisi.Location = new System.Drawing.Point(333, 119);
            this.tsisi.Name = "tsisi";
            this.tsisi.Size = new System.Drawing.Size(100, 20);
            this.tsisi.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(320, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "hitung luas persegi";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(283, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "sisi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(330, 194);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "hasil";
            // 
            // label_hasil
            // 
            this.label_hasil.AutoSize = true;
            this.label_hasil.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_hasil.Location = new System.Drawing.Point(369, 194);
            this.label_hasil.Name = "label_hasil";
            this.label_hasil.Size = new System.Drawing.Size(14, 18);
            this.label_hasil.TabIndex = 5;
            this.label_hasil.Text = "-";
            this.label_hasil.Click += new System.EventHandler(this.label_hasil_Click);
            // 
            // Luas_persegi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label_hasil);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tsisi);
            this.Controls.Add(this.b_hitung);
            this.Name = "Luas_persegi";
            this.Text = "Luas Persegi";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button b_hitung;
        private System.Windows.Forms.TextBox tsisi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label_hasil;
    }
}