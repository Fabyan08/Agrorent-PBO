namespace praktikum_CRUD.Views.Admin.DataAlat
{
    partial class V_TambahEditAlat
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
            label1 = new Label();
            tbNamaAlat = new TextBox();
            tbDeskripsi = new TextBox();
            label3 = new Label();
            label4 = new Label();
            tbStok = new TextBox();
            label5 = new Label();
            cmbStatus = new ComboBox();
            label6 = new Label();
            tbGambarPath = new TextBox();
            btnPilihGambar = new Button();
            btnSimpan = new Button();
            btnBatal = new Button();
            tbHargaSewa = new TextBox();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 48);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 0;
            label1.Text = "Nama Alat";
            // 
            // tbNamaAlat
            // 
            tbNamaAlat.Location = new Point(23, 66);
            tbNamaAlat.Name = "tbNamaAlat";
            tbNamaAlat.Size = new Size(422, 23);
            tbNamaAlat.TabIndex = 1;
            // 
            // tbDeskripsi
            // 
            tbDeskripsi.Location = new Point(23, 121);
            tbDeskripsi.Multiline = true;
            tbDeskripsi.Name = "tbDeskripsi";
            tbDeskripsi.Size = new Size(422, 68);
            tbDeskripsi.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 103);
            label3.Name = "label3";
            label3.Size = new Size(54, 15);
            label3.TabIndex = 3;
            label3.Text = "Deskripsi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 262);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 5;
            label4.Text = "Stok";
            // 
            // tbStok
            // 
            tbStok.Location = new Point(23, 280);
            tbStok.Name = "tbStok";
            tbStok.Size = new Size(422, 23);
            tbStok.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 324);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 7;
            label5.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(23, 342);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(422, 23);
            cmbStatus.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 380);
            label6.Name = "label6";
            label6.Size = new Size(49, 15);
            label6.TabIndex = 9;
            label6.Text = "Gambar";
            // 
            // tbGambarPath
            // 
            tbGambarPath.Location = new Point(23, 398);
            tbGambarPath.Name = "tbGambarPath";
            tbGambarPath.ReadOnly = true;
            tbGambarPath.Size = new Size(337, 23);
            tbGambarPath.TabIndex = 10;
            tbGambarPath.TextChanged += textBox1_TextChanged;
            // 
            // btnPilihGambar
            // 
            btnPilihGambar.Location = new Point(370, 398);
            btnPilihGambar.Name = "btnPilihGambar";
            btnPilihGambar.Size = new Size(75, 23);
            btnPilihGambar.TabIndex = 11;
            btnPilihGambar.Text = "Pilih...";
            btnPilihGambar.UseVisualStyleBackColor = true;
            btnPilihGambar.Click += btnPilihGambar_Click;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.ForestGreen;
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(291, 468);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(145, 48);
            btnSimpan.TabIndex = 12;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnBatal
            // 
            btnBatal.Location = new Point(23, 468);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(145, 48);
            btnBatal.TabIndex = 13;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnBatal_Click;
            // 
            // tbHargaSewa
            // 
            tbHargaSewa.Location = new Point(23, 225);
            tbHargaSewa.Name = "tbHargaSewa";
            tbHargaSewa.Size = new Size(422, 23);
            tbHargaSewa.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(23, 207);
            label7.Name = "label7";
            label7.Size = new Size(102, 15);
            label7.TabIndex = 15;
            label7.Text = "Harga Sewa / Hari";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Modern No. 20", 21.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Lime;
            label8.Location = new Point(90, 9);
            label8.Name = "label8";
            label8.Size = new Size(270, 31);
            label8.TabIndex = 16;
            label8.Text = "Data Alat Penyewaan";
            label8.Click += label8_Click;
            // 
            // V_TambahEditAlat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(472, 613);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(tbHargaSewa);
            Controls.Add(btnBatal);
            Controls.Add(btnSimpan);
            Controls.Add(btnPilihGambar);
            Controls.Add(tbGambarPath);
            Controls.Add(label6);
            Controls.Add(cmbStatus);
            Controls.Add(label5);
            Controls.Add(tbStok);
            Controls.Add(label4);
            Controls.Add(tbDeskripsi);
            Controls.Add(label3);
            Controls.Add(tbNamaAlat);
            Controls.Add(label1);
            Name = "V_TambahEditAlat";
            Text = "V_TambahAlat";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbNamaAlat;
        private TextBox tbDeskripsi;
        private Label label3;
        private Label label4;
        private TextBox tbStok;
        private Label label5;
        private ComboBox cmbStatus;
        private Label label6;
        private TextBox tbGambarPath;
        private Button btnPilihGambar;
        private Button btnSimpan;
        private Button btnBatal;
        private TextBox tbHargaSewa;
        private Label label7;
        private Label label8;
    }
}