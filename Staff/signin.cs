using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staff
{
    public partial class signin : Form
    {
        clsuser objuser = new clsuser();
        public signin()
        {
            InitializeComponent();
        }

        private void signin_Load(object sender, EventArgs e)
        {
            try
            {
                dgvuser.DataSource = objuser.GetData();
            }
            catch
            {
                MessageBox.Show("Connection fail!");
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to insert this record?", "Insert record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objuser.UserID = int.Parse(txtuID.Text == "" ? "0" : txtuID.Text);
                objuser.UserNAME = txtUname.Text;
                objuser.password = txtpass.Text;

                if (objuser.Insert())
                {
                    dgvuser.DataSource = objuser.GetData();
                    MessageBox.Show("Insert success", "success");
                }
                else
                {
                    MessageBox.Show("Insert Fail!");
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure want to update record", "Update record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                objuser.UserID = int.Parse(txtuID.Text == "" ? "0" : txtuID.Text);
                objuser.UserNAME = txtUname.Text;
                objuser.password = txtpass.Text;

                if (objuser.Update())
                {
                    dgvuser.DataSource = objuser.GetData();
                    MessageBox.Show("Update success", "Success");
                }
                else
                {
                    MessageBox.Show("Update Fail!", "Fail");
                }
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete this record?", "Position deletion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                objuser.UserID = int.Parse(txtuID.Text == "" ? "0" : txtuID.Text);


                if (objuser.Delete())
                {
                    dgvuser.DataSource = objuser.GetData();
                    MessageBox.Show("Delete success");
                }
                else
                {
                    MessageBox.Show("Delete Fail!");
                }
            }
        }

        private void dgvuser_SelectionChanged(object sender, EventArgs e)
        {
            txtuID.Text = dgvuser.CurrentRow.Cells["USERID"].Value.ToString();
            txtUname.Text = dgvuser.CurrentRow.Cells["USERNAME"].Value.ToString();
            txtpass.Text = dgvuser.CurrentRow.Cells["PASS"].Value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtuID.Clear();
            txtUname.Clear();
            txtpass.Clear();
            txtuID.Focus();
        }
    }
}
