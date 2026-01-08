using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Staff
{
    public partial class mainform : Form
    {

        public mainform()
        {
            InitializeComponent();
        }
        public void loadform(object form)
        {
            if (this.mainpanel.Controls.Count > 0)
            {
                this.mainpanel.Controls.RemoveAt(0);
            }
            Form f = form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }

        private void mainform_Load(object sender, EventArgs e)
        {
            clsGlobal.cn.ConnectionString = "Data Source=orcl; User ID=system ; Password= Mydb@2022";
            /*Login frm = new Login();
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();*/
          //  btndashboard.PerformClick();
            clsGlobal.cn.Open();

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            loadform(new Stafffrm());
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            loadform(new posfrm());
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            
            loadform(new Scan_att());
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            loadform(new Report());
        }

        private void btndashboard_Click(object sender, EventArgs e)
        {
            loadform(new dashboard());
        }

        private void btnuser_Click(object sender, EventArgs e)
        {
            loadform(new signin());
        }
    }
}
