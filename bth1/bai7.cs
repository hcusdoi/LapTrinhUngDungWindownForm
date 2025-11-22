using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai1
{
    public partial class bai7 : Form
    {
        public bai7()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear(); // Xóa lỗi cũ
            bool hasError = false;

            // --- Kiểm tra Name ---
            if (string.IsNullOrWhiteSpace(txtYourName.Text))
            {
                errorProvider1.SetError(txtYourName, "Bạn phải nhập tên!");
                hasError = true;
                MessageBox.Show("Bạn phải nhập tên!");
            }


            // --- Kiểm tra Year ---
            int year;
            if (!int.TryParse(txtYear.Text, out year))
            {
                errorProvider1.SetError(txtYear, "Năm sinh phải là số!");
                hasError = true;
                MessageBox.Show("Năm sinh phải là số");
            }
            else if (txtYear.Text == "")
            {
                errorProvider1.SetError(txtYear, "Năm sinh không được trống");
                hasError = true;
                MessageBox.Show("Năm sinh không được trống");
            }


            // Nếu có lỗi -> thoát không show
            if (hasError) return;

            // Tính tuổi
            int currentYear = DateTime.Now.Year;
            int age = currentYear - year;

            // Hiển thị thông tin
            MessageBox.Show(
                $"Tên: {txtYourName.Text}\nTuổi: {age}",
                "Thông tin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtYourName.Clear();
            txtYear.Clear();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
