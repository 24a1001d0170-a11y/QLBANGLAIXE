namespace QLBANGLAIXE
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing &&
                (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cboCCCD = new ComboBox();
            txtHoTen = new TextBox();
            cboHangXe = new ComboBox();
            dtNgayDK = new DateTimePicker();
            dtNgayThi = new DateTimePicker();
            txtDiaDiem = new TextBox();
            btnDangKy = new Button();
            btnLamMoi = new Button();
            btnThoat = new Button();
            dgvDangKy = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDangKy).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(80, 133);
            label1.Name = "label1";
            label1.Size = new Size(47, 20);
            label1.TabIndex = 0;
            label1.Text = "CCCD";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 200);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Họ và tên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 267);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 2;
            label3.Text = "Hạng xe";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(80, 333);
            label4.Name = "label4";
            label4.Size = new Size(100, 20);
            label4.TabIndex = 3;
            label4.Text = "Ngày đăng ký";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(80, 400);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 4;
            label5.Text = "Ngày thi";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(80, 467);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 5;
            label6.Text = "Địa điểm";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 24F, FontStyle.Bold);
            label7.Location = new Point(286, 27);
            label7.Name = "label7";
            label7.Size = new Size(291, 45);
            label7.TabIndex = 6;
            label7.Text = "ĐĂNG KÝ THI";
            // 
            // cboCCCD
            // 
            cboCCCD.Location = new Point(229, 133);
            cboCCCD.Margin = new Padding(3, 4, 3, 4);
            cboCCCD.Name = "cboCCCD";
            cboCCCD.Size = new Size(285, 28);
            cboCCCD.TabIndex = 7;
            cboCCCD.SelectedIndexChanged += cboCCCD_SelectedIndexChanged;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(229, 200);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.ReadOnly = true;
            txtHoTen.Size = new Size(285, 27);
            txtHoTen.TabIndex = 8;
            // 
            // cboHangXe
            // 
            cboHangXe.Location = new Point(229, 267);
            cboHangXe.Margin = new Padding(3, 4, 3, 4);
            cboHangXe.Name = "cboHangXe";
            cboHangXe.Size = new Size(285, 28);
            cboHangXe.TabIndex = 9;
            // 
            // dtNgayDK
            // 
            dtNgayDK.Location = new Point(229, 333);
            dtNgayDK.Margin = new Padding(3, 4, 3, 4);
            dtNgayDK.Name = "dtNgayDK";
            dtNgayDK.Size = new Size(285, 27);
            dtNgayDK.TabIndex = 10;
            // 
            // dtNgayThi
            // 
            dtNgayThi.Location = new Point(229, 400);
            dtNgayThi.Margin = new Padding(3, 4, 3, 4);
            dtNgayThi.Name = "dtNgayThi";
            dtNgayThi.Size = new Size(285, 27);
            dtNgayThi.TabIndex = 11;
            // 
            // txtDiaDiem
            // 
            txtDiaDiem.Location = new Point(229, 467);
            txtDiaDiem.Margin = new Padding(3, 4, 3, 4);
            txtDiaDiem.Name = "txtDiaDiem";
            txtDiaDiem.Size = new Size(285, 27);
            txtDiaDiem.TabIndex = 12;
            // 
            // btnDangKy
            // 
            btnDangKy.Location = new Point(629, 133);
            btnDangKy.Margin = new Padding(3, 4, 3, 4);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(137, 53);
            btnDangKy.TabIndex = 13;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.Click += btnDangKy_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(629, 223);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(137, 53);
            btnLamMoi.TabIndex = 14;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(629, 320);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(137, 53);
            btnThoat.TabIndex = 15;
            btnThoat.Text = "Thoát";
            btnThoat.Click += btnThoat_Click;
            // 
            // dgvDangKy
            // 
            dgvDangKy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDangKy.Location = new Point(57, 560);
            dgvDangKy.Margin = new Padding(3, 4, 3, 4);
            dgvDangKy.Name = "dgvDangKy";
            dgvDangKy.RowHeadersWidth = 51;
            dgvDangKy.Size = new Size(800, 267);
            dgvDangKy.TabIndex = 16;
            dgvDangKy.CellClick += dgvDangKy_CellClick;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 867);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(cboCCCD);
            Controls.Add(txtHoTen);
            Controls.Add(cboHangXe);
            Controls.Add(dtNgayDK);
            Controls.Add(dtNgayThi);
            Controls.Add(txtDiaDiem);
            Controls.Add(btnDangKy);
            Controls.Add(btnLamMoi);
            Controls.Add(btnThoat);
            Controls.Add(dgvDangKy);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form2";
            Text = "Đăng ký thi";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDangKy).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;

        private System.Windows.Forms.ComboBox cboCCCD;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.ComboBox cboHangXe;

        private System.Windows.Forms.DateTimePicker dtNgayDK;
        private System.Windows.Forms.DateTimePicker dtNgayThi;

        private System.Windows.Forms.TextBox txtDiaDiem;

        private System.Windows.Forms.Button btnDangKy;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;

        private System.Windows.Forms.DataGridView dgvDangKy;
    }
}