using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLBANGLAIXE
{
    public partial class Form3 : Form
    {
        ketnoi kn = new ketnoi();

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadCCCD();
            LoadData();
        }

        void LoadCCCD()
        {
            string sql = "SELECT CCCD FROM NguoiThi";

            cboCCCD.DataSource = kn.LoadDuLieu(sql);
            cboCCCD.DisplayMember = "CCCD";
            cboCCCD.ValueMember = "CCCD";
        }

        void LoadData()
        {
            string sql =
            @"SELECT
                dk.MaDK,
                nt.CCCD,
                nt.HoTen,
                dk.Diem,
                dk.KetQua
            FROM DangKyThi dk
            JOIN NguoiThi nt
            ON dk.CCCD = nt.CCCD";

            dgvKetQua.DataSource = kn.LoadDuLieu(sql);
        }

        private void cboCCCD_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string sql =
                "SELECT HoTen FROM NguoiThi WHERE CCCD=@CCCD";

                kn.MoKetNoi();

                SqlCommand cmd =
                    new SqlCommand(sql, kn.conn);

                cmd.Parameters.AddWithValue(
                    "@CCCD",
                    cboCCCD.Text
                );

                SqlDataReader dr =
                    cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtHoTen.Text =
                        dr["HoTen"].ToString();
                }

                dr.Close();
                kn.DongKetNoi();
            }
            catch
            {
                kn.DongKetNoi();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                double diem =
                    Convert.ToDouble(nudDiem.Value);

                string ketqua =
                    diem >= 80
                    ? "Đạt"
                    : "Không đạt";

                kn.MoKetNoi();

                string sql =
                @"UPDATE DangKyThi
                  SET Diem=@Diem,
                      KetQua=@KetQua
                  WHERE CCCD=@CCCD";

                SqlCommand cmd =
                    new SqlCommand(sql, kn.conn);

                cmd.Parameters.AddWithValue(
                    "@Diem",
                    diem
                );

                cmd.Parameters.AddWithValue(
                    "@KetQua",
                    ketqua
                );

                cmd.Parameters.AddWithValue(
                    "@CCCD",
                    cboCCCD.Text
                );

                cmd.ExecuteNonQuery();

                kn.DongKetNoi();

                lblKetQua.Text =
                    ketqua;

                MessageBox.Show(
                    "Lưu kết quả thành công"
                );

                LoadData();
            }
            catch (Exception ex)
            {
                kn.DongKetNoi();

                MessageBox.Show(
                    ex.Message
                );
            }
        }

        private void dgvKetQua_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvKetQua.Rows[e.RowIndex];

                cboCCCD.Text =
                    row.Cells["CCCD"].Value.ToString();

                txtHoTen.Text =
                    row.Cells["HoTen"].Value.ToString();

                if (row.Cells["Diem"].Value != DBNull.Value)
                {
                    nudDiem.Value =
                        Convert.ToDecimal(
                            row.Cells["Diem"].Value
                        );
                }

                lblKetQua.Text =
                    row.Cells["KetQua"].Value.ToString();
            }
        }

        private void btnLamMoi_Click(
            object sender,
            EventArgs e)
        {
            nudDiem.Value = 0;

            lblKetQua.Text = "";

            if (cboCCCD.Items.Count > 0)
            {
                cboCCCD.SelectedIndex = 0;
            }
        }

        private void btnThoat_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }
    }
}