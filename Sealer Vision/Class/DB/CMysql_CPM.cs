using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using MySql.Data.MySqlClient;   // MySql Connector 설치 필요

namespace FAVIS
{
    class CMysql_CPM : CMySql
    {
        public bool CreateTable(string strTable, string strFields)
        {
            bool bRet = false;
            string strQuery;

            if (IsOpen() == false) return bRet;

            MySqlCommand cmd = new MySqlCommand();

            try
            {
                
                cmd.Connection = m_connDB;

                strQuery = "CREATE TABLE IF NOT EXISTS " + strTable + strFields ;

                cmd.CommandText = strQuery;
                cmd.ExecuteNonQuery();

                bRet = true;
            }
            catch (MySqlException ex)
            {
                m_strErrorString = ex.ToString();
                bRet = false;
            }

            cmd.Dispose();

            return bRet;
        }


        public bool InsertData(string Table, object[] obj, int num)
        {
            bool bRet = false;

            if (IsOpen() == false) return bRet;

            string strHeader = "INSERT INTO " + Table + " VALUES(";
            string strTail = ")";

            string strQuery = strHeader;

            for (int i = 0; i < num; i++)
            {
                if (i != num - 1)
                {
                    strQuery += "'" + obj[i] + "', ";
                }
                else
                {
                    strQuery += "'" + obj[i] + "'";
                }
            }

            strQuery += strTail;

            MySqlCommand cmd = new MySqlCommand();
            try
            {
                if (m_connDB.State != System.Data.ConnectionState.Open)
                {
                    if (Open() == false)
                    {
                        return false;
                    }
                }

                cmd.Connection = m_connDB;
                cmd.CommandText = strQuery;
                cmd.ExecuteNonQuery();
                bRet = true;
            }
            catch (MySqlException ex)
            {
                m_strErrorString = ex.ToString();
                bRet = false;
            }

            cmd.Dispose();
            return bRet;
        }

        public bool DeleteData(string strTable, string strTime)
        {
            bool bRet = false;
            string strQuery;

            if (IsOpen() == false) return bRet;

            MySqlCommand cmd = new MySqlCommand();

            try
            {
                strQuery = "DELETE FROM " + strTable + " WHERE inspect_Time < '" + strTime + "'";
                cmd.Connection = m_connDB;
                cmd.CommandText = strQuery;
                cmd.ExecuteNonQuery();

                bRet = true;
            }
            catch (MySqlException ex)
            {
                m_strErrorString = ex.ToString();
                bRet = false;
            }

            cmd.Dispose();

            return bRet;
        }





    }
}
