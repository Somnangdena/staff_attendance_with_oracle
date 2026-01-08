using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Animation;
using Oracle.DataAccess.Client;

namespace Staff
{
    public partial class Report : Form
    {
        /*clsAtt clsrep = new clsAtt();
        OracleCommand cm = new OracleCommand();*/
        DataTable dt = new DataTable();
        OracleDataAdapter da = new OracleDataAdapter();
        public Report()
        {
            InitializeComponent();
            LoadCashier();
        }

        public void LoadCashier()
        {
            cboPosition.Items.Clear();
            cboPosition.Items.Add("All Position");
            OracleCommand cm = new OracleCommand("SELECT * FROM Position_tbl", clsGlobal.cn);
            OracleDataReader dr = cm.ExecuteReader();
            while (dr.Read())
            {
                cboPosition.Items.Add(dr["POSITIONNAME"].ToString());
            }
            dr.Close();
        }
        public void Getdata()
        {
            if (cboPosition.Text == "Select Position")
            {
                MessageBox.Show("Please Select Position", "Please select", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else { 
                if (cboPosition.Text == "All Position")
                {
                    dt.Clear();
                    da = new OracleDataAdapter(@"SELECT a.staffID,s.firstname || ' ' ||s.lastname as fullname,p.positionname,a.Logdate,TO_CHAR(Time_in, 'HH24:MI:SS AM') as time_in ,a.am_status,TO_CHAR(Time_Out, 'HH24:MI:SS AM') as time_Out,a.pm_status,
                                    EXTRACT(HOUR FROM(time_out - time_in)) AS Totalhours
                                    FROM atten_tbl a INNER JOIN stafff_tbl s on a.staffid = s.staffid  
                                    INNER JOIN  position_tbl p on s.posid = p.positionid
                                    where a.Logdate between'" + dtReportfrom.Value.ToString("dd/MM/yyyy") + "' and  '" + dtToreport.Value.ToString("dd/MM/yyyy") + "'", clsGlobal.cn);
                    da.Fill(dt);
                    dgvreport.DataSource = dt;
                }
                else
                {
                    dt.Clear();
                    da = new OracleDataAdapter(@"SELECT a.staffID,s.firstname || ' ' ||s.lastname as fullname,p.positionname,a.Logdate,TO_CHAR(Time_in, 'HH24:MI:SS AM') as time_in ,a.am_status,TO_CHAR(Time_Out, 'HH24:MI:SS AM') as time_Out,a.pm_status,
                                    EXTRACT(HOUR FROM(time_out - time_in)) AS Totalhours
                                    FROM atten_tbl a INNER JOIN stafff_tbl s on a.staffid = s.staffid  
                                    INNER JOIN  position_tbl p on s.posid = p.positionid
                                    where a.Logdate between'" + dtReportfrom.Value.ToString("dd/MM/yyyy") + "' and  '" + dtToreport.Value.ToString("dd/MM/yyyy") + "' and POSITIONNAME like '" + cboPosition.Text + "'", clsGlobal.cn);
                    da.Fill(dt);
                    if (dt.Rows.Count <= 0)
                    {
                        MessageBox.Show("Position Not Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        dgvreport.DataSource = dt;

                    }
                }        
            }
        }
        private void btnload_Click(object sender, EventArgs e)
        {
            try
            {
                Getdata();
            }
            catch
            {
                MessageBox.Show("Connection fail!","Fail");
            }
        }

        private void Report_Load(object sender, EventArgs e)
        {
            
        }

        private void btnexport_Click(object sender, EventArgs e)
        {
          
        }
    }
}
