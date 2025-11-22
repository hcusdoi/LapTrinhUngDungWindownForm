namespace bai2
{
    partial class bai8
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
            this.btnGiai = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.txtNghiem = new System.Windows.Forms.TextBox();
            this.txtSo2 = new System.Windows.Forms.TextBox();
            this.txtSo1 = new System.Windows.Forms.TextBox();
            this.lblNghiem = new System.Windows.Forms.Label();
            this.lblSo2 = new System.Windows.Forms.Label();
            this.lblGiaiPT = new System.Windows.Forms.Label();
            this.lblSo1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGiai
            // 
            this.btnGiai.AutoSize = true;
            this.btnGiai.Location = new System.Drawing.Point(116, 305);
            this.btnGiai.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnGiai.Name = "btnGiai";
            this.btnGiai.Size = new System.Drawing.Size(116, 48);
            this.btnGiai.TabIndex = 10;
            this.btnGiai.Text = "Giải";
            this.btnGiai.UseVisualStyleBackColor = true;
            this.btnGiai.Click += new System.EventHandler(this.btnGiai_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.AutoSize = true;
            this.btnThoat.Location = new System.Drawing.Point(538, 305);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(131, 48);
            this.btnThoat.TabIndex = 11;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.AutoSize = true;
            this.btnXoa.Location = new System.Drawing.Point(327, 305);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(127, 48);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xoá";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // txtNghiem
            // 
            this.txtNghiem.Location = new System.Drawing.Point(229, 245);
            this.txtNghiem.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtNghiem.Name = "txtNghiem";
            this.txtNghiem.Size = new System.Drawing.Size(440, 27);
            this.txtNghiem.TabIndex = 7;
            // 
            // txtSo2
            // 
            this.txtSo2.Location = new System.Drawing.Point(229, 178);
            this.txtSo2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtSo2.Name = "txtSo2";
            this.txtSo2.Size = new System.Drawing.Size(440, 27);
            this.txtSo2.TabIndex = 8;
            // 
            // txtSo1
            // 
            this.txtSo1.Location = new System.Drawing.Point(229, 113);
            this.txtSo1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.txtSo1.Name = "txtSo1";
            this.txtSo1.Size = new System.Drawing.Size(440, 27);
            this.txtSo1.TabIndex = 9;
            // 
            // lblNghiem
            // 
            this.lblNghiem.AutoSize = true;
            this.lblNghiem.Location = new System.Drawing.Point(50, 253);
            this.lblNghiem.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblNghiem.Name = "lblNghiem";
            this.lblNghiem.Size = new System.Drawing.Size(153, 19);
            this.lblNghiem.TabIndex = 3;
            this.lblNghiem.Text = "Nghiệm phương trình";
            // 
            // lblSo2
            // 
            this.lblSo2.AutoSize = true;
            this.lblSo2.Location = new System.Drawing.Point(144, 186);
            this.lblSo2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSo2.Name = "lblSo2";
            this.lblSo2.Size = new System.Drawing.Size(59, 19);
            this.lblSo2.TabIndex = 4;
            this.lblSo2.Text = "Nhập B";
            // 
            // lblGiaiPT
            // 
            this.lblGiaiPT.AutoSize = true;
            this.lblGiaiPT.Font = new System.Drawing.Font("Times New Roman", 24.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaiPT.ForeColor = System.Drawing.Color.Blue;
            this.lblGiaiPT.Location = new System.Drawing.Point(57, 53);
            this.lblGiaiPT.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblGiaiPT.Name = "lblGiaiPT";
            this.lblGiaiPT.Size = new System.Drawing.Size(703, 37);
            this.lblGiaiPT.TabIndex = 5;
            this.lblGiaiPT.Text = "GIẢI PHƯƠNG TRÌNH BẬC NHẤT AX + B = 0";
            // 
            // lblSo1
            // 
            this.lblSo1.AutoSize = true;
            this.lblSo1.Location = new System.Drawing.Point(144, 121);
            this.lblSo1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSo1.Name = "lblSo1";
            this.lblSo1.Size = new System.Drawing.Size(58, 19);
            this.lblSo1.TabIndex = 6;
            this.lblSo1.Text = "Nhập A";
            // 
            // bai8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(794, 418);
            this.Controls.Add(this.btnGiai);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.txtNghiem);
            this.Controls.Add(this.txtSo2);
            this.Controls.Add(this.txtSo1);
            this.Controls.Add(this.lblNghiem);
            this.Controls.Add(this.lblSo2);
            this.Controls.Add(this.lblGiaiPT);
            this.Controls.Add(this.lblSo1);
            this.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "bai8";
            this.Text = "Giải phương trình bậc nhất";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGiai;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.TextBox txtNghiem;
        private System.Windows.Forms.TextBox txtSo2;
        private System.Windows.Forms.TextBox txtSo1;
        private System.Windows.Forms.Label lblNghiem;
        private System.Windows.Forms.Label lblSo2;
        private System.Windows.Forms.Label lblGiaiPT;
        private System.Windows.Forms.Label lblSo1;
    }
}

