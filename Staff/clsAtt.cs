using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;

namespace Staff
{
    internal class clsAtt
    {
       
        public DataTable GetData()
        {
            
            DataTable dt = new DataTable();
            OracleDataAdapter da = new OracleDataAdapter("SELECT a.staffID,s.firstname || ' ' ||s.lastname as fullname,p.Positionname,a.Logdate,TO_CHAR(Time_in, 'HH24:MI:SS AM') as time_in ,a.am_status,TO_CHAR(Time_Out, 'HH24:MI:SS AM') as time_Out,a.pm_status,\r\nEXTRACT(HOUR FROM (time_out - time_in)) AS Totalhours\r\nFROM atten_tbl a INNER JOIN stafff_tbl s on a.staffid=s.staffid INNER JOIN  position_tbl p on s.posid = p.positionid \r\nORDER BY a.attid DESC", clsGlobal.cn);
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
        
    }
}
