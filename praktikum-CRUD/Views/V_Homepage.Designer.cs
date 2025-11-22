namespace praktikum_CRUD.Views
{
    partial class V_Homepage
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
            panelCard = new Panel();
            label2 = new Label();
            panelRoot = new Panel();
            panelContent = new Panel();
            panelHeaderContent = new Panel();
            label3 = new Label();
            label1 = new Label();
            panelHeader = new Panel();
            panelSidebar = new Panel();
            btnBooking = new Button();
            btnDataPenyewa = new Button();
            btnDataAlat = new Button();
            btnDashboard = new Button();
            pictureBox1 = new PictureBox();
            button1 = new Button();
            panelCard.SuspendLayout();
            panelRoot.SuspendLayout();
            panelContent.SuspendLayout();
            panelHeaderContent.SuspendLayout();
            panelHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(label2);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 0);
            panelCard.Margin = new Padding(0, 10, 0, 0);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1091, 719);
            panelCard.TabIndex = 1;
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
            panelRoot.Size = new Size(1351, 809);
            panelRoot.TabIndex = 1;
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
            panelContent.Size = new Size(1131, 739);
            panelContent.TabIndex = 2;
            // 
            // panelHeaderContent
            // 
            panelHeaderContent.Controls.Add(label3);
            panelHeaderContent.Dock = DockStyle.Top;
            panelHeaderContent.Location = new Point(20, 0);
            panelHeaderContent.Name = "panelHeaderContent";
            panelHeaderContent.Size = new Size(1091, 60);
            panelHeaderContent.TabIndex = 2;
            panelHeaderContent.Paint += panelHeaderContent_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Modern No. 20", 21.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Lime;
            label3.Location = new Point(3, 15);
            label3.Name = "label3";
            label3.Size = new Size(360, 31);
            label3.TabIndex = 0;
            label3.Text = "Selamat Datang di AgroRent!";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(40, 20);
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
            panelHeader.Size = new Size(1131, 70);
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
            panelSidebar.Size = new Size(220, 809);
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
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Lime;
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 90);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 40);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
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
            button1.Location = new Point(1009, 14);
            button1.Name = "button1";
            button1.Size = new Size(102, 43);
            button1.TabIndex = 0;
            button1.Text = "Logout";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnLogout_Click;
            // 
            // V_Homepage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1351, 809);
            Controls.Add(panelRoot);
            Name = "V_Homepage";
            Text = "V_Homepage";
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            panelRoot.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelHeaderContent.ResumeLayout(false);
            panelHeaderContent.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCard;
        private Label label2;
        private Panel panelRoot;
        private Panel panelContent;
        private Label label1;
        private Panel panelHeader;
        private Panel panelSidebar;
        private PictureBox pictureBox1;
        private Panel panelHeaderContent;
        private Label label3;
        private Button btnDataPenyewa;
        private Button btnDataAlat;
        private Button btnDashboard;
        private Button btnBooking;
        private Button button1;
    }
}