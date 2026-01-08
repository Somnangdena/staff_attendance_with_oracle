using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Staff
{
    internal class clsposi
    {
        public int POSITIONID{get; set;}
        public string POSITIONNAME { get; set; }

        //Method
        //GetData
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            OracleDataAdapter da = new OracleDataAdapter("Select * From POSITION_Tbl", clsGlobal.cn);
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
        public DataTable GetData(string q)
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
        }

        //Insert
        public bool Insert()
        {
            bool check = false;
            OracleCommand cmd = new OracleCommand("POSITION_TBL_tapi.ins", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_POSITIONNAME", POSITIONNAME );
            cmd.Parameters.Add("p_POSITIONID", POSITIONID);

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
            OracleCommand cmd = new OracleCommand("POSITION_TBL_tapi.upd", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_POSITIONNAME", POSITIONNAME);
            cmd.Parameters.Add("p_POSITIONID", POSITIONID);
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
            OracleCommand cmd = new OracleCommand("POSITION_TBL_tapi.del", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_POSITIONID", POSITIONID);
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
