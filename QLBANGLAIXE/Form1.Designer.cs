namespace QLBANGLAIXE
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.DateTimePicker dtNgaySinh;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtSDT;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDangKyThi;
        private System.Windows.Forms.Button btnKetQuaThi;
        private System.Windows.Forms.Button btnThoat;

        private System.Windows.Forms.DataGridView dgvNguoiThi;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.dtNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();

            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDangKyThi = new System.Windows.Forms.Button();
            this.btnKetQuaThi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();

            this.dgvNguoiThi = new System.Windows.Forms.DataGridView();

            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvNguoiThi)).BeginInit();
            this.SuspendLayout();

            // TITLE

            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font(
                "Times New Roman",
                22F,
                System.Drawing.FontStyle.Bold);

            this.label7.Location =
                new System.Drawing.Point(240, 20);

            this.label7.Text =
                "QUẢN LÝ NGƯỜI THI";

            // CCCD

            this.label1.AutoSize = true;
            this.label1.Location =
                new System.Drawing.Point(50, 90);

            this.label1.Text = "CCCD";

            this.txtCCCD.Location =
                new System.Drawing.Point(150, 90);

            this.txtCCCD.Size =
                new System.Drawing.Size(220, 23);

            // HỌ TÊN

            this.label2.AutoSize = true;
            this.label2.Location =
                new System.Drawing.Point(50, 130);

            this.label2.Text = "Họ tên";

            this.txtHoTen.Location =
                new System.Drawing.Point(150, 130);

            this.txtHoTen.Size =
                new System.Drawing.Size(220, 23);

            // GIỚI TÍNH

            this.label3.AutoSize = true;
            this.label3.Location =
                new System.Drawing.Point(50, 170);

            this.label3.Text = "Giới tính";

            this.cboGioiTinh.Location =
                new System.Drawing.Point(150, 170);

            this.cboGioiTinh.Size =
                new System.Drawing.Size(220, 23);

            // NGÀY SINH

            this.label4.AutoSize = true;
            this.label4.Location =
                new System.Drawing.Point(50, 210);

            this.label4.Text = "Ngày sinh";

            this.dtNgaySinh.Location =
                new System.Drawing.Point(150, 210);

            this.dtNgaySinh.Size =
                new System.Drawing.Size(220, 23);

            // ĐỊA CHỈ

            this.label5.AutoSize = true;
            this.label5.Location =
                new System.Drawing.Point(50, 250);

            this.label5.Text = "Địa chỉ";

            this.txtDiaChi.Location =
                new System.Drawing.Point(150, 250);

            this.txtDiaChi.Size =
                new System.Drawing.Size(220, 23);

            // SDT

            this.label6.AutoSize = true;
            this.label6.Location =
                new System.Drawing.Point(50, 290);

            this.label6.Text = "SĐT";

            this.txtSDT.Location =
                new System.Drawing.Point(150, 290);

            this.txtSDT.Size =
                new System.Drawing.Size(220, 23);

            // BUTTONS

            this.btnThem.Location =
                new System.Drawing.Point(450, 90);

            this.btnThem.Size =
                new System.Drawing.Size(120, 35);

            this.btnThem.Text = "Thêm";

            this.btnThem.Click +=
                new System.EventHandler(
                    this.btnThem_Click);

            this.btnSua.Location =
                new System.Drawing.Point(450, 140);

            this.btnSua.Size =
                new System.Drawing.Size(120, 35);

            this.btnSua.Text = "Sửa";

            this.btnSua.Click +=
                new System.EventHandler(
                    this.btnSua_Click);

            this.btnXoa.Location =
                new System.Drawing.Point(450, 190);

            this.btnXoa.Size =
                new System.Drawing.Size(120, 35);

            this.btnXoa.Text = "Xóa";

            this.btnXoa.Click +=
                new System.EventHandler(
                    this.btnXoa_Click);

            this.btnLamMoi.Location =
                new System.Drawing.Point(450, 240);

            this.btnLamMoi.Size =
                new System.Drawing.Size(120, 35);

            this.btnLamMoi.Text = "Làm mới";

            this.btnLamMoi.Click +=
                new System.EventHandler(
                    this.btnLamMoi_Click);

            this.btnDangKyThi.Location =
                new System.Drawing.Point(450, 290);

            this.btnDangKyThi.Size =
                new System.Drawing.Size(120, 35);

            this.btnDangKyThi.Text =
                "Đăng ký thi";

            this.btnDangKyThi.Click +=
                new System.EventHandler(
                    this.btnDangKyThi_Click);

            this.btnKetQuaThi.Location =
                new System.Drawing.Point(600, 290);

            this.btnKetQuaThi.Size =
                new System.Drawing.Size(120, 35);

            this.btnKetQuaThi.Text =
                "Kết quả thi";

            this.btnKetQuaThi.Click +=
                new System.EventHandler(
                    this.btnKetQuaThi_Click);

            this.btnThoat.Location =
                new System.Drawing.Point(525, 340);

            this.btnThoat.Size =
                new System.Drawing.Size(120, 35);

            this.btnThoat.Text =
                "Thoát";

            this.btnThoat.Click +=
                new System.EventHandler(
                    this.btnThoat_Click);

            // GRIDVIEW

            this.dgvNguoiThi.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dgvNguoiThi.Location =
                new System.Drawing.Point(50, 400);

            this.dgvNguoiThi.Size =
                new System.Drawing.Size(700, 220);

            this.dgvNguoiThi.CellClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvNguoiThi_CellClick);

            // FORM

            this.ClientSize =
                new System.Drawing.Size(800, 650);

            this.Controls.Add(this.label7);

            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtCCCD);

            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtHoTen);

            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboGioiTinh);

            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtNgaySinh);

            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtDiaChi);

            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtSDT);

            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnDangKyThi);
            this.Controls.Add(this.btnKetQuaThi);
            this.Controls.Add(this.btnThoat);

            this.Controls.Add(this.dgvNguoiThi);

            this.Name = "Form1";
            this.Text = "QUẢN LÝ NGƯỜI THI";

            this.Load +=
                new System.EventHandler(
                    this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvNguoiThi)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }

}
