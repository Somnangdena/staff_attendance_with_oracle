using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;

namespace Staff
{
    internal class clsuser
    {
        public int UserID { get; set; }
        public string UserNAME { get; set; }
        public string password { get; set; }


        //Method
        //GetData
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            OracleDataAdapter da = new OracleDataAdapter("Select * From User_tbl", clsGlobal.cn);
            try
            {
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt = null;
            }
            return dt;
        }
        //Search
        /*public DataTable GetData(string q)
        {
            DataTable dt = new DataTable();
            OracleDataAdapter da = new OracleDataAdapter("Select * From POSITION_Tbl Where POSITIONID || lower(POSITIONNAME )  like '%' || lower(:q) || '%'", clsGlobal.cn);
            da.SelectCommand.Parameters.Add(":q", q);
            try
            {
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                dt = null;
            }
            return dt;
        }*/

        //Insert
        public bool Insert()
        {
            bool check = false;
            OracleCommand cmd = new OracleCommand("USER_TBL_tapi.ins", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_PASS", password);
            cmd.Parameters.Add("p_USERID", UserID);
            cmd.Parameters.Add("p_USERNAME", UserNAME);

            try
            {
                cmd.ExecuteNonQuery();
                check = true;
            }
            catch (Exception ex)
            {
                check = false;
            }
            return check;
        }
        //Update
        public bool Update()
        {
            bool check = false;
            OracleCommand cmd = new OracleCommand("USER_TBL_tapi.upd", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_PASS", password);
            cmd.Parameters.Add("p_USERID", UserID);
            cmd.Parameters.Add("p_USERNAME", UserNAME);
            try
            {
                cmd.ExecuteNonQuery();
                check = true;
            }
            catch (Exception ex)
            {
                check = false;
            }
            return check;
        }
        //Delete
        public bool Delete()
        {
            bool check = false;
            OracleCommand cmd = new OracleCommand("USER_TBL_tapi.del", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_USERID", UserID);
            try
            {
                cmd.ExecuteNonQuery();
                check = true;
            }
            catch (Exception ex)
            {
                check = false;
            }
            return check;
        }

    }
}
