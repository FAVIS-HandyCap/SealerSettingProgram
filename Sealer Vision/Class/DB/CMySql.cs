using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

using MySql.Data.MySqlClient;   // MySql Connector 설치 필요

namespace FAVIS
{
    class CMySql : IDataBase
    {
        public MySqlConnection m_connDB;
        public string m_strErrorString;
        private bool m_bOpen;

        public CMySql()
        {
            m_connDB = new MySqlConnection();
            m_strConnectingString = "";
            m_strErrorString = "";
            m_bOpen = false;
        }

        ~CMySql()
        {
            if (m_connDB != null)
            {
                if (m_connDB.State == ConnectionState.Open)
                {
                    m_connDB.Close();
                }

                m_connDB.Dispose();
            }
        }

        public string m_strConnectingString { get; set;  }

        public bool Open()
        {
            if (m_strConnectingString == null || m_strConnectingString == "")
            {
                return false;
            }

            bool bRet = false;

            if (m_strConnectingString != "")
            {
                try
                {
                    m_connDB.ConnectionString = m_strConnectingString;

                    m_connDB.Open();

                    if (m_connDB.State == ConnectionState.Open)
                    {
                        bRet = true;
                    }
                }
                catch (MySqlException ex)
                {
                    m_strErrorString = ex.ToString();

                    System.Windows.Forms.MessageBox.Show(m_strErrorString);

                    m_connDB = null;
                }
            }

            m_bOpen = bRet;
            return bRet;

        }

        public void Close()
        {
            if (m_connDB != null)
            {
                if (m_connDB.State == ConnectionState.Open)
                {
                    m_connDB.Close();
                }
            }

            m_bOpen = false;
        }

        public bool IsOpen()
        {
            return m_bOpen;
        }

    

        public virtual bool CreateTable(string strTable)
        {
  
            return true;
        }

        public DataSet GetDataSet(string strQuery)
        {
            if (m_bOpen == false) return null;

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataSet ds = new DataSet();

            try
            {
                adapter.SelectCommand = new MySqlCommand(strQuery, m_connDB);
                adapter.Fill(ds);
            }
            catch (MySqlException ex)
            {
                m_strErrorString = ex.ToString();
                ds = null;
            }

            adapter.Dispose();

            return ds;
        }

        public string ExcuteQuery(string strQuery, DataGridView dataGridView = null)
        {
            if (m_strConnectingString == null || m_strConnectingString == "")
            {
                return null;
            }

            if (m_bOpen == false) return null;

            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataSet ds = new DataSet();
            string strResult = "";

            try
            {
                adapter.SelectCommand = new MySqlCommand(strQuery, m_connDB);
                adapter.Fill(ds);
                adapter.Update(ds);
            }
            catch (MySqlException ex)
            {
                m_strErrorString = ex.ToString();
                ds = null;
            }

            if (dataGridView != null)
            {
                dataGridView.DataSource = ds.Tables[0].DefaultView;     // DS.Tables["Torque"].DefaultView;
            }


            DataTableReader rdr = ds.CreateDataReader();

            while (rdr.Read())
            {
                int nCount = rdr.FieldCount;

                for (int i = 0; i < nCount; i++)
                {
                    strResult += rdr[i].ToString() + ",";
                }
            }

            rdr.Close();

            adapter.Dispose();

            return strResult;


        }
    }
}
