namespace Latihan3Jauharil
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
            this.b_persegi = new System.Windows.Forms.Button();
            this.b_persegi_panjang = new System.Windows.Forms.Button();
            this.B_delete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // b_persegi
            // 
            this.b_persegi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_persegi.Location = new System.Drawing.Point(335, 97);
            this.b_persegi.Name = "b_persegi";
            this.b_persegi.Size = new System.Drawing.Size(162, 28);
            this.b_persegi.TabIndex = 0;
            this.b_persegi.Text = "Hitung Luas Persegi";
            this.b_persegi.UseVisualStyleBackColor = true;
            this.b_persegi.Click += new System.EventHandler(this.b_persegi_Click);
            // 
            // b_persegi_panjang
            // 
            this.b_persegi_panjang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.b_persegi_panjang.Location = new System.Drawing.Point(289, 144);
            this.b_persegi_panjang.Name = "b_persegi_panjang";
            this.b_persegi_panjang.Size = new System.Drawing.Size(260, 39);
            this.b_persegi_panjang.TabIndex = 1;
            this.b_persegi_panjang.Text = "Hitung Luas Persegi Panjang";
            this.b_persegi_panjang.UseVisualStyleBackColor = true;
            this.b_persegi_panjang.Click += new System.EventHandler(this.b_persegi_panjang_Click);
            // 
            // B_delete
            // 
            this.B_delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B_delete.Location = new System.Drawing.Point(364, 215);
            this.B_delete.Name = "B_delete";
            this.B_delete.Size = new System.Drawing.Size(103, 57);
            this.B_delete.TabIndex = 2;
            this.B_delete.Text = "Keluar";
            this.B_delete.UseVisualStyleBackColor = true;
            this.B_delete.Click += new System.EventHandler(this.B_delete_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(398, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Pilihan Menu";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.B_delete);
            this.Controls.Add(this.b_persegi_panjang);
            this.Controls.Add(this.b_persegi);
            this.Name = "Form1";
            this.Text = "Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button b_persegi;
        private System.Windows.Forms.Button b_persegi_panjang;
        private System.Windows.Forms.Button B_delete;
        private System.Windows.Forms.Label label1;
    }
}

