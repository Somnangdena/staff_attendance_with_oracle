using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Animation;
using Oracle.DataAccess.Client;

namespace Staff
{
    public partial class Scan_att : Form
    {
        clsAtt objatt = new clsAtt();

        public Scan_att()
        {
            InitializeComponent();
        }
        
        private void Scan_att_Load(object sender, EventArgs e)
        {
            try
            {
                dgvatt.DataSource = objatt.GetData();
            }
            catch
            {
                MessageBox.Show("Connection fail!");
            }
            txtstaff.Focus();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labeldate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            labeltime.Text = DateTime.Now.ToString("T");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            /* DataTable dt = new DataTable();
             OracleCommand cmd = new OracleCommand();
             try
             {
                 if(txtstaff.Text == "") 
                 { 
                     MessageBox.Show("Please enter staff ID", "Warning" , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                 }
                 else
                 {
                     OracleDataAdapter da = new OracleDataAdapter("Select * From Staf_tbl Where S_ID ='" + txtstaff.Text + "'", clsGlobal.cn);
                     da.Fill(dt);
                     if(dt.Rows.Count > 0)
                     {
                         da.Dispose();
                         da = new OracleDataAdapter("Select * From ATTENDANCE_TBL Where Staff_ID ='" + txtstaff.Text + "' , LOGDATE = '" + labeldate.Text + "', AM_STATUS='Time in', PM_STATUS='TIME out'", clsGlobal.cn);
                         da.Fill(dt);
                         if (dt.Rows.Count > 0)
                         {
                             MessageBox.Show("You have already time in and time out for today", "Already", MessageBoxButtons.OK, MessageBoxIcon.Information);
                         }
                         else
                         {
                             da.Dispose();
                             da = new OracleDataAdapter("Select * From ATTENDANCE_TBL Where Staff_ID ='" + txtstaff.Text + "' || LOGDATE = '" + labeldate.Text + "'|| AM_STATUS='Time in'", clsGlobal.cn);
                             da.Fill(dt);
                             if (dt.Rows.Count > 0)
                             {
                                 cmd = new OracleCommand("UPDATE ATTENDANCE_TBL SET TIME_OUT='" + labeltime.Text + "', PM_STATUS='Time Out' Where Staff_ID ='" + txtstaff.Text + "' || LOGDATE = '" + labeldate.Text + "'", clsGlobal.cn);
                                 cmd.ExecuteNonQuery();
                                 MessageBox.Show("Successfully Time Out", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                             }
                             else
                             {
                                 cmd = new OracleCommand("INSERT INTO ATTENDANCE_TBL(Staff_ID,LOGDATE,TIME_IN,AM_STATUS)VALUES('" + txtstaff.Text + "','" + labeldate + "','" + labeltime + "',' Time in')" , clsGlobal.cn) ;
                                 cmd.ExecuteNonQuery();
                                 MessageBox.Show("Successfully Time In", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                             }
                         }
                     }
                     else
                     {
                         MessageBox.Show("Staff ID Not Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                     }
                 }

             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
             }*/
            DataTable dt = new DataTable();
            OracleCommand cmd = new OracleCommand();
            string s = DateTime.Now.ToString("T");
            DateTime d = DateTime.Parse(s);

            try
            {
                if (txtstaff.Text == "")
                {
                    MessageBox.Show("Please enter staff ID", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM Stafff_tbl WHERE StaffID ='" + txtstaff.Text + "'", clsGlobal.cn);
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        da.Dispose();
                        dt.Clear();
                        da = new OracleDataAdapter("SELECT * FROM ATTEN_TBL WHERE StaffID ='" + txtstaff.Text + "' AND LOGDATE = '" + labeldate.Text + "' AND AM_STATUS='Time in' AND PM_STATUS='Time Out'", clsGlobal.cn);
                        da.Fill(dt);
                        
                        if (dt.Rows.Count > 0)
                        {
                           
                            MessageBox.Show("You have already clocked in and clocked out for today", "Already", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            da.Dispose();
                            da = new OracleDataAdapter("SELECT * FROM ATTEN_TBL WHERE StaffID ='" + txtstaff.Text + "' AND LOGDATE = '" + labeldate.Text + "' AND AM_STATUS='Time in'", clsGlobal.cn);
                            dt.Clear();
                            da.Fill(dt);
                            
                            if (dt.Rows.Count > 0)
                            {
                                cmd = new OracleCommand("UPDATE ATTEN_TBL SET TIME_OUT='" + d + "', PM_STATUS='Time Out' WHERE StaffID ='" + txtstaff.Text + "' AND LOGDATE = '" + labeldate.Text + "'", clsGlobal.cn);
                                cmd.ExecuteNonQuery();
                                dgvatt.DataSource = objatt.GetData();
                                
                                MessageBox.Show("Successfully clocked out", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                cmd = new OracleCommand("INSERT INTO ATTEN_TBL(StaffID, LOGDATE, TIME_IN, AM_STATUS) VALUES('" + txtstaff.Text + "','" + labeldate.Text + "','" + d + "','Time in')", clsGlobal.cn);
                                cmd.ExecuteNonQuery();
                                dgvatt.DataSource = objatt.GetData();
                                MessageBox.Show("Successfully clocked in", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Staff ID Not Found", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    }
                }
                txtstaff.Clear();
                txtstaff.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtstaff_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvatt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void labeldate_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void labeltime_Click(object sender, EventArgs e)
        {

        }
    }
}
