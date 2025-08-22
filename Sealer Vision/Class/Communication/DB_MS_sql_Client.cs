using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using System.Security.Cryptography;

namespace FAVIS
{
    public partial class DB_MS_sql_Client
    {


        public string m_YearDateTime;

        public string m_MesYearDateTime;
        public string m_MesTime;

        public string strCarType;
        public string strDataResult;

        public string strSequence;
        public int intSequence;
        public string strBodyNumber;

        public int tmpindex1;
        public int tmpindex2;





        // Sql 연결정보(서버:127.0.0.1, 포트:3535, 아이디:sa, 비밀번호 : password, db : member)
        //private static string connectionString = "server = 10.24.201.5,1433; uid = visionuser; pwd = PasswOrd; Database=VISION;";

        //private static string connectionString = "server = 10.123.244.12,1433; uid = mrumobis; pwd = S)AR3Wr173; Database = MRUMESDB;";
        //private static string connectionString = "server = 10.40.86.31,1433; uid = vision; pwd = ehwavision/1231;";
        //private static string connectionString = "server = DESKTOP-30KFQSK\\SQLEXPRESS; Integrated security=SSPI; Database = EHWAMODULE;";
        private static string connectionString = "server = DESKTOP-0ELK0E6; uid = sa; pwd = 1234; Database = GMES;";




        public void MsSqlDbOpen()
        {


            SqlConnection Conn = new SqlConnection(connectionString);
            


            try
            {

                m_YearDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");

                Conn.Open();
                Conn.Close();


                try
                {
                    CGlobal.m_GlobalLog.Write(m_YearDateTime  + " " + "Db Open Success");
                    Program.MainForm.PrintLog(m_YearDateTime  + " " + "Db Open Success");
                }
                catch (Exception e)
                {
                    CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Open Fail");
                    Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Open Fail");
                }


            }
            catch (Exception e)
            {
                //{"A network-related or instance-specific error occurred while establishing a connection to SQL Server. The server was not found or was not accessible. Verify that the instance name is correct and that SQL Server is configured to allow remote connections. (provider: TCP Provider, error: 0 - The remote computer refused the network connection.)"}
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Open Fail");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Open Fail");
            }
        }

       
        public string Left(string str, int Length)
        {
            if (str.Length < Length)
                Length = str.Length;

            return str.Substring(0, Length);
        }

        public string Right(string str, int Length)
        {
            if (str.Length < Length)
                Length = str.Length;

            return str.Substring(str.Length - Length, Length);
        }




        public void DB_Insert()
        {
            SqlConnection Conn = new SqlConnection(connectionString);
            SqlCommand up_cmd = new SqlCommand();

            up_cmd.Connection = Conn;

            try
            {
                up_cmd.CommandText = "Insert into [GMES].[dbo].[MES_IF_DATA](DEV_ID,SEND_DATE,SEND_SERIAL,DATA_SIZE,DATA_TYPE,RESULT_DATA,CREATE_TIME,CREATE_USER,FLAG) values(@DEV_ID,@SEND_DATE,@SEND_SERIAL,@DATA_SIZE,@DATA_TYPE,@RESULT_DATA,@CREATE_TIME,@CREATE_USER,@FLAG)";

                m_MesYearDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");
                m_MesTime = DateTime.Now.ToString("HHmmss");

                // Car Type
                if(CGlobal.m_stReadDataAdd.nModelNum > 0)
                {
                    strCarType = Program.MainForm.m_Model[CGlobal.m_stReadDataAdd.nModelNum - 1].m_strName;
                }
                else
                {
                    strCarType = "0000";
                }

                // ProcessCode
                CGlobal.strProcessCode = "GS"; //Glass SUB
                CGlobal.m_strDataType = "QR";
                CGlobal.m_strCreateUser = "FAVIS";
                CGlobal.m_strFlag = "I";

                // Sequence
                strSequence = CGlobal.m_stReadDataAdd.strSeqNumber;
                if (strSequence == null || strSequence == "")
                {
                    strSequence = "1234";
                }

                // BodyNumber
                strBodyNumber = CGlobal.m_stReadDataAdd.strBodyNumber;
                if (strBodyNumber == null || strBodyNumber == "" )
                {
                    strBodyNumber = DateTime.Now.ToString("MMddHHmmss");
                }

                // Sequence
                tmpindex1 = strSequence.IndexOf("\0");
                // Sequence
                if (tmpindex1 == 0) // 찾으면
                {
                    strSequence = "1234";
                }
                if (tmpindex1 == 1) // 찾으면
                {
                    strSequence = "1234";
                }
                if (tmpindex1 > 0) // 찾으면
                {
                    strSequence = strSequence.Substring(0, tmpindex1 - 1);
                }
                
                //intSequence = Int32.Parse(strSequence);
                intSequence = Convert.ToInt16(strSequence);

                // BodyNumber
                tmpindex2 = strBodyNumber.IndexOf("\0"); //이게 안된네
                // BodyNumber
                if (tmpindex2 == 0) // 찾으면
                {
                    strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                }
                if (tmpindex2 == 1) // 찾으면
                {
                    strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");
                }
                if (tmpindex2 > 0) // 찾으면
                {
                    strBodyNumber = strBodyNumber.Substring(0, tmpindex2 - 1);
                }

                CGlobal.m_stReadDataAdd.strBodyNumber = DateTime.Now.ToString("yyyyMMddHHmmss");


                // Result 
                strDataResult = strCarType + ";" + strBodyNumber + ";" + CGlobal.strProcessCode + ";" + strSequence + ";" + m_MesYearDateTime + ";" + m_MesTime + ";" +
                    m_YearDateTime + ";" + CGlobal.m_strTotalOkNg + ";" + CGlobal.m_DeviceOkNg + ";" + Program.MainForm.m_nCountTotal_Today + ";" + Program.MainForm.m_nCountNg_Today;


                CGlobal.m_intDataSize = strDataResult.Length;
                //int seqdata = 1111;
                //up_cmd.CommandText = "Insert into [GMES].[dbo].[MES_IF_DATA](DEV_ID,SEND_DATE,SEND_SERIAL,DATA_SIZE,DATA_TYPE,RESULT_DATA,CREATE_TIME,CREATE_USER,FLAG) values(@DEV_ID,@SEND_DATE,@SEND_SERIAL,@DATA_SIZE,@DATA_TYPE,@RESULT_DATA,@CREATE_TIME,@CREATE_USER,@FLAG)";
                //intSequence = 1;

                up_cmd.Parameters.AddWithValue("@DEV_ID", CGlobal.m_strDeviceId);
                up_cmd.Parameters.AddWithValue("@SEND_DATE", m_MesYearDateTime);
                up_cmd.Parameters.AddWithValue("@SEND_SERIAL", intSequence);
                up_cmd.Parameters.AddWithValue("@DATA_SIZE", CGlobal.m_intDataSize);
                up_cmd.Parameters.AddWithValue("@DATA_TYPE", CGlobal.m_strDataType);
                up_cmd.Parameters.AddWithValue("@RESULT_DATA", strDataResult);     // "AB;H7F 251916;GS;2878;20231011135915;135915;20231011135813;P;P;129;0"
                up_cmd.Parameters.AddWithValue("@CREATE_TIME", m_MesYearDateTime);
                up_cmd.Parameters.AddWithValue("@CREATE_USER", CGlobal.m_strCreateUser);
                up_cmd.Parameters.AddWithValue("@FLAG", CGlobal.m_strFlag);

                Conn.Open();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Open Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Open Success ");

                up_cmd.ExecuteNonQuery();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Insert Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Insert Success ");

                Conn.Close();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Close Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Close Success ");

            }
            catch (Exception e)
            {
                Conn.Close();
                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Error Db Close Success ");
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Error Db Close Success ");
                //{"The variable name '@DEV_ID' has already been declared. Variable names must be unique within a query batch or stored procedure."}
                //{"The variable name '@DEV_ID' has already been declared. Variable names must be unique within a query batch or stored procedure.\r\nMust declare the scalar variable \"@FLAG\"."}
                //{"The variable name '@DEV_ID' has already been declared. Variable names must be unique within a query batch or stored procedure.\r\nMust declare the scalar variable \"@FLAG\"."}
                //{"Input string was not in a correct format."}
                //{"The variable name '@DEV_ID' has already been declared. Variable names must be unique within a query batch or stored procedure.\r\nMust declare the scalar variable \"@SEND_SERIAL\"."}
                //{"The variable name '@DEV_ID' has already been declared. Variable names must be unique within a query batch or stored procedure."}
                //{"ExecuteNonQuery requires an open and available Connection. The connection's current state is closed."}
                //{ "String or binary data would be truncated.\r\nThe statement has been terminated."}


                CGlobal.m_GlobalLog.Write(m_YearDateTime + " " + "Db Insert Fail " + e.ToString());
                Program.MainForm.PrintLog(m_YearDateTime + " " + "Db Insert Fail " + e.ToString());
            }
        }

        //public void DB_Update()
        //{
        //    SqlConnection Conn = new SqlConnection(connectionString);
        //    SqlCommand up_cmd = new SqlCommand();

        //    try
        //    {
        //        up_cmd.Connection = Conn;

        //        //up_cmd.CommandText = "Insert into [MRUVision].[dbo].[RESULT_FAVIS](WorkDate,Seq,BodyNo,Carcd,HVAC,Result,CAM1_X,CAM1_Y,CAM2_X,CAM2_Y,CAM3_X,CAM3_Y,CAM4_X,CAM4_Y,CAM5_X,CAM5_Y,CAM6_X,CAM6_Y)" +
        //        //       "values (@WorkDate,@Seq,@BodyNo,@Carcd,@HVAC,@Result,@CAM1_X,@CAM1_Y,@CAM2_X,@CAM2_Y,@CAM3_X,@CAM3_Y,@CAM4_X,@CAM4_Y,@CAM5_X,@CAM5_Y,@CAM6_X,@CAM6_Y)";


        //        up_cmd.CommandText = "UPDATE [EAILIB].[dbo].[COCKPIT_VISION_STS] Set BARCODE = @BARCODE, SAVEDATE = @SAVEDATE, RESULT = @RESULT" +
        //            ",CAM1_X = @CAM1_X,CAM1_Y = @CAM1_Y,CAM2_X = @CAM2_X,CAM2_Y = @CAM2_Y, CAM3_X = @CAM3_X,CAM3_Y = @CAM3_Y,CAM4_X = @CAM4_X,CAM4_Y = @CAM4_Y" +
        //            ",CAM5_X = @CAM5_X,CAM5_Y = @CAM5_Y,CAM6_X = @CAM6_X,CAM6_Y = @CAM6_Y, CAM6_X = @CAM6_X,CAM6_Y = @CAM6_Y" +
        //            ",CAM7_X = @CAM7_X,CAM7_Y = @CAM7_Y,CAM8_X = @CAM8_X,CAM8_Y = @CAM8_Y, CAM9_X = @CAM9_X,CAM9_Y = @CAM9_Y" +
        //            ",CAM10_X = @CAM10_X,CAM10_Y = @CAM10_Y,CAM11_X = @CAM11_X,CAM11_Y = @CAM11_Y, CAM12_X = @CAM12_X,CAM12_Y = @CAM12_Y" +
        //            ",CAM13_X = @CAM13_X,CAM13_Y = @CAM13_Y,CAM14_X = @CAM14_X,CAM14_Y = @CAM14_Y, CAM15_X = @CAM15_X,CAM15_Y = @CAM15_Y" +
        //            " Where BARCODE = @BARCODE";


        //        up_cmd.Parameters.AddWithValue("@BARCODE", DateTime.Now.ToString());

        //        if (cls_FormMainProvider.frmMainLoad.tSB_AutoRun.Checked == false)
        //        {
        //            mstr_BodyNoData = Global_Variables.frm_BodyNum_write.Car_BodyNoData;
        //            mn_DataSeq = Global_Variables.frm_BodyNum_write.Car_DataSeq;
        //            mstr_DriveType = Global_Variables.frm_BodyNum_write.Car_DriveType;
        //        }
        //        up_cmd.Parameters.AddWithValue("@Seq", mn_DataSeq);
        //        up_cmd.Parameters.AddWithValue("@BodyNo", mstr_BodyNoData);
        //        up_cmd.Parameters.AddWithValue("@Carcd", mstr_Cartype);

        //        up_cmd.Parameters.AddWithValue("@HVAC", mstr_EvaPipe);
        //        if (Global_Variables.mo_VisionSetting.lb_tempTotalResult == true)
        //        {
        //            up_cmd.Parameters.AddWithValue("@Result", "OK");
        //        }
        //        else
        //        {
        //            up_cmd.Parameters.AddWithValue("@Result", "NG");
        //        }

        //        for (int i = 0; i < 25; i++)
        //        {
        //            if (cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0 || cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0 || cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0 || cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0)

        //            {
        //                cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] = 0;
        //            }

        //        }
        //        up_cmd.Parameters.AddWithValue("@CAM1_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[0]);
        //        up_cmd.Parameters.AddWithValue("@CAM1_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[0]);
        //        up_cmd.Parameters.AddWithValue("@CAM2_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[1]);
        //        up_cmd.Parameters.AddWithValue("@CAM2_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[1]);
        //        up_cmd.Parameters.AddWithValue("@CAM3_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[2] + "/" + cls_FormMainProvider.frmMainLoad.str_write_DBdataX[2 + (Global_Variables.mn_ScreenLayout_W * Global_Variables.mn_ScreenLayout_H)]);
        //        up_cmd.Parameters.AddWithValue("@CAM3_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[2] + "/" + cls_FormMainProvider.frmMainLoad.str_write_DBdataY[2 + (Global_Variables.mn_ScreenLayout_W * Global_Variables.mn_ScreenLayout_H)]);
        //        up_cmd.Parameters.AddWithValue("@CAM4_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[3]);
        //        up_cmd.Parameters.AddWithValue("@CAM4_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[3]);
        //        up_cmd.Parameters.AddWithValue("@CAM5_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[4]);
        //        up_cmd.Parameters.AddWithValue("@CAM5_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[4]);
        //        up_cmd.Parameters.AddWithValue("@CAM6_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[5]);
        //        up_cmd.Parameters.AddWithValue("@CAM6_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[5]);


        //        Conn.Open();
        //        up_cmd.ExecuteNonQuery();
        //        Conn.Close();
        //    }
        //    catch (Exception es)
        //    {
                
        //    }
        //}
    }
}