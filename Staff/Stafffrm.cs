using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using Zen.Barcode;

namespace Staff
{
    public partial class Stafffrm : Form
    {
        clsStaff objstaff = new clsStaff();
        clsGlobal cls = new clsGlobal();
        public Stafffrm()
        {
            InitializeComponent();
        }
        public void LoadBrand()
        {
            cbopos.Items.Clear();
            cbopos.DataSource = cls.getTable("SELECT * FROM POSITION_TBL");
            cbopos.DisplayMember = "POSITIONNAME";
            cbopos.ValueMember = "POSITIONID";
        }

        private void Stafffrm_Load(object sender, EventArgs e)
        {
           // clsGlobal.cn.ConnectionString = "Data Source=orcl; User ID=system ; Password= Mydb@2021";
           LoadBrand();
            try
            {
                dgvstaff.DataSource = objstaff.GetData();
            }
            catch
            {
                MessageBox.Show("Connection fail!");
            }
            dgvstaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        }


        private void btnsave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to insert this record?", "Insert Staff", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objstaff.STAFFID = int.Parse(txtstaffID.Text == "" ? "0" : txtstaffID.Text);
                objstaff.FIRST_NAME = txtFirstname.Text;
                objstaff.LAST_NAME = txtLastname.Text;
                objstaff.LatinName = txtlatin.Text;
                objstaff.SEX = cboSex.Text;
                objstaff.POSID = (decimal)cbopos.SelectedValue;
                objstaff.POB = txtPOB.Text;
                objstaff.ADDRESS = txtAddress.Text;
                objstaff.PHONE = txtPhone.Text;
                objstaff.DOB = dtpDOB.Value;
                objstaff.EMAIL = txtEmail.Text;
                if (opfPhoto.FileName != "")
                    objstaff.PHOTO = File.ReadAllBytes(opfPhoto.FileName);
                else
                    objstaff.PHOTO = null;

                if (objstaff.Insert())
                {
                    dgvstaff.DataSource = objstaff.GetData();
                    MessageBox.Show("Insert success","Success");
                }
                else
                {
                    MessageBox.Show("Insert Fail!","Fail");
                }
            }
        }

        private void btnupload_Click(object sender, EventArgs e)
        {
            opfPhoto.ShowDialog();

        }

        private void opfPhoto_FileOk(object sender, CancelEventArgs e)
        {
            picPhoto.Image = Image.FromFile(opfPhoto.FileName);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to update Staff?", "Update Staff", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objstaff.STAFFID = int.Parse(txtstaffID.Text == "" ? "0" : txtstaffID.Text);
                objstaff.FIRST_NAME = txtFirstname.Text;
                objstaff.LAST_NAME = txtLastname.Text;
                objstaff.LatinName = txtlatin.Text;
                objstaff.SEX = cboSex.Text;
                objstaff.POSID = (decimal)cbopos.SelectedValue;
                objstaff.POB = txtPOB.Text;
                objstaff.ADDRESS = txtAddress.Text;
                objstaff.PHONE = txtPhone.Text;
                objstaff.DOB = dtpDOB.Value;
                objstaff.EMAIL = txtEmail.Text;
                if (opfPhoto.FileName != "")
                    objstaff.PHOTO = File.ReadAllBytes(opfPhoto.FileName);
                else
                {
                    if (dgvstaff.CurrentRow.Cells["Photo"].Value == DBNull.Value)
                        objstaff.PHOTO = null;
                    else
                        objstaff.PHOTO = (byte[])dgvstaff.CurrentRow.Cells["Photo"].Value;
                }

                if (objstaff.Update())
                {
                    dgvstaff.DataSource = objstaff.GetData();
                    MessageBox.Show("Update success", "Success");
                }
                else
                {
                    MessageBox.Show("Update Fail!", "Fail");
                }
            }
        }

        private void dgvstaff_SelectionChanged(object sender, EventArgs e)
        {
            txtstaffID.Text = dgvstaff.CurrentRow.Cells["STAFFID"].Value.ToString();
            txtFirstname.Text = dgvstaff.CurrentRow.Cells["FIRSTNAME"].Value.ToString();
            txtLastname.Text = dgvstaff.CurrentRow.Cells["LASTNAME"].Value.ToString();
            txtlatin.Text = dgvstaff.CurrentRow.Cells["LATINNAME"].Value.ToString();
            cboSex.Text = dgvstaff.CurrentRow.Cells["SEX"].Value.ToString();
            cbopos.SelectedIndex = cbopos.FindStringExact(dgvstaff.CurrentRow.Cells["POSITIONNAME"].Value.ToString());
            txtPOB.Text = dgvstaff.CurrentRow.Cells["POB"].Value.ToString();
            txtAddress.Text = dgvstaff.CurrentRow.Cells["ADDRESS"].Value.ToString();
            txtPhone.Text = dgvstaff.CurrentRow.Cells["PHONE"].Value.ToString();
            dtpDOB.Value = Convert.ToDateTime(dgvstaff.CurrentRow.Cells["DOB"].Value);
            txtEmail.Text = dgvstaff.CurrentRow.Cells["EMAIL"].Value.ToString();
            opfPhoto.FileName = "";
            if (dgvstaff.CurrentRow.Cells["PHOTO"].Value != DBNull.Value)
            {
                MemoryStream ms = new MemoryStream((byte[])dgvstaff.CurrentRow.Cells["PHOTO"].Value);
                picPhoto.Image = Image.FromStream(ms);
            }
            else
            {
                picPhoto.Image = null;
            }

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete this record?", "Staff deletion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                objstaff.S_ID = int.Parse(txtstaffID.Text == "" ? "0" : txtstaffID.Text);


                if (objstaff.Delete())
                {
                    dgvstaff.DataSource = objstaff.GetData();
                    MessageBox.Show("Delete success","success");
                }
                else
                {
                    MessageBox.Show("Delete Fail!","Fail");
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
             dgvstaff.DataSource = objstaff.GetData(txtSearch.Text);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsGlobal.ClearTextBox(this);
            cbopos.SelectedIndex = 0;
            dtpDOB.Value = DateTime.Now;
            picPhoto.Image = null;
            txtstaffID.Focus();
        }

        private void dgvstaff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvstaff.Columns[e.ColumnIndex].Name;
            if (colName == "Barcode")
            {
                card c = new card(this);
                c.lbID.Text = dgvstaff.Rows[e.RowIndex].Cells["STAFFID"].Value.ToString();
                c.lbName.Text = dgvstaff.Rows[e.RowIndex].Cells["LATINNAME"].Value.ToString().ToUpper();
                c.lbGender.Text = dgvstaff.Rows[e.RowIndex].Cells["SEX"].Value.ToString();
                c.lbPos.Text = dgvstaff.Rows[e.RowIndex].Cells["POSITIONNAME"].Value.ToString();

                if (dgvstaff.CurrentRow.Cells["PHOTO"].Value != DBNull.Value)
                {
                    MemoryStream ms = new MemoryStream((byte[])dgvstaff.CurrentRow.Cells["PHOTO"].Value);
                    c.picimage.Image = Image.FromStream(ms);
                }
                else
                {
                    c.picimage.Image = null;
                }
            
                Code128BarcodeDraw barcode = BarcodeDrawFactory.Code128WithChecksum;
                c.picbarcode.Image = barcode.Draw(dgvstaff.Rows[e.RowIndex].Cells[1].Value.ToString(), 60, 2);

                c.ShowDialog();
            }
        }
    }
}
