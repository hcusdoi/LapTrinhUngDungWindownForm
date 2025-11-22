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
    public partial class bai9 : Form
    {
        public bai9()
        {
            InitializeComponent();
        }

        private void bai9_Load(object sender, EventArgs e)
        {
            txtInput.Clear();
            lstData.Items.Clear();

            txtInput.Focus();
        }

        private void ThemPhanTu()
        {
            if (int.TryParse(txtInput.Text, out int value))
            {
                lstData.Items.Add(value);
                txtInput.Clear();
                txtInput.Focus();
            }
            else if (!string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtInput.SelectAll();
                txtInput.Focus();
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            ThemPhanTu();
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ThemPhanTu();
                e.SuppressKeyPress = true;
            }
        }

        private void btnTong_Click(object sender, EventArgs e)
        {
            if (lstData.Items.Count == 0)
            {
                MessageBox.Show("ListBox đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int sum = 0;
            foreach (var item in lstData.Items)
            {

                sum += Convert.ToInt32(item);
            }

            MessageBox.Show($"Tổng các phần tử trong List là: {sum}", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnXoaDauCuoi_Click(object sender, EventArgs e)
        {
            int count = lstData.Items.Count;
            if (count < 2)
            {
                MessageBox.Show("Cần ít nhất 2 phần tử để xóa phần tử đầu và cuối.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xóa phần tử cuối (index = count - 1)
            lstData.Items.RemoveAt(count - 1);

            // Xóa phần tử đầu (index = 0)
            lstData.Items.RemoveAt(0);

            MessageBox.Show("Đã xóa thành công phần tử đầu và cuối.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnXoaDangChon_Click(object sender, EventArgs e)
        {
            if (lstData.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn một phần tử để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xóa phần tử tại vị trí đang được chọn
            lstData.Items.RemoveAt(lstData.SelectedIndex);

            MessageBox.Show("Đã xóa phần tử được chọn.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTang2_Click(object sender, EventArgs e)
        {
            if (lstData.Items.Count == 0)
            {
                MessageBox.Show("ListBox đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Tạo danh sách mới để lưu trữ các giá trị đã thay đổi
            List<int> newItems = new List<int>();

            foreach (var item in lstData.Items)
            {
                int value = Convert.ToInt32(item);
                newItems.Add(value + 2); // Tăng lên 2
            }

            // Xóa nội dung cũ và thêm nội dung mới
            lstData.Items.Clear();
            foreach (int newItem in newItems)
            {
                lstData.Items.Add(newItem);
            }

            MessageBox.Show("Đã tăng mỗi phần tử lên 2.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnBinhPhuong_Click(object sender, EventArgs e)
        {
            if (lstData.Items.Count == 0)
            {
                MessageBox.Show("ListBox đang trống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<int> newItems = new List<int>();

            foreach (var item in lstData.Items)
            {
                int value = Convert.ToInt32(item);
                newItems.Add(value * value); // Tính bình phương
            }

            // Xóa nội dung cũ và thêm nội dung mới
            lstData.Items.Clear();
            foreach (int newItem in newItems)
            {
                lstData.Items.Add(newItem);
            }

            MessageBox.Show("Đã thay thế mỗi phần tử bằng bình phương của nó.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnChonSoChan_Click(object sender, EventArgs e)
        {
            lstData.SelectedItems.Clear(); // Bỏ chọn tất cả trước

            bool found = false;
            for (int i = 0; i < lstData.Items.Count; i++)
            {
                int value = Convert.ToInt32(lstData.Items[i]);
                if (value % 2 == 0)
                {
                    lstData.SetSelected(i, true); // Chọn phần tử
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("Không tìm thấy số chẵn nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnChonSoLe_Click(object sender, EventArgs e)
        {
            lstData.SelectedItems.Clear(); // Bỏ chọn tất cả trước

            bool found = false;
            for (int i = 0; i < lstData.Items.Count; i++)
            {
                int value = Convert.ToInt32(lstData.Items[i]);
                if (value % 2 != 0)
                {
                    lstData.SetSelected(i, true); // Chọn phần tử
                    found = true;
                }
            }

            if (!found)
            {
                MessageBox.Show("Không tìm thấy số lẻ nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       
    }
}
