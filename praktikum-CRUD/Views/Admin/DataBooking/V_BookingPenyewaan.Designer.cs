namespace praktikum_CRUD.Views.Admin.DataBooking
{
    partial class V_BookingPenyewaan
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
            btnDashboard = new Button();
            panelContent = new Panel();
            panelHeaderContent = new Panel();
            label5 = new Label();
            panelCard = new Panel();
            txtSearchBooking = new TextBox();
            label4 = new Label();
            dgvBooking = new DataGridView();
            label2 = new Label();
            label1 = new Label();
            panelRoot = new Panel();
            panelHeader = new Panel();
            panelSidebar = new Panel();
            btnBooking = new Button();
            btnDataPenyewa = new Button();
            btnDataAlat = new Button();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            panelContent.SuspendLayout();
            panelHeaderContent.SuspendLayout();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooking).BeginInit();
            panelRoot.SuspendLayout();
            panelHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            panelContent.Size = new Size(1181, 635);
            panelContent.TabIndex = 2;
            // 
            // panelHeaderContent
            // 
            panelHeaderContent.Controls.Add(label5);
            panelHeaderContent.Dock = DockStyle.Top;
            panelHeaderContent.Location = new Point(20, 0);
            panelHeaderContent.Name = "panelHeaderContent";
            panelHeaderContent.Size = new Size(1141, 60);
            panelHeaderContent.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Modern No. 20", 21.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Lime;
            label5.Location = new Point(10, 14);
            label5.Name = "label5";
            label5.Size = new Size(319, 31);
            label5.TabIndex = 2;
            label5.Text = "Data Booking Penyewaan";
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(txtSearchBooking);
            panelCard.Controls.Add(label4);
            panelCard.Controls.Add(dgvBooking);
            panelCard.Controls.Add(label2);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 0);
            panelCard.Margin = new Padding(0, 10, 0, 0);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1141, 615);
            panelCard.TabIndex = 1;
            // 
            // txtSearchBooking
            // 
            txtSearchBooking.Location = new Point(108, 77);
            txtSearchBooking.Name = "txtSearchBooking";
            txtSearchBooking.Size = new Size(100, 23);
            txtSearchBooking.TabIndex = 5;
            txtSearchBooking.TextChanged += txtSearchBooking_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 80);
            label4.Name = "label4";
            label4.Size = new Size(78, 15);
            label4.TabIndex = 4;
            label4.Text = "Cari Booking:";
            // 
            // dgvBooking
            // 
            dgvBooking.AllowUserToAddRows = false;
            dgvBooking.AllowUserToDeleteRows = false;
            dgvBooking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooking.BackgroundColor = Color.White;
            dgvBooking.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooking.Dock = DockStyle.Bottom;
            dgvBooking.Location = new Point(0, 123);
            dgvBooking.Margin = new Padding(20);
            dgvBooking.Name = "dgvBooking";
            dgvBooking.ReadOnly = true;
            dgvBooking.Size = new Size(1141, 492);
            dgvBooking.TabIndex = 3;
            dgvBooking.CellClick += dgvBooking_CellClick;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(100, 20);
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
            panelRoot.Size = new Size(1401, 705);
            panelRoot.TabIndex = 4;
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(button1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1181, 70);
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
            panelSidebar.Size = new Size(220, 705);
            panelSidebar.TabIndex = 0;
            // 
            // btnBooking
            // 
            btnBooking.BackColor = Color.Lime;
            btnBooking.Dock = DockStyle.Top;
            btnBooking.FlatStyle = FlatStyle.Flat;
            btnBooking.ForeColor = Color.White;
            btnBooking.Location = new Point(0, 210);
            btnBooking.Name = "btnBooking";
            btnBooking.Size = new Size(220, 40);
            btnBooking.TabIndex = 4;
            btnBooking.Text = "Booking Penyewaan";
            btnBooking.UseVisualStyleBackColor = false;
            // 
            // btnDataPenyewa
            // 
            btnDataPenyewa.BackColor = SystemColors.ActiveBorder;
            btnDataPenyewa.Dock = DockStyle.Top;
            btnDataPenyewa.FlatStyle = FlatStyle.Flat;
            btnDataPenyewa.ForeColor = Color.White;
            btnDataPenyewa.Location = new Point(0, 170);
            btnDataPenyewa.Name = "btnDataPenyewa";
            btnDataPenyewa.Size = new Size(220, 40);
            btnDataPenyewa.TabIndex = 3;
            btnDataPenyewa.Text = "Data Penyewa";
            btnDataPenyewa.UseVisualStyleBackColor = false;
            btnDataPenyewa.Click += btnDataPenyewa_Click;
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
            // button1
            // 
            button1.BackColor = Color.Red;
            button1.ForeColor = Color.White;
            button1.Location = new Point(1059, 14);
            button1.Name = "button1";
            button1.Size = new Size(102, 43);
            button1.TabIndex = 2;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnLogout_Click;
            // 
            // V_BookingPenyewaan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1401, 705);
            Controls.Add(panelRoot);
            Name = "V_BookingPenyewaan";
            Text = "V_BookingPenyewaan";
            Load += V_BookingPenyewaan_Load;
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelHeaderContent.ResumeLayout(false);
            panelHeaderContent.PerformLayout();
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooking).EndInit();
            panelRoot.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnDashboard;
        private Panel panelContent;
        private Panel panelHeaderContent;
        private Panel panelCard;
        private DataGridView dgvBooking;
        private Label label2;
        private Label label1;
        private Panel panelRoot;
        private Panel panelHeader;
        private Panel panelSidebar;
        private Button btnBooking;
        private Button btnDataPenyewa;
        private Button btnDataAlat;
        private PictureBox pictureBox1;
        private TextBox txtSearchBooking;
        private Label label4;
        private Label label5;
        private Button button1;
    }
}