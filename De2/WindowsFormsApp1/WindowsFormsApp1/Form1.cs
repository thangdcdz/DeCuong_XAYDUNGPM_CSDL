using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=De2;Integrated Security=True";
        private SqlConnection myCon;
        private SqlCommand myCom;
        private SqlDataAdapter myDA;
        private DataSet myDS;
        private DataTable myTable;
        public Form1()
        {
            InitializeComponent();
        }
        private void Display()
        {
            string sql = "Select * from NhanVien";
            myDA = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myDA.Fill(myDS, "NhanVien");
            myTable = myDS.Tables["NhanVien"];
            dgvDSNV.DataSource = myTable;
            dgvDSNV.AutoGenerateColumns = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            myCon = new SqlConnection(conStr);
            myCon.Open();
            Display();
        }

        private void dgvDSNV_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = e.RowIndex;
                txtMaNV.Text = myTable.Rows[r]["MaNhanVien"].ToString();
                txtHoTen.Text = myTable.Rows[r]["HoTen"].ToString();
                dtpNgaySinh.Value = DateTime.Parse(myTable.Rows[r]["NgaySinh"].ToString());
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtHoTen.Text == "")
            {
                MessageBox.Show("Trống họ tên", "Thông báo lỗi");
                return;
            }
            try
            {
                string sql = "Insert into NhanVien values (N'" + txtHoTen.Text + "', '" + dtpNgaySinh.Value.ToString("MM/dd/yyyy") + "')";
                myCom = new SqlCommand(sql, myCon);
                myCom.ExecuteNonQuery();
                Display();
            }
            catch
            {
                MessageBox.Show("Lỗi thêm dữ liệu", "Thông báo lỗi");
                return;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Trống mã nhân viên", "Thông báo lỗi");
                return;
            }
            try
            {
                string sql = "Update NhanVien set HoTen = N'" +
                txtHoTen.Text + "', NgaySinh = '" +
                dtpNgaySinh.Value.ToString("MM/dd/yyyy") + "' where MaNhanVien = " + txtMaNV.Text;
                myCom = new SqlCommand(sql, myCon);
                myCom.ExecuteNonQuery();
                Display();
            }
            catch
            {
                MessageBox.Show("Lỗi sửa dữ liệu", "Thông báo lỗi");
                return;
            }
            
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Trống mã nhân viên", "Thông báo lỗi");
                return;
            }
            try
            {
                string sql1 = "Delete from NgoaiNguNhanVien where MaNhanVien = " + txtMaNV.Text;
                myCom = new SqlCommand(sql1, myCon);
                myCom.ExecuteNonQuery();
                string sql = "Delete from NhanVien where MaNhanVien = " + txtMaNV.Text;
                myCom = new SqlCommand(sql, myCon);
                myCom.ExecuteNonQuery();
                Display();
            }
            catch
            {
                MessageBox.Show("Lỗi xoá dữ liệu", "Thông báo lỗi");
                return;
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql = "Select * from NhanVien where 1=1";
            if (ckbTKma.Checked)
            {
                sql += " and MaNhanVien = " + txtTKma.Text;
            }
            if (ckbTKten.Checked)
            {
                sql += "and HoTen like N'%" + txtTKten.Text + "%'";
            }
            myDA = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myDA.Fill(myDS, "NhanVien");
            myTable = myDS.Tables["NhanVien"];
            dgvDSNV.DataSource = myTable;
            dgvDSNV.AutoGenerateColumns = false;
        }
    }
}
