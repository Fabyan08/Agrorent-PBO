namespace praktikum_CRUD.Views.Penyewa
{
    partial class V_Dashboard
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
            panelRoot = new Panel();
            panelContent = new Panel();
            panelHeaderContent = new Panel();
            label4 = new Label();
            label3 = new Label();
            panelCard = new Panel();
            flowLayoutAlat = new FlowLayoutPanel();
            tbCariAlat = new TextBox();
            label5 = new Label();
            dgvPenyewa = new DataGridView();
            txtSearchPenyewa = new TextBox();
            lblSearch = new Label();
            label2 = new Label();
            label1 = new Label();
            panelHeader = new Panel();
            btnLogout = new Button();
            panelSidebar = new Panel();
            pictureBox1 = new PictureBox();
            panelRoot.SuspendLayout();
            panelContent.SuspendLayout();
            panelHeaderContent.SuspendLayout();
            panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPenyewa).BeginInit();
            panelHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            // panelRoot
            // 
            panelRoot.BackColor = Color.White;
            panelRoot.Controls.Add(panelContent);
            panelRoot.Controls.Add(panelHeader);
            panelRoot.Controls.Add(panelSidebar);
            panelRoot.Dock = DockStyle.Fill;
            panelRoot.Location = new Point(0, 0);
            panelRoot.Name = "panelRoot";
            panelRoot.Size = new Size(1381, 652);
            panelRoot.TabIndex = 4;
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
            panelContent.Size = new Size(1161, 582);
            panelContent.TabIndex = 2;
            // 
            // panelHeaderContent
            // 
            panelHeaderContent.Controls.Add(label4);
            panelHeaderContent.Controls.Add(label3);
            panelHeaderContent.Dock = DockStyle.Top;
            panelHeaderContent.Location = new Point(20, 0);
            panelHeaderContent.Name = "panelHeaderContent";
            panelHeaderContent.Size = new Size(1121, 60);
            panelHeaderContent.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Modern No. 20", 21.7499981F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Lime;
            label4.Location = new Point(10, 15);
            label4.Name = "label4";
            label4.Size = new Size(368, 31);
            label4.TabIndex = 2;
            label4.Text = "Kami Punya Banyak Pilihan!";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 20);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 0;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.White;
            panelCard.Controls.Add(flowLayoutAlat);
            panelCard.Controls.Add(tbCariAlat);
            panelCard.Controls.Add(label5);
            panelCard.Controls.Add(dgvPenyewa);
            panelCard.Controls.Add(txtSearchPenyewa);
            panelCard.Controls.Add(lblSearch);
            panelCard.Controls.Add(label2);
            panelCard.Dock = DockStyle.Fill;
            panelCard.Location = new Point(20, 0);
            panelCard.Margin = new Padding(0, 10, 0, 0);
            panelCard.Name = "panelCard";
            panelCard.Size = new Size(1121, 562);
            panelCard.TabIndex = 1;
            // 
            // flowLayoutAlat
            // 
            flowLayoutAlat.Location = new Point(21, 127);
            flowLayoutAlat.Name = "flowLayoutAlat";
            flowLayoutAlat.Size = new Size(1084, 419);
            flowLayoutAlat.TabIndex = 6;
            // 
            // tbCariAlat
            // 
            tbCariAlat.Location = new Point(82, 84);
            tbCariAlat.Name = "tbCariAlat";
            tbCariAlat.Size = new Size(100, 23);
            tbCariAlat.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 90);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 4;
            label5.Text = "Cari Alat:";
            // 
            // dgvPenyewa
            // 
            dgvPenyewa.AllowUserToAddRows = false;
            dgvPenyewa.AllowUserToDeleteRows = false;
            dgvPenyewa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPenyewa.BackgroundColor = Color.White;
            dgvPenyewa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPenyewa.Dock = DockStyle.Bottom;
            dgvPenyewa.Location = new Point(0, -57);
            dgvPenyewa.Margin = new Padding(20);
            dgvPenyewa.Name = "dgvPenyewa";
            dgvPenyewa.ReadOnly = true;
            dgvPenyewa.Size = new Size(1121, 619);
            dgvPenyewa.TabIndex = 3;
            // 
            // txtSearchPenyewa
            // 
            txtSearchPenyewa.Location = new Point(108, 84);
            txtSearchPenyewa.Name = "txtSearchPenyewa";
            txtSearchPenyewa.Size = new Size(100, 23);
            txtSearchPenyewa.TabIndex = 2;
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
            // panelHeader
            // 
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(220, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1161, 70);
            panelHeader.TabIndex = 1;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Red;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1039, 12);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(102, 43);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += this.btnLogoutClick;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.White;
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Controls.Add(pictureBox1);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 652);
            panelSidebar.TabIndex = 0;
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
            // V_Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1381, 652);
            Controls.Add(panelRoot);
            Name = "V_Dashboard";
            Text = "V_Dashboard";
            panelRoot.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelHeaderContent.ResumeLayout(false);
            panelHeaderContent.PerformLayout();
            panelCard.ResumeLayout(false);
            panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPenyewa).EndInit();
            panelHeader.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnDashboard;
        private Panel panelRoot;
        private Panel panelContent;
        private Panel panelHeaderContent;
        private Label label4;
        private Label label3;
        private Panel panelCard;
        private DataGridView dgvPenyewa;
        private TextBox txtSearchPenyewa;
        private Label lblSearch;
        private Label label2;
        private Label label1;
        private Panel panelHeader;
        private Panel panelSidebar;
        private PictureBox pictureBox1;
        private Label label5;
        private TextBox tbCariAlat;
        private FlowLayoutPanel flowLayoutAlat;
        private Button btnLogout;
    }
}