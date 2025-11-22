namespace praktikum_CRUD.Views.Admin.DataAlat
{
    partial class V_DataAlat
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
            panelHeaderContent = new Panel();
            label4 = new Label();
            panelCard = new Panel();
            btnTambahAlat = new Button();
            dgvAlat = new DataGridView();
            txtSearch = new TextBox();
            lblSearch = new Label();
            label2 = new Label();
            panelRoot = new Panel();
            panelContent = new Panel();
            label1 = new Label();
            panelHeader = new Panel();
            panelSidebar = new Panel();
            btnBooking = new Button();
            btnDataPenyewa = new Button();
            btnDataAlat = new Button();
            btnDashboard = new Button();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            panelHeaderContent.SuspendLayout();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlat).BeginInit();
            panelRoot.SuspendLayout();
            panelContent.SuspendLayout();
            panelHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelHeaderContent
            // 
            panelHeaderContent.Controls.Add(label4);
            panelHeaderContent.Dock = DockStyle.Top;
            panelHeaderContent.Location = new Point(20, 0);
            panelHeaderContent.Name = "panelHeaderContent";
            panelHeaderContent.Size = new Size(1120, 60);
            panelHeaderContent.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Modern No. 20", 21.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Lime;
            label4.Location = new Point(3, 14);
            label4.Name = "label4";
            label4.Size = new Size(270, 31);
            label4.TabIndex = 1;
            label4.Text = "Data Alat Penyewaan";
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(btnTambahAlat);
            panelCard.Controls.Add(dgvAlat);
            panelCard.Controls.Add(txtSearch);
            panelCard.Controls.Add(lblSearch);
            panelCard.Controls.Add(label2);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 0);
            panelCard.Margin = new Padding(0, 10, 0, 0);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1120, 752);
            panelCard.TabIndex = 1;
            // 
            // btnTambahAlat
            // 
            btnTambahAlat.BackColor = Color.FromArgb(128, 255, 128);
            btnTambahAlat.ForeColor = Color.White;
            btnTambahAlat.Location = new Point(1018, 72);
            btnTambahAlat.Name = "btnTambahAlat";
            btnTambahAlat.Size = new Size(102, 44);
            btnTambahAlat.TabIndex = 4;
            btnTambahAlat.Text = "Tambah Alat";
            btnTambahAlat.UseVisualStyleBackColor = false;
            btnTambahAlat.Click += btnTambahAlat_Click;
            // 
            // dgvAlat
            // 
            dgvAlat.AllowUserToAddRows = false;
            dgvAlat.AllowUserToDeleteRows = false;
            dgvAlat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlat.BackgroundColor = Color.White;
            dgvAlat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlat.Dock = DockStyle.Bottom;
            dgvAlat.Location = new Point(0, 133);
            dgvAlat.Margin = new Padding(20);
            dgvAlat.Name = "dgvAlat";
            dgvAlat.ReadOnly = true;
            dgvAlat.Size = new Size(1120, 619);
            dgvAlat.TabIndex = 3;
            dgvAlat.CellClick += dgvAlat_CellClick;
            dgvAlat.CellContentClick += dgvAlat_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(82, 84);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(100, 23);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged_2;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(21, 87);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(55, 15);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Cari Alat:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 10);
            label2.Name = "label2";
            label2.Size = new Size(18, 15);
            label2.TabIndex = 0;
            label2.Text = "Isi";
            // 
            // panelRoot
            // 
            panelRoot.BackColor = Color.White;
            panelRoot.Controls.Add(panelContent);
            panelRoot.Controls.Add(panelHeader);
            panelRoot.Controls.Add(panelSidebar);
            panelRoot.Dock = DockStyle.Fill;
            panelRoot.Location = new Point(0, 0);
            panelRoot.Name = "panelRoot";
            panelRoot.Size = new Size(1380, 842);
            panelRoot.TabIndex = 2;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(245, 247, 251);
            panelContent.Controls.Add(panelHeaderContent);
            panelContent.Controls.Add(panelCard);
            panelContent.Controls.Add(label1);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(220, 70);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(20, 0, 20, 20);
            panelContent.Size = new Size(1160, 772);
            panelContent.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(60, 20);
            label1.Name = "label1";
            label1.Size = new Size(57, 25);
            label1.TabIndex = 0;
            label1.Text = "Judul";
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(button1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1160, 70);
            panelHeader.TabIndex = 1;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.White;
            panelSidebar.Controls.Add(btnBooking);
            panelSidebar.Controls.Add(btnDataPenyewa);
            panelSidebar.Controls.Add(btnDataAlat);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(pictureBox1);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 842);
            panelSidebar.TabIndex = 0;
            // 
            // btnBooking
            // 
            btnBooking.BackColor = Color.DarkGray;
            btnBooking.Dock = DockStyle.Top;
            btnBooking.FlatStyle = FlatStyle.Flat;
            btnBooking.ForeColor = SystemColors.Control;
            btnBooking.Location = new Point(0, 210);
            btnBooking.Name = "btnBooking";
            btnBooking.Size = new Size(220, 40);
            btnBooking.TabIndex = 4;
            btnBooking.Text = "Booking Penyewaan";
            btnBooking.UseVisualStyleBackColor = false;
            btnBooking.Click += btnSidebarDataBooking_Click;
            // 
            // btnDataPenyewa
            // 
            btnDataPenyewa.BackColor = Color.DarkGray;
            btnDataPenyewa.Dock = DockStyle.Top;
            btnDataPenyewa.FlatStyle = FlatStyle.Flat;
            btnDataPenyewa.ForeColor = SystemColors.Control;
            btnDataPenyewa.Location = new Point(0, 170);
            btnDataPenyewa.Name = "btnDataPenyewa";
            btnDataPenyewa.Size = new Size(220, 40);
            btnDataPenyewa.TabIndex = 3;
            btnDataPenyewa.Text = "Data Penyewa";
            btnDataPenyewa.UseVisualStyleBackColor = false;
            btnDataPenyewa.Click += btnSidebarDataPenyewa_Click;
            // 
            // btnDataAlat
            // 
            btnDataAlat.BackColor = Color.Lime;
            btnDataAlat.Dock = DockStyle.Top;
            btnDataAlat.FlatStyle = FlatStyle.Flat;
            btnDataAlat.ForeColor = Color.White;
            btnDataAlat.Location = new Point(0, 130);
            btnDataAlat.Name = "btnDataAlat";
            btnDataAlat.Size = new Size(220, 40);
            btnDataAlat.TabIndex = 2;
            btnDataAlat.Text = "Data Alat";
            btnDataAlat.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.DarkGray;
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = SystemColors.Control;
            btnDashboard.Location = new Point(0, 90);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 40);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Image = Properties.Resources.Screenshot_369_Photoroom;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(20, 20, 0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Padding = new Padding(20);
            pictureBox1.Size = new Size(220, 90);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.ForeColor = Color.White;
            button1.Location = new Point(1038, 14);
            button1.Name = "button1";
            button1.Size = new Size(102, 43);
            button1.TabIndex = 1;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnLogout_Click;
            // 
            // V_DataAlat
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1380, 842);
            Controls.Add(panelRoot);
            Name = "V_DataAlat";
            Text = "V_DataAlat";
            Load += V_DataAlat_Load;
            panelHeaderContent.ResumeLayout(false);
            panelHeaderContent.PerformLayout();
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlat).EndInit();
            panelRoot.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeaderContent;
        private Panel panelCard;
        private Label label2;
        private Panel panelRoot;
        private Panel panelContent;
        private Label label1;
        private Panel panelHeader;
        private Panel panelSidebar;
        private Button btnBooking;
        private Button btnDataPenyewa;
        private Button btnDataAlat;
        private Button btnDashboard;
        private PictureBox pictureBox1;
        private DataGridView dgvAlat;
        private TextBox txtSearch;
        private Label lblSearch;
        private Button btnTambahAlat;
        private Label label4;
        private Button button1;
    }
}