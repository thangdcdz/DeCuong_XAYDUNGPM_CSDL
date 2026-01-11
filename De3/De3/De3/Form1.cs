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

namespace De3
{
    public partial class Form1 : Form
    {
        private string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=De3;Integrated Security=True";
        private SqlConnection myCon;
        private SqlCommand myCom;
        private SqlDataAdapter myAD;
        private DataSet myDS;
        private DataTable myTable;
        public Form1()
        {
            InitializeComponent();
        }

        private void Display()
        {
            string sql = "Select * from NgoaiNgu";
            myAD = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myAD.Fill(myDS, "NgoaiNgu");
            myTable = myDS.Tables["NgoaiNgu"];
            dgvDSNN.DataSource = myTable;
            dgvDSNN.AutoGenerateColumns = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            myCon = new SqlConnection(conStr);
            myCon.Open();
            Display();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = "Insert into NgoaiNgu values(N'"+ txtTen.Text +"')";
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = "Update NgoaiNgu set TenNgoaiNgu = N'" + txtTen.Text + "' where MaNgoaiNgu = " + txtMa.Text;
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql = "Delete from NgoaiNgu where MaNgoaiNgu = " + txtMa.Text;
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnTKiem_Click(object sender, EventArgs e)
        {
            string sql = "Select * from NgoaiNgu where 1=1";
            if (ckbTKma.Checked)
            {
                sql += " and MaNgoaiNgu = " + txtTKma.Text;
            }
            if (ckbTKten.Checked)
            {
                sql += " and TenNgoaiNgu like N'%" + txtTkten.Text + "%'";
            }
            myAD = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myAD.Fill(myDS, "NgoaiNgu");
            myTable = myDS.Tables["NgoaiNgu"];
            dgvDSNN.DataSource = myTable;
            dgvDSNN.AutoGenerateColumns = false;
        }

        private void dgvDSNN_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = e.RowIndex;
                txtMa.Text = myTable.Rows[r]["MaNgoaiNgu"].ToString();
                txtTen.Text = myTable.Rows[r]["TenNgoaiNgu"].ToString();
            }
            catch { }
        }
    }
}
