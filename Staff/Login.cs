using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Staff
{
    public partial class Login : Form
    {

        public Login()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Exit Application?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            clsGlobal.cn.ConnectionString = "Data Source=orcl; User ID=system ; Password= Mydb@2021";
            try
            {
                if (txtusername.Text == "" || txtpassword.Text == "")
                {
                    MessageBox.Show(" Enter UserName and Password .");
                    return;
                }

                OracleCommand cmd = new OracleCommand("SELECT * FROM USER_TBL where USERNAME=:username and PASS=:pass", clsGlobal.cn);
                cmd.Parameters.Add(":username", txtusername.Text);
                cmd.Parameters.Add(":pass", txtpassword.Text);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Login Success.","Welcome");
                    mainform mf = new mainform();
                    mf.lbuser.Text = txtusername.Text;
                    mf.ShowDialog();
                    this.Dispose();
                }
                else
                {
                    MessageBox.Show("Not Registered User or Invalid Name/Password");
                    txtusername.Text = "";
                    txtpassword.Text = "";
                    txtusername.Focus();
                }
                
            }
            catch
            {
                MessageBox.Show("Network error!", "Connection");
            }
        }
    }
}
