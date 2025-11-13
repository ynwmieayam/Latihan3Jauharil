namespace Latihan3Jauharil
{
    partial class Persegi_Panjang_Form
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_panjang = new System.Windows.Forms.TextBox();
            this.textBox_lebar = new System.Windows.Forms.TextBox();
            this.button_hitung = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label_hasil = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(307, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(280, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hitung Luas Persegi Panjang";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(308, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Panjang";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(320, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Lebar";
            // 
            // textBox_panjang
            // 
            this.textBox_panjang.Location = new System.Drawing.Point(377, 128);
            this.textBox_panjang.Name = "textBox_panjang";
            this.textBox_panjang.Size = new System.Drawing.Size(100, 20);
            this.textBox_panjang.TabIndex = 3;
            this.textBox_panjang.TextChanged += new System.EventHandler(this.textBox_panjang_TextChanged);
            // 
            // textBox_lebar
            // 
            this.textBox_lebar.Location = new System.Drawing.Point(376, 177);
            this.textBox_lebar.Name = "textBox_lebar";
            this.textBox_lebar.Size = new System.Drawing.Size(100, 20);
            this.textBox_lebar.TabIndex = 4;
            // 
            // button_hitung
            // 
            this.button_hitung.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_hitung.Location = new System.Drawing.Point(376, 232);
            this.button_hitung.Name = "button_hitung";
            this.button_hitung.Size = new System.Drawing.Size(75, 23);
            this.button_hitung.TabIndex = 5;
            this.button_hitung.Text = "hitung";
            this.button_hitung.UseVisualStyleBackColor = true;
            this.button_hitung.Click += new System.EventHandler(this.button_hitung_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(268, 279);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Luas Persegi Panjang=";
            // 
            // label_hasil
            // 
            this.label_hasil.AutoSize = true;
            this.label_hasil.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_hasil.Location = new System.Drawing.Point(441, 277);
            this.label_hasil.Name = "label_hasil";
            this.label_hasil.Size = new System.Drawing.Size(14, 18);
            this.label_hasil.TabIndex = 7;
            this.label_hasil.Text = "-";
            // 
            // Persegi_Panjang_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label_hasil);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button_hitung);
            this.Controls.Add(this.textBox_lebar);
            this.Controls.Add(this.textBox_panjang);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Persegi_Panjang_Form";
            this.Text = "Luas Persegi Panjang";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_panjang;
        private System.Windows.Forms.TextBox textBox_lebar;
        private System.Windows.Forms.Button button_hitung;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label_hasil;
    }
}