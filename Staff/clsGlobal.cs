using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace Staff
{
    internal class clsGlobal
    {
        public static OracleConnection cn = new OracleConnection();
        OracleCommand cm = new OracleCommand();
        public DataTable getTable(string qury)
        {
            cm = new OracleCommand(qury, cn);
            OracleDataAdapter adapter = new OracleDataAdapter(cm);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
        public static void ClearTextBox(Form frm)
        {
            foreach (Control c in frm.Controls)
            {
                if (c.GetType() == typeof(TextBox))
                {
                    c.Text = "";
                }
            }
        }
        
    }
}
