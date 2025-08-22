using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace FAVIS
{
    class COleDB : IDataBase
    {
        OleDbConnection m_Connect = null;

        public COleDB()
        {

        }
  

        public string m_strConnectingString { get; set;  }

        public bool Open()
        {
            if (m_strConnectingString == null || m_strConnectingString == "")
            {
                return false;
            }

            try
            {
                m_Connect = new OleDbConnection(m_strConnectingString);

                m_Connect.Open();
            }
            catch
            {
                return false;
            }
            

            return true;
        }

        public void Close()
        {
            if (m_Connect == null)
            {
                return;
            }

            m_Connect.Close();
        }


        public bool CreateDataBase()
        {
            return true;
        }

        public bool CreateTable()
        {
            return true;
        }

        public string ExcuteQuery(string strQuery, DataGridView dataGridView = null)
        {
            if (m_strConnectingString == null || m_strConnectingString == "")
            {
                return null;
            }

           
            string strResult = "";

            try
            {
                DataSet DS = new DataSet();

                OleDbDataAdapter DBAdapter = new OleDbDataAdapter(strQuery, m_strConnectingString);


                DBAdapter.Fill(DS);
                DBAdapter.Update(DS);

                if (dataGridView != null)
                {
                    dataGridView.DataSource = DS.Tables[0].DefaultView;     // DS.Tables["Torque"].DefaultView;
                }

                DataTableReader rdr = DS.CreateDataReader();

                while (rdr.Read())
                {
                    int nCount = rdr.FieldCount;

                    for (int i = 0; i < nCount; i++)
                    {
                        strResult += rdr[i].ToString() + ",";
                    }
                }

                rdr.Close();
            }
            catch
            {
                strResult = null;
            }


            return strResult;
        }
    }
}
