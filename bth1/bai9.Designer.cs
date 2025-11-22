namespace bai2
{
    partial class bai9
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
            this.grb1 = new System.Windows.Forms.GroupBox();
            this.grb2 = new System.Windows.Forms.GroupBox();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnChonSoChan = new System.Windows.Forms.Button();
            this.btnTong = new System.Windows.Forms.Button();
            this.btnTang2 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.btnNhap = new System.Windows.Forms.Button();
            this.btnChonSoLe = new System.Windows.Forms.Button();
            this.btnBinhPhuong = new System.Windows.Forms.Button();
            this.btnXoaDangChon = new System.Windows.Forms.Button();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.btnXoaDauCuoi = new System.Windows.Forms.Button();
            this.lblListBox = new System.Windows.Forms.Label();
            this.lstData = new System.Windows.Forms.ListBox();
            this.grb1.SuspendLayout();
            this.grb2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grb1
            // 
            this.grb1.Controls.Add(this.lstData);
            this.grb1.Controls.Add(this.button4);
            this.grb1.Controls.Add(this.btnNhap);
            this.grb1.Controls.Add(this.txtInput);
            this.grb1.Location = new System.Drawing.Point(40, 83);
            this.grb1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb1.Name = "grb1";
            this.grb1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb1.Size = new System.Drawing.Size(169, 331);
            this.grb1.TabIndex = 1;
            this.grb1.TabStop = false;
            this.grb1.Text = "Listbox";
            // 
            // grb2
            // 
            this.grb2.Controls.Add(this.btnTang2);
            this.grb2.Controls.Add(this.btnChonSoLe);
            this.grb2.Controls.Add(this.btnXoaDauCuoi);
            this.grb2.Controls.Add(this.btnXoaDangChon);
            this.grb2.Controls.Add(this.btnBinhPhuong);
            this.grb2.Controls.Add(this.btnChonSoChan);
            this.grb2.Controls.Add(this.btnTong);
            this.grb2.Location = new System.Drawing.Point(233, 83);
            this.grb2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb2.Name = "grb2";
            this.grb2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grb2.Size = new System.Drawing.Size(230, 331);
            this.grb2.TabIndex = 2;
            this.grb2.TabStop = false;
            this.grb2.Text = "Xử lí Listbox";
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(8, 28);
            this.txtInput.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(148, 27);
            this.txtInput.TabIndex = 0;
            this.txtInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInput_KeyDown);
            // 
            // btnChonSoChan
            // 
            this.btnChonSoChan.Location = new System.Drawing.Point(19, 238);
            this.btnChonSoChan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnChonSoChan.Name = "btnChonSoChan";
            this.btnChonSoChan.Size = new System.Drawing.Size(197, 34);
            this.btnChonSoChan.TabIndex = 2;
            this.btnChonSoChan.Text = "Chọn số chẵn";
            this.btnChonSoChan.UseVisualStyleBackColor = true;
            this.btnChonSoChan.Click += new System.EventHandler(this.btnChonSoChan_Click);
            // 
            // btnTong
            // 
            this.btnTong.AutoSize = true;
            this.btnTong.Location = new System.Drawing.Point(17, 28);
            this.btnTong.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTong.Name = "btnTong";
            this.btnTong.Size = new System.Drawing.Size(199, 34);
            this.btnTong.TabIndex = 2;
            this.btnTong.Text = "Tổng các phần tử trong list";
            this.btnTong.UseVisualStyleBackColor = true;
            this.btnTong.Click += new System.EventHandler(this.btnTong_Click);
            // 
            // btnTang2
            // 
            this.btnTang2.AutoSize = true;
            this.btnTang2.Location = new System.Drawing.Point(19, 154);
            this.btnTang2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTang2.Name = "btnTang2";
            this.btnTang2.Size = new System.Drawing.Size(197, 34);
            this.btnTang2.TabIndex = 2;
            this.btnTang2.Text = "Tăng mỗi phần tử lên 2";
            this.btnTang2.UseVisualStyleBackColor = true;
            this.btnTang2.Click += new System.EventHandler(this.btnTang2_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(501, 232);
            this.button4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(112, 34);
            this.button4.TabIndex = 2;
            this.button4.Text = "button1";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // btnNhap
            // 
            this.btnNhap.Location = new System.Drawing.Point(8, 63);
            this.btnNhap.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.Size = new System.Drawing.Size(148, 34);
            this.btnNhap.TabIndex = 2;
            this.btnNhap.Text = "Nhập";
            this.btnNhap.UseVisualStyleBackColor = true;
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            // 
            // btnChonSoLe
            // 
            this.btnChonSoLe.Location = new System.Drawing.Point(19, 280);
            this.btnChonSoLe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnChonSoLe.Name = "btnChonSoLe";
            this.btnChonSoLe.Size = new System.Drawing.Size(197, 34);
            this.btnChonSoLe.TabIndex = 2;
            this.btnChonSoLe.Text = "Chọn số lẻ";
            this.btnChonSoLe.UseVisualStyleBackColor = true;
            this.btnChonSoLe.Click += new System.EventHandler(this.btnChonSoLe_Click);
            // 
            // btnBinhPhuong
            // 
            this.btnBinhPhuong.AutoSize = true;
            this.btnBinhPhuong.Location = new System.Drawing.Point(19, 196);
            this.btnBinhPhuong.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBinhPhuong.Name = "btnBinhPhuong";
            this.btnBinhPhuong.Size = new System.Drawing.Size(197, 34);
            this.btnBinhPhuong.TabIndex = 2;
            this.btnBinhPhuong.Text = "Thay bằng bình phương";
            this.btnBinhPhuong.UseVisualStyleBackColor = true;
            this.btnBinhPhuong.Click += new System.EventHandler(this.btnBinhPhuong_Click);
            // 
            // btnXoaDangChon
            // 
            this.btnXoaDangChon.AutoSize = true;
            this.btnXoaDangChon.Location = new System.Drawing.Point(17, 112);
            this.btnXoaDangChon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXoaDangChon.Name = "btnXoaDangChon";
            this.btnXoaDangChon.Size = new System.Drawing.Size(199, 34);
            this.btnXoaDangChon.TabIndex = 2;
            this.btnXoaDangChon.Text = "Xoá Phần tử đang chọn";
            this.btnXoaDangChon.UseVisualStyleBackColor = true;
            this.btnXoaDangChon.Click += new System.EventHandler(this.btnXoaDangChon_Click);
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Location = new System.Drawing.Point(40, 431);
            this.btnKetThuc.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(423, 34);
            this.btnKetThuc.TabIndex = 2;
            this.btnKetThuc.Text = "Kết Thúc";
            this.btnKetThuc.UseVisualStyleBackColor = true;

            // 
            // btnXoaDauCuoi
            // 
            this.btnXoaDauCuoi.AutoSize = true;
            this.btnXoaDauCuoi.Location = new System.Drawing.Point(17, 70);
            this.btnXoaDauCuoi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXoaDauCuoi.Name = "btnXoaDauCuoi";
            this.btnXoaDauCuoi.Size = new System.Drawing.Size(199, 34);
            this.btnXoaDauCuoi.TabIndex = 2;
            this.btnXoaDauCuoi.Text = "Xoá Phần thử đầu và cuối";
            this.btnXoaDauCuoi.UseVisualStyleBackColor = true;
            this.btnXoaDauCuoi.Click += new System.EventHandler(this.btnXoaDauCuoi_Click);
            // 
            // lblListBox
            // 
            this.lblListBox.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblListBox.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblListBox.Location = new System.Drawing.Point(-5, 0);
            this.lblListBox.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblListBox.Name = "lblListBox";
            this.lblListBox.Size = new System.Drawing.Size(511, 79);
            this.lblListBox.TabIndex = 3;
            this.lblListBox.Text = "LISTBOX";
            this.lblListBox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstData
            // 
            this.lstData.FormattingEnabled = true;
            this.lstData.ItemHeight = 19;
            this.lstData.Location = new System.Drawing.Point(8, 104);
            this.lstData.Name = "lstData";
            this.lstData.Size = new System.Drawing.Size(148, 80);
            this.lstData.TabIndex = 3;
            // 
            // bai9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 516);
            this.Controls.Add(this.lblListBox);
            this.Controls.Add(this.grb2);
            this.Controls.Add(this.grb1);
            this.Controls.Add(this.btnKetThuc);
            this.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "bai9";
            this.Text = "bai9";
            this.Load += new System.EventHandler(this.bai9_Load);
            this.grb1.ResumeLayout(false);
            this.grb1.PerformLayout();
            this.grb2.ResumeLayout(false);
            this.grb2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grb1;
        private System.Windows.Forms.GroupBox grb2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btnNhap;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnTang2;
        private System.Windows.Forms.Button btnChonSoLe;
        private System.Windows.Forms.Button btnXoaDauCuoi;
        private System.Windows.Forms.Button btnXoaDangChon;
        private System.Windows.Forms.Button btnBinhPhuong;
        private System.Windows.Forms.Button btnChonSoChan;
        private System.Windows.Forms.Button btnTong;
        private System.Windows.Forms.Button btnKetThuc;
        private System.Windows.Forms.Label lblListBox;
        private System.Windows.Forms.ListBox lstData;
    }
}