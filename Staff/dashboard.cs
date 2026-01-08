using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace Staff
{
    public partial class dashboard : Form
    {
        clsGlobal cls = new clsGlobal();
        OracleCommand cm = new OracleCommand();
        OracleCommand cm1 = new OracleCommand();
        OracleCommand cm2 = new OracleCommand();

        public dashboard()
        {
            InitializeComponent();
        }

        private void dashboard_Load(object sender, EventArgs e)
        {

            string date = DateTime.Now.ToString("dd/MM/yyyy");
            cm = new OracleCommand("SELECT COUNT(*) FROM stafff_tbl", clsGlobal.cn);
            var count = cm.ExecuteScalar();
            lblstaff.Text = count.ToString();

            cm1 = new OracleCommand("SELECT COUNT(*) FROM Position_tbl", clsGlobal.cn);
            var count1 = cm1.ExecuteScalar();
            lblpos.Text = count1.ToString();

            cm2 = new OracleCommand("SELECT COUNT(*) FROM atten_tbl Where logdate  BETWEEN '" + date + "' and '" + date + "'", clsGlobal.cn);
            var count2 = cm2.ExecuteScalar();
            lblatt.Text = count2.ToString();
        }
    }
}
