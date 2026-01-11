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

namespace De4
{
    public partial class Form1 : Form
    {
        private string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=De4;Integrated Security=true";
        private SqlConnection myCon;
        private SqlCommand myCom;
        private SqlDataAdapter myDA;
        private DataSet myDS;
        private DataTable myDT;
        public Form1()
        {
            InitializeComponent();
        }

        private void Display()
        {
            string sql = "Select * from NhaCungCap";
            myDA = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myDA.Fill(myDS, "NhaCungCap");
            myDT = myDS.Tables["NhaCungCap"];
            dgvDSNCC.DataSource = myDT;
            dgvDSNCC.AutoGenerateColumns = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            myCon = new SqlConnection(conStr);
            myCon.Open();
            Display();
        }

        private void dgvDSNCC_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = e.RowIndex;
                txtMa.Text = myDT.Rows[r]["MaNhaCungCap"].ToString();
                txtTen.Text = myDT.Rows[r]["HoTen"].ToString();
                txtDiaChi.Text = myDT.Rows[r]["DiaChi"].ToString();
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = "Insert into NhaCungCap values (N'" + txtTen.Text + "', N'" + txtDiaChi.Text + "')";
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = "Update NhaCungCap set HoTen = N'"+ txtTen.Text +"', DiaChi = N'"+ txtDiaChi.Text +"' where MaNhaCungCap = " + txtMa.Text;
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql = "Delete from NhaCungCap where MaNhaCungCap = " + txtMa.Text;
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnTKiem_Click(object sender, EventArgs e)
        {
            string sql = "Select * from NhaCungCap where 1=1";
            if (ckbTKma.Checked)
            {
                sql += " and MaNhaCungCap = " + txtTKma.Text;
            }
            if (ckbTKten.Checked)
            {
                sql += " and HoTen like N'%" + txtTKten.Text + "%'";
            }
            myDA = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myDA.Fill(myDS, "NhaCungCap");
            myDT = myDS.Tables["NhaCungCap"];
            dgvDSNCC.DataSource = myDT;
            dgvDSNCC.AutoGenerateColumns = false;
        }
    }
}
