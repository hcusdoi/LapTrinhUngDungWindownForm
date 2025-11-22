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
    public partial class bai11 : Form
    {
        public bai11()
        {
            InitializeComponent();
        }

        private void bai11_Load(object sender, EventArgs e)
        {
            // Xóa dữ liệu khi mở form
            txtMSSV.Clear();
            txtHoTen.Clear();

            // ComboBox Niên khóa
            cboNienKhoa.Items.Add("2005");
            cboNienKhoa.Items.Add("2006");
            cboNienKhoa.Items.Add("2007");
            cboNienKhoa.Items.Add("2008");

            // ComboBox Lớp
            cboLop.Items.Add("TH01");
            cboLop.Items.Add("TH02");
            cboLop.Items.Add("TH03");

            // CheckedListBox môn học
            clbMonHoc.Items.Add("LT Windows");
            clbMonHoc.Items.Add("LT Internet");
            clbMonHoc.Items.Add("Mạng máy tính");
            clbMonHoc.Items.Add("UML");

            // Học kỳ mặc định
            rad1.Checked = true;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text;
            string hoten = txtHoTen.Text;
            string nienkhoa = cboNienKhoa.Text;
            string lop = cboLop.Text;

            // Xác định học kỳ
            string hocky = "";
            if (rad1.Checked) hocky = "I";
            else if (rad2.Checked) hocky = "II";
            else if (rad3.Checked) hocky = "III";
            else if (rad4.Checked) hocky = "IV";

            // Lấy danh sách môn học
            string monhoc = "";
            int count = 0;
            for (int i = 0; i < clbMonHoc.CheckedItems.Count; i++)
            {
                count++;
                monhoc += $"{count}. {clbMonHoc.CheckedItems[i]}\n";
            }

            // Hiển thị thông tin
            MessageBox.Show(
                $"Sinh viên: {hoten}\n" +
                $"Lớp: {lop}\n" +
                $"Niên khóa: {nienkhoa}\n" +
                $"Đã đăng ký học kỳ {hocky} các môn học sau:\n{monhoc}",
                "Thông tin đăng ký",
                MessageBoxButtons.OK);
                
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            cboLop.SelectedIndex = -1;
            cboNienKhoa.SelectedIndex = -1;

            for (int i = 0; i < clbMonHoc.Items.Count; i++)
                clbMonHoc.SetItemChecked(i, false);

            rad1.Checked = true;
            txtMSSV.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
