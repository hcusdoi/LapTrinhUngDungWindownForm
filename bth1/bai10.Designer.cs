namespace bai2
{
    partial class bai10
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
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.btn1 = new System.Windows.Forms.Button();
            this.grbA = new System.Windows.Forms.GroupBox();
            this.lstA = new System.Windows.Forms.ListBox();
            this.grbB = new System.Windows.Forms.GroupBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.lstB = new System.Windows.Forms.ListBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.grbA.SuspendLayout();
            this.grbB.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(95, 113);
            this.lblHoTen.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(78, 19);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(204, 105);
            this.txtHoTen.Margin = new System.Windows.Forms.Padding(4);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(292, 27);
            this.txtHoTen.TabIndex = 1;

            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(344, 243);
            this.btn1.Margin = new System.Windows.Forms.Padding(4);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(67, 34);
            this.btn1.TabIndex = 2;
            this.btn1.Text = ">";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // grbA
            // 
            this.grbA.Controls.Add(this.lstA);
            this.grbA.Location = new System.Drawing.Point(99, 204);
            this.grbA.Margin = new System.Windows.Forms.Padding(4);
            this.grbA.Name = "grbA";
            this.grbA.Padding = new System.Windows.Forms.Padding(4);
            this.grbA.Size = new System.Drawing.Size(219, 290);
            this.grbA.TabIndex = 3;
            this.grbA.TabStop = false;
            this.grbA.Text = "Lớp A";
            // 
            // lstA
            // 
            this.lstA.FormattingEnabled = true;
            this.lstA.ItemHeight = 19;
            this.lstA.Location = new System.Drawing.Point(22, 39);
            this.lstA.Margin = new System.Windows.Forms.Padding(4);
            this.lstA.Name = "lstA";
            this.lstA.Size = new System.Drawing.Size(178, 232);
            this.lstA.TabIndex = 0;
            // 
            // grbB
            // 
            this.grbB.Controls.Add(this.lstB);
            this.grbB.Location = new System.Drawing.Point(439, 204);
            this.grbB.Margin = new System.Windows.Forms.Padding(4);
            this.grbB.Name = "grbB";
            this.grbB.Padding = new System.Windows.Forms.Padding(4);
            this.grbB.Size = new System.Drawing.Size(226, 290);
            this.grbB.TabIndex = 3;
            this.grbB.TabStop = false;
            this.grbB.Text = "Lớp B";
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(150, 502);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(112, 34);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(344, 285);
            this.btn2.Margin = new System.Windows.Forms.Padding(4);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(67, 34);
            this.btn2.TabIndex = 2;
            this.btn2.Text = ">>";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn2_Click);
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Location = new System.Drawing.Point(504, 502);
            this.btnKetThuc.Margin = new System.Windows.Forms.Padding(4);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(112, 34);
            this.btnKetThuc.TabIndex = 2;
            this.btnKetThuc.Text = "Kết thúc";
            this.btnKetThuc.UseVisualStyleBackColor = true;
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(344, 369);
            this.btn4.Margin = new System.Windows.Forms.Padding(4);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(67, 34);
            this.btn4.TabIndex = 2;
            this.btn4.Text = "<<";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btn4_Click);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(344, 327);
            this.btn3.Margin = new System.Windows.Forms.Padding(4);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(67, 34);
            this.btn3.TabIndex = 2;
            this.btn3.Text = "<";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btn3_Click);
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Location = new System.Drawing.Point(523, 105);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(142, 27);
            this.btnCapNhat.TabIndex = 2;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // lstB
            // 
            this.lstB.FormattingEnabled = true;
            this.lstB.ItemHeight = 19;
            this.lstB.Location = new System.Drawing.Point(25, 39);
            this.lstB.Margin = new System.Windows.Forms.Padding(4);
            this.lstB.Name = "lstB";
            this.lstB.Size = new System.Drawing.Size(178, 232);
            this.lstB.TabIndex = 0;
            // 
            // lblLop
            // 
            this.lblLop.AutoSize = true;
            this.lblLop.Location = new System.Drawing.Point(99, 154);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(36, 19);
            this.lblLop.TabIndex = 4;
            this.lblLop.Text = "Lop";
            // 
            // cboLop
            // 
            this.cboLop.FormattingEnabled = true;
            this.cboLop.Location = new System.Drawing.Point(204, 151);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(292, 27);
            this.cboLop.TabIndex = 5;
            // 
            // bai10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 613);
            this.Controls.Add(this.cboLop);
            this.Controls.Add(this.lblLop);
            this.Controls.Add(this.grbB);
            this.Controls.Add(this.grbA);
            this.Controls.Add(this.btnCapNhat);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btn3);
            this.Controls.Add(this.btn4);
            this.Controls.Add(this.btn2);
            this.Controls.Add(this.btn1);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.lblHoTen);
            this.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "bai10";
            this.Text = "bai10";
            this.Load += new System.EventHandler(this.bai10_Load);
            this.grbA.ResumeLayout(false);
            this.grbB.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.GroupBox grbA;
        private System.Windows.Forms.GroupBox grbB;
        private System.Windows.Forms.ListBox lstA;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btnKetThuc;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.ListBox lstB;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
    }
}