using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLBANGLAIXE
{
    public partial class Form2 : Form
    {
        ketnoi kn = new ketnoi();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadCCCD();
            LoadHangXe();
            LoadData();
        }

        // Load CCCD
        private void LoadCCCD()
        {
            DataTable dt =
                kn.LoadDuLieu("SELECT CCCD FROM NguoiThi");

            cboCCCD.DataSource = dt;
            cboCCCD.DisplayMember = "CCCD";
            cboCCCD.ValueMember = "CCCD";
        }

        // Load Hạng Xe
        private void LoadHangXe()
        {
            DataTable dt =
                kn.LoadDuLieu("SELECT * FROM HangXe");

            cboHangXe.DataSource = dt;
            cboHangXe.DisplayMember = "TenHangXe";
            cboHangXe.ValueMember = "MaHX";
        }

        // Load DataGridView
        private void LoadData()
        {
            string sql = @"
            SELECT
                dk.MaDK,
                nt.CCCD,
                nt.HoTen,
                hx.TenHangXe,
                dk.NgayDK,
                dk.NgayThi,
                dk.DiaDiemThi
            FROM DangKyThi dk
            INNER JOIN NguoiThi nt
                ON dk.CCCD = nt.CCCD
            INNER JOIN HangXe hx
                ON dk.MaHX = hx.MaHX";

            dgvDangKy.DataSource =
                kn.LoadDuLieu(sql);
        }

        // Hiện họ tên khi chọn CCCD
        private void cboCCCD_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            try
            {
                if (cboCCCD.Text == "")
                    return;

                DataTable dt =
                    kn.LoadDuLieu(
                    "SELECT HoTen FROM NguoiThi WHERE CCCD='"
                    + cboCCCD.Text + "'");

                if (dt.Rows.Count > 0)
                {
                    txtHoTen.Text =
                        dt.Rows[0]["HoTen"].ToString();
                }
            }
            catch
            {
            }
        }

        // Đăng ký thi
        private void btnDangKy_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                kn.MoKetNoi();

                string sql = @"
                INSERT INTO DangKyThi
                (
                    CCCD,
                    MaHX,
                    NgayDK,
                    NgayThi,
                    DiaDiemThi
                )
                VALUES
                (
                    @CCCD,
                    @MaHX,
                    @NgayDK,
                    @NgayThi,
                    @DiaDiemThi
                )";

                SqlCommand cmd =
                    new SqlCommand(sql, kn.conn);

                cmd.Parameters.AddWithValue(
                    "@CCCD",
                    cboCCCD.Text);

                cmd.Parameters.AddWithValue(
                    "@MaHX",
                    cboHangXe.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@NgayDK",
                    dtNgayDK.Value);

                cmd.Parameters.AddWithValue(
                    "@NgayThi",
                    dtNgayThi.Value);

                cmd.Parameters.AddWithValue(
                    "@DiaDiemThi",
                    txtDiaDiem.Text);

                cmd.ExecuteNonQuery();

                kn.DongKetNoi();

                MessageBox.Show(
                    "Đăng ký thi thành công!");

                LoadData();
            }
            catch (Exception ex)
            {
                kn.DongKetNoi();
                MessageBox.Show(ex.Message);
            }
        }

        // Click DataGridView
        private void dgvDangKy_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvDangKy.Rows[e.RowIndex];

            cboCCCD.Text =
                row.Cells["CCCD"].Value.ToString();

            txtHoTen.Text =
                row.Cells["HoTen"].Value.ToString();

            cboHangXe.Text =
                row.Cells["TenHangXe"].Value.ToString();

            dtNgayDK.Value =
                Convert.ToDateTime(
                    row.Cells["NgayDK"].Value);

            dtNgayThi.Value =
                Convert.ToDateTime(
                    row.Cells["NgayThi"].Value);

            txtDiaDiem.Text =
                row.Cells["DiaDiemThi"].Value.ToString();
        }

        // Làm mới
        private void btnLamMoi_Click(
            object sender,
            EventArgs e)
        {
            txtHoTen.Clear();
            txtDiaDiem.Clear();

            if (cboCCCD.Items.Count > 0)
                cboCCCD.SelectedIndex = 0;

            if (cboHangXe.Items.Count > 0)
                cboHangXe.SelectedIndex = 0;

            dtNgayDK.Value = DateTime.Now;
            dtNgayThi.Value = DateTime.Now;
        }

        // Thoát
        private void btnThoat_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }
    }
}