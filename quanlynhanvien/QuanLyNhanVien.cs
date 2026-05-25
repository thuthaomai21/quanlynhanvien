using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quanlynhanvien
{
    
    public partial class QuanLyNhanVien : Form
    {
        private string connectionString = @"Data Source=DESKTOP-836VU2L\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;";
        public QuanLyNhanVien()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM NhanVien";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                       hienthi.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void add_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            string sql = "INSERT INTO NhanVien(TenNV, SoDienThoai, DiaChi, TenDangNhap, MatKhau, VaiTro, DangLam) " +
                         "VALUES ( N'" + name.Text + "', '" + phone.Text + "', N'" + address.Text + "', '" + tendangnhap.Text + "', '" +pass.Text + "', N'" + position.Text + "', 1)";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Thêm thành công!");
            LoadData();
        }

        private void modify_Click(object sender, EventArgs e)
        {
            string ma = hienthi.CurrentRow.Cells["MaNV"].Value.ToString();
            string ten = hienthi.CurrentRow.Cells["TenNV"].Value.ToString();
            string sdt = hienthi.CurrentRow.Cells["SoDienThoai"].Value.ToString();
            string dc = hienthi.CurrentRow.Cells["DiaChi"].Value.ToString();
            string tdn = hienthi.CurrentRow.Cells["TenDangNhap"].Value.ToString();
            string mk = hienthi.CurrentRow.Cells["MatKhau"].Value.ToString();
            string vt = hienthi.CurrentRow.Cells["VaiTro"].Value.ToString();

            QuanLyNhanVien_Sua frm = new QuanLyNhanVien_Sua(ma, ten, sdt, dc, tdn, mk, vt);
            frm.ShowDialog(); 
            LoadData();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            string maCanXoa = hienthi.CurrentRow.Cells["MaNV"].Value.ToString();

            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            string sql = "DELETE FROM NhanVien WHERE MaNV = '" + maCanXoa + "'";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.ExecuteNonQuery(); 

            conn.Close();

            MessageBox.Show("Đã xóa nhân viên có mã: " + maCanXoa);
            LoadData();
        }

        private void thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void find_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            string sql = "SELECT * FROM NhanVien WHERE TenNV LIKE N'%" + search.Text + "%' OR SoDienThoai LIKE '%" + search.Text + "%'";

            SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            hienthi.DataSource = dt;

            conn.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
