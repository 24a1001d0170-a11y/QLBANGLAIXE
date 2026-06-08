using System;
using System.Data;
using System.Data.SqlClient;

namespace QLBANGLAIXE
{
    internal class ketnoi
    {
        // ================= KẾT NỐI SQL =================

        public SqlConnection conn = new SqlConnection(
            @"Data Source=DESKTOP-TF5K0DD;
            Initial Catalog=QLThiBangLai;
            Integrated Security=True");

        // ================= MỞ KẾT NỐI =================

        public void MoKetNoi()
        {
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
        }

        // ================= ĐÓNG KẾT NỐI =================

        public void DongKetNoi()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        // ================= LOAD DỮ LIỆU =================

        public DataTable LoadDuLieu(string sql)
        {
            DataTable dt = new DataTable();

            SqlDataAdapter da =
                new SqlDataAdapter(sql, conn);

            da.Fill(dt);

            return dt;
        }

        // ================= KIỂM TRA CCCD TRÙNG =================

        public bool KiemTraTrungCCCD(string cccd)
        {
            string sql =
                "SELECT COUNT(*) FROM NguoiThi WHERE CCCD=@cccd";

            SqlCommand cmd =
                new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@cccd", cccd);

            MoKetNoi();

            int dem = (int)cmd.ExecuteScalar();

            DongKetNoi();

            return dem > 0;
        }
    }
}