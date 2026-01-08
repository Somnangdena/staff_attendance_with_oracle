using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Staff
{
    public partial class posfrm : Form
    {
        clsposi objpos = new clsposi();

        public posfrm()
        {
            InitializeComponent();
        }

        private void posfrm_Load(object sender, EventArgs e)
        {
           // clsGlobal.cn.ConnectionString = "Data Source=orcl; User ID=system ; Password= Mydb@2021";
            try
            {
                dgvpos.DataSource = objpos.GetData();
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
                objpos.POSITIONID = int.Parse(txtposid.Text == "" ? "0" : txtposid.Text);
                objpos.POSITIONNAME = txtposname.Text;


                if (objpos.Insert())
                {
                    dgvpos.DataSource = objpos.GetData();
                    MessageBox.Show("Insert success","");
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
                objpos.POSITIONID = int.Parse(txtposid.Text == "" ? "0" : txtposid.Text);
                objpos.POSITIONNAME = txtposname.Text;


                if (objpos.Update())
                {
                    dgvpos.DataSource = objpos.GetData();
                    MessageBox.Show("Update success", "Success");
                }
                else
                {
                    MessageBox.Show("Update Fail!", "Fail");
                }
            }
        }

        private void dgvpos_SelectionChanged(object sender, EventArgs e)
        {
            txtposid.Text = dgvpos.CurrentRow.Cells["POSITIONID"].Value.ToString();
            txtposname.Text = dgvpos.CurrentRow.Cells["POSITIONNAME"].Value.ToString();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to delete this record?", "Position deletion", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                objpos.POSITIONID = int.Parse(txtposid.Text == "" ? "0" : txtposid.Text);


                if (objpos.Delete())
                {
                    dgvpos.DataSource = objpos.GetData();
                    MessageBox.Show("Delete success", "Sccess");
                }
                else
                {
                    MessageBox.Show("Delete Fail!", "Fail");
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtposid.Clear();
            txtposname.Clear();
            txtposid.Focus();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvpos.DataSource = objpos.GetData(txtSearch.Text);

        }
    }
}
