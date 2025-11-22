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
    public partial class bai10 : Form
    {
        public bai10()
        {
            InitializeComponent();
        }

        private void CapNhatSinhVien()
        {
            string hotens = txtHoTen.Text.Trim();
            if (string.IsNullOrEmpty(hotens))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoTen.Focus();
                return;
            }

            string selectedLop = cboLop.SelectedItem.ToString();
            if (selectedLop == "Lớp A")
            {
                lstA.Items.Add(hotens);
            }
            else if (selectedLop == "Lớp B")
            {
                lstB.Items.Add(hotens);
            }

            txtHoTen.Clear();
            txtHoTen.Focus();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            CapNhatSinhVien();
        }



        private void ChuyenMucDaChon(ListBox source, ListBox destination)
        {
            List<object> itemToMove = new List<object>();

            foreach (var Item in source.SelectedItems)
            {
                itemToMove.Add(Item);
            }

            foreach (var item in itemToMove)
            {
                source.Items.Remove(item);
                destination.Items.Add(item);
            }
        }

        private void ChuyenTatCa(ListBox source, ListBox destination)
        {
            foreach (var item in source.Items)
            {
                destination.Items.Add(item);
            }
            source.Items.Clear();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            ChuyenMucDaChon(lstA, lstB);
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            ChuyenTatCa(lstA, lstB);
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            ChuyenMucDaChon(lstB, lstA);
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            ChuyenTatCa(lstB, lstA);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lstA.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trong danh sách lớp A!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<object> itemsToRemove = new List<object>();

            foreach (var item in lstA.SelectedItems)
            {
                itemsToRemove.Add(item);
            }

            foreach (var item in itemsToRemove)
            {
                lstA.Items.Remove(item);
            }

            MessageBox.Show("Đã xóa sinh viên khỏi danh sách lớp A.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (lstB.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trong danh sách lớp B!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            foreach (var item in lstB.SelectedItems)
            {
                itemsToRemove.Add(item);
            }

            foreach (var item in itemsToRemove)
            {
                lstB.Items.Remove(item);
            }
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bai10_Load(object sender, EventArgs e)
        {
            cboLop.Items.Add("Lớp A");
            cboLop.Items.Add("Lớp B");
            cboLop.SelectedIndex = 0;

            txtHoTen.Focus();
        }

        
    }
}
