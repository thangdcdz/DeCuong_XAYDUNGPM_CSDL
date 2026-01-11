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

namespace De1
{
    public partial class Form1 : Form
    {
        private string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=De1;Integrated Security=True";
        private SqlConnection myCon;
        private SqlCommand myCom;
        private SqlDataAdapter myAdapter;
        private DataSet myS;
        private DataTable myTable;
        public Form1()
        {
            InitializeComponent();
        }
        private void Display()
        {
            string sql = "Select * from DienVien";
            myAdapter = new SqlDataAdapter(sql, myCon);
            myS = new DataSet();
            myAdapter.Fill(myS, "DienVien");
            myTable = myS.Tables["DienVien"];
            dgvDSDV.DataSource = myTable;
            dgvDSDV.AutoGenerateColumns = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            myCon = new SqlConnection(conStr);
            myCon.Open();
            Display();
        }

        private void dgvDSDV_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = e.RowIndex;
                txtMaDV.Text = myTable.Rows[r]["MaDienVien"].ToString();
                txtTenDV.Text = myTable.Rows[r]["HoTen"].ToString();
                dtpNgaySinh.Value = DateTime.Parse(myTable.Rows[r]["NgaySinh"].ToString());
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenDV.Text == "")
            {
                MessageBox.Show("Tên còn trống", "Thông báo lỗi");
                return;
            }
            try
            {
                string sql = "Insert into DienVien values(N'"
                + txtTenDV.Text + "', '"
                + dtpNgaySinh.Value.ToString("MM/dd/yyyy") + "')";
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
            if (txtMaDV.Text == "")
            {
                MessageBox.Show("Mã còn trống", "Thông báo lỗi");
                return;
            }
            try
            {
                string sql = "Update DienVien set HoTen = N'"
                + txtTenDV.Text + "', NgaySinh = '"
                + dtpNgaySinh.Value.ToString("MM/dd/yyyy") + "' where MaDienVien = " + txtMaDV.Text;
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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaDV.Text == "")
            {
                MessageBox.Show("Tên còn trống", "Thông báo lỗi");
                return;
            }
            DialogResult kq = MessageBox.Show("Bạn có muốn xoá không", "Cảnh báo", MessageBoxButtons.OKCancel);
            if (kq == DialogResult.OK)
            {
                try
                {
                    string sql = "Delete from DienVien where MaDienVien = " + txtMaDV.Text;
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
            else
            {
                return;
            }
            
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql = "Select * from DienVien where 1=1";
            if (ckbTKma.Checked)
            {
                sql += " and MaDienVien = " + txtTKma.Text;
            }
            if (ckbTKten.Checked)
            {
                sql += " and HoTen like N'%" + txtTKten.Text + "%'"; 
            }
            myAdapter = new SqlDataAdapter(sql, myCon);
            myS = new DataSet();
            myAdapter.Fill(myS, "DienVien");
            myTable = myS.Tables["DienVien"];
            dgvDSDV.DataSource = myTable;
            dgvDSDV.AutoGenerateColumns = false;
        }
    }
}
