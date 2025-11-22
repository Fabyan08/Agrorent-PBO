namespace praktikum_CRUD.Views.Admin.DataPenyewa
{
    partial class V_DataPenyewa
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
            btnBooking = new Button();
            btnDataPenyewa = new Button();
            btnDataAlat = new Button();
            pictureBox1 = new PictureBox();
            panelCard = new Panel();
            dgvPenyewa = new DataGridView();
            txtSearchPenyewa = new TextBox();
            lblSearch = new Label();
            label2 = new Label();
            panelHeader = new Panel();
            panelHeaderContent = new Panel();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            panelRoot = new Panel();
            panelContent = new Panel();
            panelSidebar = new Panel();
            btnDashboard = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPenyewa).BeginInit();
            panelHeader.SuspendLayout();
            panelHeaderContent.SuspendLayout();
            panelRoot.SuspendLayout();
            panelContent.SuspendLayout();
            panelSidebar.SuspendLayout();
            SuspendLayout();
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
            btnDataPenyewa.BackColor = Color.Lime;
            btnDataPenyewa.Dock = DockStyle.Top;
            btnDataPenyewa.FlatStyle = FlatStyle.Flat;
            btnDataPenyewa.ForeColor = Color.White;
            btnDataPenyewa.Location = new Point(0, 170);
            btnDataPenyewa.Name = "btnDataPenyewa";
            btnDataPenyewa.Size = new Size(220, 40);
            btnDataPenyewa.TabIndex = 3;
            btnDataPenyewa.Text = "Data Penyewa";
            btnDataPenyewa.UseVisualStyleBackColor = false;
            // 
            // btnDataAlat
            // 
            btnDataAlat.BackColor = Color.DarkGray;
            btnDataAlat.Dock = DockStyle.Top;
            btnDataAlat.FlatStyle = FlatStyle.Flat;
            btnDataAlat.ForeColor = SystemColors.Control;
            btnDataAlat.Location = new Point(0, 130);
            btnDataAlat.Name = "btnDataAlat";
            btnDataAlat.Size = new Size(220, 40);
            btnDataAlat.TabIndex = 2;
            btnDataAlat.Text = "Data Alat";
            btnDataAlat.UseVisualStyleBackColor = false;
            btnDataAlat.Click += btnDataAlat_Click;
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
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(dgvPenyewa);
            panelCard.Controls.Add(txtSearchPenyewa);
            panelCard.Controls.Add(lblSearch);
            panelCard.Controls.Add(label2);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 0);
            panelCard.Margin = new Padding(0, 10, 0, 0);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1135, 742);
            panelCard.TabIndex = 1;
            // 
            // dgvPenyewa
            // 
            dgvPenyewa.AllowUserToAddRows = false;
            dgvPenyewa.AllowUserToDeleteRows = false;
            dgvPenyewa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPenyewa.BackgroundColor = Color.White;
            dgvPenyewa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPenyewa.Dock = DockStyle.Bottom;
            dgvPenyewa.Location = new Point(0, 123);
            dgvPenyewa.Margin = new Padding(20);
            dgvPenyewa.Name = "dgvPenyewa";
            dgvPenyewa.ReadOnly = true;
            dgvPenyewa.Size = new Size(1135, 619);
            dgvPenyewa.TabIndex = 3;
            dgvPenyewa.CellClick += dgvPenyewa_CellClick;
            // 
            // txtSearchPenyewa
            // 
            txtSearchPenyewa.Location = new Point(108, 84);
            txtSearchPenyewa.Name = "txtSearchPenyewa";
            txtSearchPenyewa.Size = new Size(100, 23);
            txtSearchPenyewa.TabIndex = 2;
            txtSearchPenyewa.TextChanged += txtSearchPenyewa_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(21, 87);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(81, 15);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Cari Penyewa:";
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
            // panelHeader
            // 
            panelHeader.Controls.Add(button1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1175, 70);
            panelHeader.TabIndex = 1;
            // 
            // panelHeaderContent
            // 
            panelHeaderContent.Controls.Add(label4);
            panelHeaderContent.Controls.Add(label3);
            panelHeaderContent.Dock = DockStyle.Top;
            panelHeaderContent.Location = new Point(20, 0);
            panelHeaderContent.Name = "panelHeaderContent";
            panelHeaderContent.Size = new Size(1135, 60);
            panelHeaderContent.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Modern No. 20", 21.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Lime;
            label4.Location = new Point(10, 15);
            label4.Name = "label4";
            label4.Size = new Size(182, 31);
            label4.TabIndex = 2;
            label4.Text = "Data Penyewa";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 20);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(80, 20);
            label1.Name = "label1";
            label1.Size = new Size(57, 25);
            label1.TabIndex = 0;
            label1.Text = "Judul";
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
            panelRoot.Size = new Size(1395, 832);
            panelRoot.TabIndex = 3;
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
            panelContent.Size = new Size(1175, 762);
            panelContent.TabIndex = 2;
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
            panelSidebar.Size = new Size(220, 832);
            panelSidebar.TabIndex = 0;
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
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.ForeColor = Color.White;
            button1.Location = new Point(1053, 12);
            button1.Name = "button1";
            button1.Size = new Size(102, 43);
            button1.TabIndex = 2;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnLogout_Click;
            // 
            // V_DataPenyewa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1395, 832);
            Controls.Add(panelRoot);
            Name = "V_DataPenyewa";
            Text = "V_DataPenyewa";
            Load += V_DataPenyewa_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPenyewa).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeaderContent.ResumeLayout(false);
            panelHeaderContent.PerformLayout();
            panelRoot.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnBooking;
        private Button btnDataPenyewa;
        private Button btnDataAlat;
        private PictureBox pictureBox1;
        private Panel panelCard;
        private DataGridView dgvPenyewa;
        private TextBox txtSearchPenyewa;
        private Label lblSearch;
        private Label label2;
        private Panel panelHeader;
        private Panel panelHeaderContent;
        private Label label3;
        private Label label1;
        private Panel panelRoot;
        private Panel panelContent;
        private Panel panelSidebar;
        private Button btnDashboard;
        private Label label4;
        private Button button1;
    }
}