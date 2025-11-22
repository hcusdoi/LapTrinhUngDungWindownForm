using System;
using System.Linq;
using System.Windows.Forms;

namespace bth1
{
    public partial class bai12 : Form
    {
        public bai12()
        {
            InitializeComponent();
        }

        string chuoitam = "";          // Chuỗi nhập vào
        double[] toanhang = new double[2];
        double ketqua;
        int buoc = 1;                  // Bước tính (1: nhập số thứ nhất, 2: nhập số thứ hai)
        char toantu = ' ';             // + - * /

        // Xử lý nút số 0-9 chung
        private void NumberButtons(object sender, EventArgs e)
        {
            Button b = sender as Button;
            if (b == null) return;

            if (b.Text == "0" && chuoitam.Length == 0)
                return;  // không cho nhập số 0 đầu tiên

            chuoitam += b.Text;
            txtManHinh.Text = chuoitam;
        }

        // Dấu +/- 
        private void btnCongTru_Click(object sender, EventArgs e)
        {
            if (chuoitam.StartsWith("-"))
                chuoitam = chuoitam.Substring(1);
            else
                chuoitam = "-" + chuoitam;

            txtManHinh.Text = chuoitam;
        }

        // Nút dấu chấm .
        private void btnCham_Click(object sender, EventArgs e)
        {
            if (!chuoitam.Contains('.'))
            {
                if (chuoitam == "") chuoitam = "0";
                chuoitam += ".";
                txtManHinh.Text = chuoitam;
            }
        }

        // Nút C (Clear)
        private void btnC_Click(object sender, EventArgs e)
        {
            if (chuoitam.Length == 0)
            {
                buoc = 1;
                toanhang[0] = toanhang[1] = 0.0;
                toantu = ' ';
                ketqua = 0.0;
                txtManHinh.Text = "0";
            }
            else
            {
                chuoitam = "";
                txtManHinh.Text = "0";
            }
        }

        // Xử lý khi nhấn các nút toán tử
        private void OperatorClick(char op)
        {
            if (chuoitam.Length == 0) return;

            toanhang[0] = double.Parse(chuoitam);
            chuoitam = "";
            txtManHinh.Text = "";
            toantu = op;
            buoc = 2;

            
        }

        
        
        // Nút =
        private void btnBang_Click(object sender, EventArgs e)
        {
            if (buoc != 2 || chuoitam == "")
            {
                MessageBox.Show("Bạn chưa nhập đủ dữ liệu!");
                return;
            }

            toanhang[1] = double.Parse(chuoitam);

            switch (toantu)
            {
                case '+':
                    ketqua = toanhang[0] + toanhang[1];
                    break;

                case '-':
                    ketqua = toanhang[0] - toanhang[1];
                    break;

                case '*':
                    ketqua = toanhang[0] * toanhang[1];
                    break;

                case '/':
                    if (toanhang[1] == 0)
                    {
                        MessageBox.Show("Không thể chia cho 0!");
                        return;
                    }
                    ketqua = toanhang[0] / toanhang[1];
                    break;
            }

            txtManHinh.Text = ketqua.ToString();

            
            toanhang[0] = ketqua;
            buoc = 1;
            chuoitam = "";
        }

        private void bai12_Load(object sender, EventArgs e)
        {
            btn0.Click += NumberButtons;
            btn1.Click += NumberButtons;
            btn2.Click += NumberButtons;
            btn3.Click += NumberButtons;
            btn4.Click += NumberButtons;
            btn5.Click += NumberButtons;
            btn6.Click += NumberButtons;
            btn7.Click += NumberButtons;
            btn8.Click += NumberButtons;
            btn9.Click += NumberButtons;
        }

        private void btnCong_Click_1(object sender, EventArgs e)
        {
            OperatorClick('+');
        }

        private void btnTru_Click_1(object sender, EventArgs e)
        {
            OperatorClick('-');
        }

        private void btnNhan_Click_1(object sender, EventArgs e)
        {
            OperatorClick('*');
        }

        private void btnChia_Click_1(object sender, EventArgs e)
        {
            OperatorClick('/');
        }
    }
}
