namespace praktikum_CRUD
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            tbAlamat = new TextBox();
            label7 = new Label();
            label6 = new Label();
            tbNoHP = new TextBox();
            tbNama = new TextBox();
            label5 = new Label();
            btnShowPassword = new Button();
            label4 = new Label();
            loginLink = new LinkLabel();
            tbPassword = new TextBox();
            tbUsername = new TextBox();
            btnLogin = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.register_vector;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(91, 175);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(412, 318);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Zoom;
            panel1.Controls.Add(tbAlamat);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(tbNoHP);
            panel1.Controls.Add(tbNama);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnShowPassword);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(loginLink);
            panel1.Controls.Add(tbPassword);
            panel1.Controls.Add(tbUsername);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(509, 35);
            panel1.Name = "panel1";
            panel1.Size = new Size(493, 614);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // tbAlamat
            // 
            tbAlamat.BorderStyle = BorderStyle.None;
            tbAlamat.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbAlamat.Location = new Point(64, 312);
            tbAlamat.Multiline = true;
            tbAlamat.Name = "tbAlamat";
            tbAlamat.Size = new Size(373, 48);
            tbAlamat.TabIndex = 12;
            tbAlamat.TextChanged += tbAlamat_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(59, 285);
            label7.Name = "label7";
            label7.Size = new Size(73, 24);
            label7.TabIndex = 13;
            label7.Text = "Alamat";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(256, 118);
            label6.Name = "label6";
            label6.Size = new Size(71, 24);
            label6.TabIndex = 11;
            label6.Text = "No HP";
            // 
            // tbNoHP
            // 
            tbNoHP.BorderStyle = BorderStyle.None;
            tbNoHP.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNoHP.Location = new Point(256, 145);
            tbNoHP.Multiline = true;
            tbNoHP.Name = "tbNoHP";
            tbNoHP.Size = new Size(176, 48);
            tbNoHP.TabIndex = 10;
            tbNoHP.TextChanged += this.tbNoHP_TextChanged;
            // 
            // tbNama
            // 
            tbNama.BorderStyle = BorderStyle.None;
            tbNama.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbNama.Location = new Point(59, 228);
            tbNama.Multiline = true;
            tbNama.Name = "tbNama";
            tbNama.Size = new Size(373, 48);
            tbNama.TabIndex = 8;
            tbNama.TextChanged += this.tbNama_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(54, 201);
            label5.Name = "label5";
            label5.Size = new Size(64, 24);
            label5.TabIndex = 9;
            label5.Text = "Nama";
            // 
            // btnShowPassword
            // 
            btnShowPassword.BackgroundImage = Properties.Resources.eyeOn;
            btnShowPassword.BackgroundImageLayout = ImageLayout.Zoom;
            btnShowPassword.Location = new Point(392, 410);
            btnShowPassword.Name = "btnShowPassword";
            btnShowPassword.Size = new Size(35, 32);
            btnShowPassword.TabIndex = 3;
            btnShowPassword.Text = " ";
            btnShowPassword.UseVisualStyleBackColor = true;
            btnShowPassword.Click += btnShowPassword_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(54, 460);
            label4.Name = "label4";
            label4.Size = new Size(155, 20);
            label4.TabIndex = 7;
            label4.Text = " Sudah punya akun?";
            // 
            // loginLink
            // 
            loginLink.AutoSize = true;
            loginLink.BackColor = Color.Transparent;
            loginLink.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginLink.LinkBehavior = LinkBehavior.NeverUnderline;
            loginLink.LinkColor = Color.Green;
            loginLink.Location = new Point(215, 460);
            loginLink.Name = "loginLink";
            loginLink.Size = new Size(53, 20);
            loginLink.TabIndex = 5;
            loginLink.TabStop = true;
            loginLink.Text = "Login";
            loginLink.LinkClicked += loginLink_LinkClicked;
            // 
            // tbPassword
            // 
            tbPassword.BorderStyle = BorderStyle.None;
            tbPassword.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPassword.Location = new Point(64, 399);
            tbPassword.Multiline = true;
            tbPassword.Name = "tbPassword";
            tbPassword.Size = new Size(373, 48);
            tbPassword.TabIndex = 2;
            tbPassword.TextChanged += tbPassword_TextChanged;
            // 
            // tbUsername
            // 
            tbUsername.BorderStyle = BorderStyle.None;
            tbUsername.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbUsername.Location = new Point(59, 145);
            tbUsername.Multiline = true;
            tbUsername.Name = "tbUsername";
            tbUsername.Size = new Size(176, 48);
            tbUsername.TabIndex = 1;
            tbUsername.TextChanged += tbUsername_TextChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.ForestGreen;
            btnLogin.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(59, 483);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(383, 53);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Sign Up";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(64, 369);
            label3.Name = "label3";
            label3.Size = new Size(100, 24);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(54, 118);
            label2.Name = "label2";
            label2.Size = new Size(105, 24);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(212, 74);
            label1.Name = "label1";
            label1.Size = new Size(112, 29);
            label1.TabIndex = 0;
            label1.Text = "Register";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1014, 661);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label4;
        private LinkLabel loginLink;
        private TextBox tbPassword;
        private TextBox tbUsername;
        private Button btnLogin;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnShowPassword;
        private TextBox tbAlamat;
        private Label label7;
        private Label label6;
        private Label label5;
        private TextBox tbNoHP;
        private TextBox tbNama;
    }
}