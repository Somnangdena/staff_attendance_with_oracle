using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;

namespace Staff
{
    internal class clsStaff
    {
        //Member
        //Property
        public int S_ID { get; set; }
        public int STAFFID { get; set; }
        public decimal POSID { get; set; }
        public string FIRST_NAME { get; set; }
        public string LAST_NAME { get; set; }
        public string LatinName { get; set; }
        public string SEX { get; set; }
        public string POB { get; set; }
        public string ADDRESS { get; set; }
        public string PHONE { get; set; }
        public DateTime DOB { get; set; }
        public string EMAIL { get; set; }

       public byte[] PHOTO{ get; set; }
        //Method
        //GetData
        public DataTable GetData()
        {
            DataTable dt = new DataTable();
            OracleDataAdapter da = new OracleDataAdapter("SELECT   s.STAFFID,s.FIRSTNAME,s.LASTNAME,s.LATINNAME,s.SEX,s.POB,s.ADDRESS,s.PHONE,s.DOB,p.POSITIONNAME,s.EMAIL,s.PHOTO FROM  stafff_tbl  s INNER JOIN  POSITION_TBL p on  s.posid = p.positionid", clsGlobal.cn);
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
            OracleDataAdapter da = new OracleDataAdapter("SELECT   s.STAFFID,s.FIRSTNAME,s.LASTNAME,s.LATINNAME,s.SEX,s.POB,s.ADDRESS,s.PHONE,s.DOB,p.POSITIONNAME,s.EMAIL,s.PHOTO FROM  stafff_tbl  s INNER JOIN  POSITION_TBL p on  s.posid = p.positionid Where s.STAFFID || lower( s.FIRSTNAME || s.LASTNAME)  like '%' || lower(:q) || '%'", clsGlobal.cn);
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
            OracleCommand cmd = new OracleCommand("STAFFF_TBL_tapi.ins", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_POB", POB);
            cmd.Parameters.Add("p_POSID", POSID);
            cmd.Parameters.Add("p_LAST_NAME", LAST_NAME);
            cmd.Parameters.Add("p_LATINNAME", LatinName);
            cmd.Parameters.Add("p_DOB", DOB);
            cmd.Parameters.Add("p_SEX", SEX);
            cmd.Parameters.Add("p_ADDRESS", ADDRESS);
            cmd.Parameters.Add("p_PHONE", PHONE);
            cmd.Parameters.Add("p_STAFFID", STAFFID);
            cmd.Parameters.Add("p_FIRST_NAME", FIRST_NAME);
            if (PHOTO == null)
                cmd.Parameters.Add("p_PHOTO",OracleDbType.Blob).Value = DBNull.Value;
            else
                cmd.Parameters.Add("p_PHOTO",OracleDbType.Blob).Value = PHOTO;
            cmd.Parameters.Add("p_EMAIL", EMAIL);
            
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
            OracleCommand cmd = new OracleCommand("STAFFF_TBL_tapi.upd", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_POB", POB);
            cmd.Parameters.Add("p_POSID", POSID);
            cmd.Parameters.Add("p_LAST_NAME", LAST_NAME);
            cmd.Parameters.Add("p_LATINNAME", LatinName);
            cmd.Parameters.Add("p_DOB", DOB);
            cmd.Parameters.Add("p_SEX", SEX);
            cmd.Parameters.Add("p_ADDRESS", ADDRESS);
            cmd.Parameters.Add("p_PHONE", PHONE);
            cmd.Parameters.Add("p_STAFFID", STAFFID);
            cmd.Parameters.Add("p_FIRST_NAME", FIRST_NAME);
            if (PHOTO == null)
                cmd.Parameters.Add("p_PHOTO", OracleDbType.Blob).Value = DBNull.Value;
            else
                cmd.Parameters.Add("p_PHOTO", OracleDbType.Blob).Value = PHOTO;
            cmd.Parameters.Add("p_EMAIL", EMAIL);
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
            OracleCommand cmd = new OracleCommand("STAFFF_TBL_tapi.del", clsGlobal.cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_S_ID", S_ID);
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
