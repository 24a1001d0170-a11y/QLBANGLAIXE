using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLBANGLAIXE
{
    public partial class Form1 : Form
    {
        ketnoi kn = new ketnoi();

    public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");

            LoadData();
        }

        private void LoadData()
        {
            string sql =
                "SELECT * FROM NguoiThi";

            dgvNguoiThi.DataSource =
                kn.LoadDuLieu(sql);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                kn.MoKetNoi();

                SqlCommand cmd =
                    new SqlCommand(
                        "sp_ThemNguoiThi",
                        kn.conn);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@CCCD",
                    txtCCCD.Text);

                cmd.Parameters.AddWithValue(
                    "@HoTen",
                    txtHoTen.Text);

                cmd.Parameters.AddWithValue(
                    "@GioiTinh",
                    cboGioiTinh.Text);

                cmd.Parameters.AddWithValue(
                    "@NgaySinh",
                    dtNgaySinh.Value);

                cmd.Parameters.AddWithValue(
                    "@DiaChi",
                    txtDiaChi.Text);

                cmd.Parameters.AddWithValue(
                    "@SDT",
                    txtSDT.Text);

                cmd.ExecuteNonQuery();

                kn.DongKetNoi();

                MessageBox.Show(
                    "Thêm thành công");

                LoadData();
            }
            catch (Exception ex)
            {
                kn.DongKetNoi();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                kn.MoKetNoi();

                SqlCommand cmd =
                    new SqlCommand(
                        "sp_SuaNguoiThi",
                        kn.conn);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@CCCD",
                    txtCCCD.Text);

                cmd.Parameters.AddWithValue(
                    "@HoTen",
                    txtHoTen.Text);

                cmd.Parameters.AddWithValue(
                    "@GioiTinh",
                    cboGioiTinh.Text);

                cmd.Parameters.AddWithValue(
                    "@NgaySinh",
                    dtNgaySinh.Value);

                cmd.Parameters.AddWithValue(
                    "@DiaChi",
                    txtDiaChi.Text);

                cmd.Parameters.AddWithValue(
                    "@SDT",
                    txtSDT.Text);

                cmd.ExecuteNonQuery();

                kn.DongKetNoi();

                MessageBox.Show(
                    "Sửa thành công");

                LoadData();
            }
            catch (Exception ex)
            {
                kn.DongKetNoi();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc muốn xóa?",
                "Thông báo",
                MessageBoxButtons.YesNo)
                == DialogResult.No)
                return;

            try
            {
                kn.MoKetNoi();

                SqlCommand cmd =
                    new SqlCommand(
                        "sp_XoaNguoiThi",
                        kn.conn);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@CCCD",
                    txtCCCD.Text);

                cmd.ExecuteNonQuery();

                kn.DongKetNoi();

                MessageBox.Show(
                    "Xóa thành công");

                LoadData();
            }
            catch (Exception ex)
            {
                kn.DongKetNoi();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtCCCD.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();

            cboGioiTinh.SelectedIndex = -1;

            dtNgaySinh.Value =
                DateTime.Now;

            LoadData();
        }

        private void dgvNguoiThi_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvNguoiThi.Rows[e.RowIndex];

            txtCCCD.Text =
                row.Cells["CCCD"].Value.ToString();

            txtHoTen.Text =
                row.Cells["HoTen"].Value.ToString();

            cboGioiTinh.Text =
                row.Cells["GioiTinh"].Value.ToString();

            dtNgaySinh.Value =
                Convert.ToDateTime(
                    row.Cells["NgaySinh"].Value);

            txtDiaChi.Text =
                row.Cells["DiaChi"].Value.ToString();

            txtSDT.Text =
                row.Cells["SDT"].Value.ToString();
        }

        private void btnDangKyThi_Click(
            object sender,
            EventArgs e)
        {
            Form2 f = new Form2();
            f.ShowDialog();

            LoadData();
        }

        private void btnKetQuaThi_Click(
            object sender,
            EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();

            LoadData();
        }

        private void btnThoat_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }
    }

}
