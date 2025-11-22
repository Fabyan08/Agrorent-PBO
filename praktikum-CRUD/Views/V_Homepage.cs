using praktikum_CRUD.Views.Admin.DataAlat;
using praktikum_CRUD.Views.Admin.DataPenyewa;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace praktikum_CRUD.Views
{
    public partial class V_Homepage : Form
    {
        public V_Homepage()
        {
            InitializeComponent();
        }

        private void panelHeaderContent_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnDataAlat_Click(object sender, EventArgs e)
        {
            var form = new V_DataAlat();
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Show();
            this.Hide();
        }

        private void btnDataPenyewa_Click(object sender, EventArgs e)
        {
            var form = new V_DataPenyewa();
            form.StartPosition = FormStartPosition.CenterScreen;
            form.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.StartPosition = FormStartPosition.CenterScreen;
                login.Show();

                this.Hide(); 
            }
        }

    }
}
