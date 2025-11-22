using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai2
{
    public partial class bai8 : Form
    {
        public bai8()
        {
            InitializeComponent();
        }

        private void btnGiai_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtSo1.Text, out double so1))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho Số 1.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSo1.Focus();
                return;
            }

            if (!double.TryParse(txtSo2.Text, out double so2))
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ cho Số 2.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSo2.Focus();
                return;
            }

            if (so1 != 0)
            {
                double x = -so2 / so1;
                txtNghiem.Text = x.ToString();
            }
            else
            {
                if (so2 == 0)
                {
                    txtNghiem.Text = "Phương trình có vô số nghiệm.";
                }
                else
                {
                    txtNghiem.Text = "Phương trình vô nghiệm.";
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSo1.Clear();
            txtSo2.Clear();
            txtNghiem.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
