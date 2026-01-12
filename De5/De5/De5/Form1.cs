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

namespace De5
{
    public partial class Form1 : Form
    {
        private string conStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=De5;Integrated Security=True";
        private SqlConnection myCon;
        private SqlCommand myCom;
        private SqlDataAdapter myDA;
        private DataSet myDS;
        private DataTable myTable;
        private DataTable myTableDVT;
        public Form1()
        {
            InitializeComponent();
        }

        private void Display ()
        {
            string sql = "Select HH.*, TenDonViTinh from HangHoa HH inner join DonViTinh DVT on HH.MaDonViTinh = DVT.MaDonViTinh";
            myDA = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myDA.Fill(myDS, "HangHoa");
            myTable = myDS.Tables["HangHoa"];
            dgvDSHH.DataSource = myTable;
            dgvDSHH.AutoGenerateColumns = false;
        }

        private void TaoCombo ()
        {
            string sql = "Select * from DonViTinh";
            myDA = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myDA.Fill(myDS, "DonViTinh");
            myTableDVT = myDS.Tables["DonViTinh"];

            if (myTableDVT.Rows.Count >= 0)
            {
                cmbDonViTinh.DataSource = myTableDVT;
                cmbDonViTinh.DisplayMember = "TenDonViTinh";
                cmbDonViTinh.ValueMember = "MaDonViTinh";
                cmbDonViTinh.SelectedIndex = 0;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            myCon = new SqlConnection(conStr);
            myCon.Open();
            Display();
            TaoCombo();
        }

        private void dgvDSHH_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int r = e.RowIndex;
                txtMa.Text = myTable.Rows[r]["MaHangHoa"].ToString();
                txtTen.Text = myTable.Rows[r]["TenHangHoa"].ToString();
                cmbDonViTinh.SelectedValue = myTable.Rows[r]["MaDonViTinh"].ToString();
                txtGhiChu.Text = myTable.Rows[r]["GhiChu"].ToString();
            }
            catch { }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql = "Insert into HangHoa values ( N'"+ txtTen.Text +"', "+ cmbDonViTinh.SelectedValue.ToString()+", N'"+ txtGhiChu.Text+"')";
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql = "Update HangHoa set TenHangHoa = N'"+ 
                            txtTen.Text +"', MaDonViTinh = "+
                            cmbDonViTinh.SelectedValue.ToString() +", GhiChu = N'"+
                            txtGhiChu.Text +"' where MaHangHoa = " + txtMa.Text;
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql = "Delete from HangHoa where MaHangHoa = " + txtMa.Text;
            myCom = new SqlCommand(sql, myCon);
            myCom.ExecuteNonQuery();
            Display();
        }

        private void btnTKiem_Click(object sender, EventArgs e)
        {
            string sql = "Select HH.*, TenDonViTinh from HangHoa HH inner join DonViTinh DVT on HH.MaDonViTinh = DVT.MaDonViTinh where 1=1";
            if (ckbTKma.Checked)
            {
                sql += " and MaHangHoa = " + txtTKma.Text;
            }
            if (ckbTKten.Checked)
            {
                sql += " and TenHangHoa like N'%" + txtTKten.Text + "%'";
            }
            myDA = new SqlDataAdapter(sql, myCon);
            myDS = new DataSet();
            myDA.Fill(myDS, "HangHoa");
            myTable = myDS.Tables["HangHoa"];
            dgvDSHH.DataSource = myTable;
            dgvDSHH.AutoGenerateColumns = false;
        }
    }
}
