namespace QLBANGLAIXE
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();

            this.cboCCCD = new System.Windows.Forms.ComboBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();

            this.nudDiem = new System.Windows.Forms.NumericUpDown();

            this.lblKetQua = new System.Windows.Forms.Label();

            this.btnLuu = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();

            this.dgvKetQua = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.nudDiem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();

            this.SuspendLayout();

            // ================= TIÊU ĐỀ =================

            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font(
                "Times New Roman",
                24F,
                System.Drawing.FontStyle.Bold
            );

            this.label5.Location =
                new System.Drawing.Point(220, 20);

            this.label5.Text =
                "NHẬP KẾT QUẢ THI";

            // ================= CCCD =================

            this.label1.AutoSize = true;
            this.label1.Location =
                new System.Drawing.Point(50, 100);

            this.label1.Text = "CCCD";

            this.cboCCCD.Location =
                new System.Drawing.Point(150, 100);

            this.cboCCCD.Size =
                new System.Drawing.Size(220, 28);

            this.cboCCCD.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cboCCCD_SelectedIndexChanged
                );

            // ================= HỌ TÊN =================

            this.label2.AutoSize = true;
            this.label2.Location =
                new System.Drawing.Point(50, 150);

            this.label2.Text = "Họ tên";

            this.txtHoTen.Location =
                new System.Drawing.Point(150, 150);

            this.txtHoTen.Size =
                new System.Drawing.Size(220, 27);

            this.txtHoTen.ReadOnly = true;

            // ================= ĐIỂM =================

            this.label3.AutoSize = true;
            this.label3.Location =
                new System.Drawing.Point(50, 200);

            this.label3.Text = "Điểm";

            this.nudDiem.Location =
                new System.Drawing.Point(150, 200);

            this.nudDiem.Maximum = 100;
            this.nudDiem.Minimum = 0;

            this.nudDiem.Size =
                new System.Drawing.Size(220, 27);

            // ================= KẾT QUẢ =================

            this.label4.AutoSize = true;
            this.label4.Location =
                new System.Drawing.Point(50, 250);

            this.label4.Text = "Kết quả";

            this.lblKetQua.AutoSize = true;

            this.lblKetQua.Font =
                new System.Drawing.Font(
                    "Times New Roman",
                    12F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblKetQua.Location =
                new System.Drawing.Point(150, 248);

            this.lblKetQua.Text = "";

            // ================= BUTTON =================

            this.btnLuu.Location =
                new System.Drawing.Point(450, 100);

            this.btnLuu.Size =
                new System.Drawing.Size(120, 40);

            this.btnLuu.Text = "Lưu";

            this.btnLuu.Click +=
                new System.EventHandler(
                    this.btnLuu_Click
                );

            this.btnLamMoi.Location =
                new System.Drawing.Point(450, 160);

            this.btnLamMoi.Size =
                new System.Drawing.Size(120, 40);

            this.btnLamMoi.Text = "Làm mới";

            this.btnLamMoi.Click +=
                new System.EventHandler(
                    this.btnLamMoi_Click
                );

            this.btnThoat.Location =
                new System.Drawing.Point(450, 220);

            this.btnThoat.Size =
                new System.Drawing.Size(120, 40);

            this.btnThoat.Text = "Thoát";

            this.btnThoat.Click +=
                new System.EventHandler(
                    this.btnThoat_Click
                );

            // ================= DATAGRIDVIEW =================

            this.dgvKetQua.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.dgvKetQua.Location =
                new System.Drawing.Point(30, 320);

            this.dgvKetQua.Size =
                new System.Drawing.Size(740, 220);

            this.dgvKetQua.CellClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvKetQua_CellClick
                );

            // ================= FORM =================

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 20F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(800, 580);

            this.Controls.Add(this.label5);

            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboCCCD);

            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtHoTen);

            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudDiem);

            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblKetQua);

            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnThoat);

            this.Controls.Add(this.dgvKetQua);

            this.Name = "Form3";

            this.Text = "Nhập Kết Quả Thi";

            this.Load +=
                new System.EventHandler(
                    this.Form3_Load
                );

            ((System.ComponentModel.ISupportInitialize)(this.nudDiem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;

        private System.Windows.Forms.ComboBox cboCCCD;
        private System.Windows.Forms.TextBox txtHoTen;

        private System.Windows.Forms.NumericUpDown nudDiem;

        private System.Windows.Forms.Label lblKetQua;

        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnThoat;

        private System.Windows.Forms.DataGridView dgvKetQua;
    }
}