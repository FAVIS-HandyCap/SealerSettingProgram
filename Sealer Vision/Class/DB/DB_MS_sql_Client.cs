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

namespace Favis_Basic_Form
{
    public partial class DB_MS_sql_Client
    {


        // Sql 연결정보(서버:127.0.0.1, 포트:3535, 아이디:sa, 비밀번호 : password, db : member)
        //private static string connectionString = "server = 10.24.201.5,1433; uid = visionuser; pwd = PasswOrd; Database=VISION;";

        //private static string connectionString = "server = 10.123.244.12,1433; uid = mrumobis; pwd = S)AR3Wr173; Database = MRUMESDB;";
        //private static string connectionString = "server = 10.40.86.31,1433; uid = vision; pwd = ehwavision/1231;";
        //private static string connectionString = "server = DESKTOP-30KFQSK\\SQLEXPRESS; Integrated security=SSPI; Database = EHWAMODULE;";
        private static string connectionString = "server = 10.124.234.23,1433; uid = js2vison; pwd = js2vison#1; Database = EAILIB;"; //Js2MESDBv2

        private cls_Log lo_Logger = new cls_Log();
        // Sql 새연결정보 생성

        SqlConnection sqlConn = new SqlConnection();
        SqlCommand sqlCommand = new SqlCommand();

        //서열 도착 정보
        public string mn_OrderDate; //날짜정보
        public string mn_orderSeq;  //서영 도착 시퀀스
        public string mstr_BodyNo; // 바디 넘버 
        public string mstr_CarDate;
        // 서열 데이터
        public string mn_DataSeq; //서열 데이터 시퀀스
        public string mn_kiaDate; //
        public string mstr_BodyNoData; //
        public string mstr_DriveType;// 드라이브 타입
        public string mstr_219option; //219옵션
        public string Compare_BodyNo;
        public int mn_CommFalseResult = 0;
        public string mstr_EvaPipe;
        public string mstr_Cartype;




        //public string SQLRought;


        public void Seq_BodyNO_Select()
        {
            SqlConnection Conn = new SqlConnection(connectionString);
            SqlDataReader dr;

            try
            {


                Conn.Open();

                //cls_FormMainProvider.frmMainLoad.lb_Output3.BackColor = Color.Gray;
                //cls_FormMainProvider.frmMainLoad.lbl_ErrMsg.Visible = false;
                //SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM EHWAMODULE.dbo.Tracking where linecode = 'C21' and progresscode = '25' Order By OrderDate DESC", Conn);// 이화 25번공정 2라인 비전 검사 도착 신호 검색 쿼리문 

                // 20191229 kgd modify
                // 70 공정 스키드 도착시 이 쿼리문으로 바디 넘버 가져와야 됨
                //SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM SHMODULE.dbo.tracking where linecode = 'CP1' and progresscode = '70' Order By OrderDate DESC", Conn);// 안양 70번공정  1라인 비전 검사 도착 신호 검색 쿼리문 

                // 임시 test
                //SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM SHMODULE.dbo.tracking", Conn);// 25번공정 2라인 비전 검사 도착 신호 검색 쿼리문

                //SqlCommand cmd = new SqlCommand("EXEC [MRUVision].[dbo].[Vision_WorkCd]", Conn);

                //cmd.CommandType = System.Data.CommandType.StoredProcedure;

                lo_Logger = new cls_Log();
                lo_Logger.Display_Log(1, "---------------------AutoRun_Start---------------------");
                lo_Logger.Log(1, "---------------------AutoRun_Start---------------------");
                lo_Logger.Log(1, "MES Conect Check .  ");
                lo_Logger.Display_Log(1, "MES Conect Check");
                //dr = cmd.ExecuteReader(); // 도착 정보 Data Read
                //cmd.ExecuteNonQuery();
                //SqlDataAdapter Sda = new SqlDataAdapter("EXEC [MRUVision].[dbo].[Vision_WordCd]", Conn);

                //DataTable dt = new DataTable();

                //Sda.Fill(dt);

                //foreach(DataRow ds in dt.Rows)
                //{
                //    mn_DataSeq = ds[0].ToString(); //SEQ
                //    mstr_BodyNo = ds[1].ToString(); //BODY
                //    mstr_Cartype = ds[2].ToString(); //CARCODE
                //    mstr_EvaPipe = ds[3].ToString(); //AC
                //}


                try
                {
                    cls_FormMainProvider.frmMainLoad.lb_Output3.BackColor = Color.Gray;
                    cls_FormMainProvider.frmMainLoad.lbl_ErrMsg.Visible = false;

                    //SqlDataAdapter Sda = new SqlDataAdapter("EXEC [EAILIB].[dbo].[Vision_WorkCd]", Conn);
                    //SqlDataAdapter Sda = new SqlDataAdapter("EXEC [Js2MESDBv2].dbo.[tVision]", Conn); //[COCKPIT_VISION_STS]  WHERE PointCode = 'C290' 
                    //SqlDataAdapter Sda = new SqlDataAdapter("EXEC [EAILIB].dbo.[tVision]", Conn);

                    SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM EAILIB.dbo.mPoint WHERE PointCode = 'C290'", Conn);

                    //SqlCommand cmd = new SqlCommand("EXEC [Js2MESDBv2].dbo.[mPoint]", Conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        foreach (DataRow ds in dt.Rows)
                        {
                            mn_DataSeq = Left(ds[7].ToString(), 19); //SEQ
                            mn_DataSeq = Right(mn_DataSeq, 4); //SEQ

                            mstr_BodyNo = Right(ds[7].ToString(), 15); //BODY
                            mstr_BodyNo = Left(mstr_BodyNo, 10); //BODY

                            mstr_Cartype = Right(ds[7].ToString(), 15); //CARCODE
                            mstr_Cartype = Left(mstr_Cartype, 2); //CARCODE

                            //mstr_EvaPipe = ds[3].ToString(); //AC

                            //mstr_DriveType = Left(ds[11].ToString(),72); //71
                            //mstr_DriveType = Right(mstr_DriveType, 1);

                            mstr_CarDate = Left(ds[7].ToString(), 14);

                            mstr_DriveType = Left(ds[11].ToString(), 3); //71
                            mstr_DriveType = Right(mstr_DriveType, 1);

                        }

                        //mn_DataSeq = reader.GetString(7);   //SEQ
                        //mstr_BodyNo = reader.GetString(10);  //BODY
                        //mstr_Cartype = reader.GetString(2);  //CARCODE
                        //mstr_EvaPipe = reader.GetString(3);  //AC
                        //mstr_DriveType = reader.GetString(4); 

                    }

                    //SqlDataAdapter Sda = new SqlDataAdapter("SELECT TOP 1 * FROM [EAILIB].dbo.Tracking", Conn); //  //WHERE PointCode = C290", Conn);
                    //SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM SHMODULE.dbo.tracking", Conn);

                    //DataTable dt = new DataTable();

                    //Sda.Fill(dt);


                    //Test 20230502 Seq/BodyNo/CarType/EvaPipe/DriveType


                    //while (dr.Read())
                    //{

                    //    mn_DataSeq = dr.GetString(0); //SEQ
                    //    mstr_BodyNo = dr.GetString(1); //BODY
                    //    mstr_Cartype = dr.GetString(2); //CARCODE
                    //    mstr_EvaPipe = dr.GetString(3); //AC
                    //    //mstr_DriveType = dr.GetString(4); //DRIVE



                    //}

                    //mstr_DriveType = "L"; // 러시아는 RH 사양 없음
                    mstr_BodyNoData = mstr_BodyNo;
                    //dr.Close();
                    lo_Logger.Log(1, "Body No" + mstr_BodyNo + " Seq No" + mn_orderSeq);
                    lo_Logger.Display_Log(1, "Body No" + mstr_BodyNo + " Seq No" + mn_orderSeq);


                    //SqlDataReader dr1;
                    ////SqlCommand cmd1 = new SqlCommand("select top 1 * from dbo.TPbsout1 WHERE BodyNo ='" + mstr_BodyNo + "'", Conn);// 서열 데이터 검색
                    //SqlCommand cmd1 = new SqlCommand("select TOP 1 * from SHMODULE.dbo.HPbsout WHERE BodyNo ='" + mstr_BodyNo + "'", Conn);// 서열 데이터 검색
                    //dr1 = cmd1.ExecuteReader(); // 도착 정보 Data Read
                    //while (dr1.Read())
                    //{
                    //    mn_DataSeq = dr1.GetString(0); 
                    //    mstr_BodyNoData = dr1.GetString(1);

                    //    mstr_EvaPipe = dr1.GetString(3);
                    //    mstr_DriveType = dr1.GetString(4);
                    //    mstr_219option = dr1.GetString(12);
                    //}

                    //dr1.Close();

                    Conn.Close();

                    //*********************************20200907*****************************************
                    if (Compare_BodyNo == mstr_BodyNo) // 바디 넘버가 같은 값을 가질시 DB 재검색
                    {
                        mn_CommFalseResult = mn_CommFalseResult + 1;

                        if (mn_CommFalseResult > 10)
                        {
                            return;
                        }
                        lo_Logger.Log(1, "DB 재검색(10) 진행" + mn_CommFalseResult);
                        lo_Logger.Display_Log(1, "DB 재검색(10) 진행" + mn_CommFalseResult);
                        Seq_BodyNO_Select();

                    }

                    //***************************************************************************
                }
                catch (Exception e)
                {
                    //*********************************20200907*****************************************
                    if (mn_CommFalseResult > 10)
                    {
                        return;
                    }

                    mn_CommFalseResult = mn_CommFalseResult + 1;
                    lo_Logger = new cls_Log();
                    lo_Logger.Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Data Error.");
                    lo_Logger.Display_Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Data Error");
                    cls_FormMainProvider.frmMainLoad.lbl_ErrMsg.Text = "MES Data Error";
                    cls_FormMainProvider.frmMainLoad.lbl_ErrMsg.Visible = true;
                    cls_FormMainProvider.frmMainLoad.lb_Output3.BackColor = Color.Red;
                    Seq_BodyNO_Select();
                    //*********************************20200907*****************************************
                }

                //while (Compare_BodyNo == mstr_BodyNo || mstr_BodyNo != null)
                //{
                //    //mn_CommFalseResult = 0;
                //    mn_CommFalseResult = mn_CommFalseResult + 1;

                //    if (mn_CommFalseResult > 5) break;

                //    else

                //    {
                //        lo_Logger.Log(1, "DB 재검색 진행" + mn_CommFalseResult);
                //        lo_Logger.Display_Log(1, "DB 재검색 진행" + mn_CommFalseResult);
                //        Seq_BodyNO_Select();
                //    }

                //}

            }
            catch (Exception e)
            {

                //MessageBox.Show(e.Message);
                if (mn_CommFalseResult > 10)
                {
                    return;
                }

                mn_CommFalseResult = mn_CommFalseResult + 1;
                lo_Logger = new cls_Log();
                lo_Logger.Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Communication Error.!!");
                lo_Logger.Display_Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Communication Error.!!");
                lo_Logger.Display_Log(1, "<cls_VisionSetting.Auto_Inspection>" + e);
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

            try
            {
                cls_FormMainProvider.frmMainLoad.lb_Output3.BackColor = Color.Gray;
                up_cmd.Connection = Conn;

                //up_cmd.CommandText = "Insert into VISION.dbo.TVision2 (BodyNo,Commitno,DriveType,SDateTime,OrderDate,Result,DistX1,DistY1,DistX2,DistY2,DistX3,DistY3,DistX4,DistY4,DistX5" +
                //    ",DistY5,DistX6,DistY6,DistX7,DistY7,DistX8,DistxY8,Dist9) values (@BodyNo,@Commitno,@DriveType,@SDateTime,@OrderDate,@Result" +
                //    ",@DistX1,@DistY1,@DistX2,@DistY2,@DistX3,@DistY3,@DistX4,@DistY4,@DistX5,@DistY5,@DistX6,@DistY6,@DistX7,@DistY7,@DistX8,@DistxY8,@Dist9)";

                up_cmd.CommandText = "Insert into [EAILIB].[dbo].[COCKPIT_VISION_STS](BARCODE,SAVEDATE,RESULT,VAL_X01,VAL_Y01,VAL_X02,VAL_Y02,VAL_X03,VAL_Y03," +
                    "VAL_X04,VAL_Y04,VAL_X05,VAL_Y05,VAL_X06,VAL_Y06,VAL_X07,VAL_Y07,VAL_X08,VAL_Y08,VAL_X09,VAL_Y09,VAL_X10,VAL_Y10,VAL_X11,VAL_Y11,VAL_X12,VAL_Y12," +
                    "VAL_X13,VAL_Y13,VAL_X14,VAL_Y14,VAL_X15,VAL_Y15 ,VAL_X03_1,VAL_Y03_1) values (@BARCODE,@SAVEDATE,@RESULT," +
                    "@VAL_X01,@VAL_Y01,@VAL_X02,@VAL_Y02,@VAL_X03,@VAL_Y03,@VAL_X04,@VAL_Y04,@VAL_X05,@VAL_Y05,@VAL_X06,@VAL_Y06,@VAL_X07,@VAL_Y07,@VAL_X08,@VAL_Y08," +
                    "@VAL_X09,@VAL_Y09,@VAL_X10,@VAL_Y10,@VAL_X11,@VAL_Y11,@VAL_X12,@VAL_Y12,@VAL_X13,@VAL_Y13,@VAL_X14,@VAL_Y14,@VAL_X15,@VAL_Y15,@VAL_X03_1,@VAL_Y03_1)";



                //if(cls_FormMainProvider.frmMainLoad.tSB_AutoRun.Checked == false)
                //{
                mstr_BodyNoData = mstr_CarDate + " " + mn_DataSeq + " " + mstr_BodyNoData; //'Global_Variables.frm_BodyNum_write.Car_BodyNoData;
                mn_DataSeq = Global_Variables.frm_BodyNum_write.Car_DataSeq;
                mstr_DriveType = Global_Variables.frm_BodyNum_write.Car_DriveType;
                //}


                //String a = DateTime.Now.ToString("yyyyMMddHHmmss");
                //up_cmd.Parameters.AddWithValue("@Seq", mn_DataSeq);
                up_cmd.Parameters.AddWithValue("@BARCODE", mstr_BodyNoData);
                up_cmd.Parameters.AddWithValue("@SAVEDATE", DateTime.Now.ToString("yyyyMMddHHmmss"));
                //up_cmd.Parameters.AddWithValue("@Carcd", mstr_Cartype);

                //up_cmd.Parameters.AddWithValue("@HVAC", mstr_EvaPipe);
                if (Global_Variables.mo_VisionSetting.lb_tempTotalResult == true)
                {
                    up_cmd.Parameters.AddWithValue("@Result", "OK");
                }
                else
                {
                    up_cmd.Parameters.AddWithValue("@Result", "NG");
                }

                //for(int i = 0; i < 25; i++)
                //{
                //if (cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0)
                //    cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] = 00.00;
                //}

                up_cmd.Parameters.AddWithValue("@VAL_X01", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[0]);
                up_cmd.Parameters.AddWithValue("@VAL_Y01", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[0]);
                up_cmd.Parameters.AddWithValue("@VAL_X02", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[1]);
                up_cmd.Parameters.AddWithValue("@VAL_Y02", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[1]);
                up_cmd.Parameters.AddWithValue("@VAL_X03", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[2]); // + "/" + cls_FormMainProvider.frmMainLoad.str_write_DBdataX[2 + (Global_Variables.mn_ScreenLayout_W * Global_Variables.mn_ScreenLayout_H)]);
                up_cmd.Parameters.AddWithValue("@VAL_Y03", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[2]);// + "/" + cls_FormMainProvider.frmMainLoad.str_write_DBdataY[2 + (Global_Variables.mn_ScreenLayout_W * Global_Variables.mn_ScreenLayout_H)]);
                up_cmd.Parameters.AddWithValue("@VAL_X04", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[3]);
                up_cmd.Parameters.AddWithValue("@VAL_Y04", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[3]);
                up_cmd.Parameters.AddWithValue("@VAL_X05", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[4]);
                up_cmd.Parameters.AddWithValue("@VAL_Y05", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[4]);
                up_cmd.Parameters.AddWithValue("@VAL_X06", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[5]);
                up_cmd.Parameters.AddWithValue("@VAL_Y06", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[5]);
                up_cmd.Parameters.AddWithValue("@VAL_X07", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[6]);
                up_cmd.Parameters.AddWithValue("@VAL_Y07", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[6]);
                up_cmd.Parameters.AddWithValue("@VAL_X08", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[7]);
                up_cmd.Parameters.AddWithValue("@VAL_Y08", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[7]);
                up_cmd.Parameters.AddWithValue("@VAL_X09", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[8]);
                up_cmd.Parameters.AddWithValue("@VAL_Y09", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[8]);
                up_cmd.Parameters.AddWithValue("@VAL_X10", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[9]);
                up_cmd.Parameters.AddWithValue("@VAL_Y10", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[9]);
                up_cmd.Parameters.AddWithValue("@VAL_X11", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[10]);
                up_cmd.Parameters.AddWithValue("@VAL_Y11", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[10]);
                up_cmd.Parameters.AddWithValue("@VAL_X12", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[11]);
                up_cmd.Parameters.AddWithValue("@VAL_Y12", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[11]);
                up_cmd.Parameters.AddWithValue("@VAL_X13", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[12]);
                up_cmd.Parameters.AddWithValue("@VAL_Y13", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[12]);
                up_cmd.Parameters.AddWithValue("@VAL_X14", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[13]);
                up_cmd.Parameters.AddWithValue("@VAL_Y14", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[13]);
                up_cmd.Parameters.AddWithValue("@VAL_X15", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[14]);
                up_cmd.Parameters.AddWithValue("@VAL_Y15", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[14]);
                up_cmd.Parameters.AddWithValue("@VAL_X03_1", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[15]);
                up_cmd.Parameters.AddWithValue("@VAL_Y03_1", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[15]);

                //up_cmd.Parameters.AddWithValue("@DistX7", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[6]);
                //up_cmd.Parameters.AddWithValue("@DistY7", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[6]);
                //up_cmd.Parameters.AddWithValue("@DistX8", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[7]);
                //up_cmd.Parameters.AddWithValue("@DistxY8", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[7]);
                //up_cmd.Parameters.AddWithValue("@Dist9", cls_FormMainProvider.frmMainLoad.str_write_Angle[0]);


                cls_FormMainProvider.frmMainLoad.lbl_ErrMsg.Visible = false;

                Conn.Open();
                up_cmd.ExecuteNonQuery();
                Conn.Close();

            }
            catch (Exception e)
            {
                //MessageBox.Show(e.Message);
                lo_Logger = new cls_Log();
                lo_Logger.Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Insert Fail");
                lo_Logger.Display_Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Insert Fail");

                Global_Variables.mo_VisionSetting.lb_ResetTrg = true;
                cls_FormMainProvider.frmMainLoad.lb_Output3.BackColor = Color.Red;
            }
        }

        public void DB_Update()
        {
            SqlConnection Conn = new SqlConnection(connectionString);
            SqlCommand up_cmd = new SqlCommand();

            try
            {
                up_cmd.Connection = Conn;

                //up_cmd.CommandText = "Insert into [MRUVision].[dbo].[RESULT_FAVIS](WorkDate,Seq,BodyNo,Carcd,HVAC,Result,CAM1_X,CAM1_Y,CAM2_X,CAM2_Y,CAM3_X,CAM3_Y,CAM4_X,CAM4_Y,CAM5_X,CAM5_Y,CAM6_X,CAM6_Y)" +
                //       "values (@WorkDate,@Seq,@BodyNo,@Carcd,@HVAC,@Result,@CAM1_X,@CAM1_Y,@CAM2_X,@CAM2_Y,@CAM3_X,@CAM3_Y,@CAM4_X,@CAM4_Y,@CAM5_X,@CAM5_Y,@CAM6_X,@CAM6_Y)";


                up_cmd.CommandText = "UPDATE [EAILIB].[dbo].[COCKPIT_VISION_STS] Set BARCODE = @BARCODE, SAVEDATE = @SAVEDATE, RESULT = @RESULT" +
                    ",CAM1_X = @CAM1_X,CAM1_Y = @CAM1_Y,CAM2_X = @CAM2_X,CAM2_Y = @CAM2_Y, CAM3_X = @CAM3_X,CAM3_Y = @CAM3_Y,CAM4_X = @CAM4_X,CAM4_Y = @CAM4_Y" +
                    ",CAM5_X = @CAM5_X,CAM5_Y = @CAM5_Y,CAM6_X = @CAM6_X,CAM6_Y = @CAM6_Y, CAM6_X = @CAM6_X,CAM6_Y = @CAM6_Y" +
                    ",CAM7_X = @CAM7_X,CAM7_Y = @CAM7_Y,CAM8_X = @CAM8_X,CAM8_Y = @CAM8_Y, CAM9_X = @CAM9_X,CAM9_Y = @CAM9_Y" +
                    ",CAM10_X = @CAM10_X,CAM10_Y = @CAM10_Y,CAM11_X = @CAM11_X,CAM11_Y = @CAM11_Y, CAM12_X = @CAM12_X,CAM12_Y = @CAM12_Y" +
                    ",CAM13_X = @CAM13_X,CAM13_Y = @CAM13_Y,CAM14_X = @CAM14_X,CAM14_Y = @CAM14_Y, CAM15_X = @CAM15_X,CAM15_Y = @CAM15_Y" +
                    " Where BARCODE = @BARCODE";


                up_cmd.Parameters.AddWithValue("@BARCODE", DateTime.Now.ToString());

                if (cls_FormMainProvider.frmMainLoad.tSB_AutoRun.Checked == false)
                {
                    mstr_BodyNoData = Global_Variables.frm_BodyNum_write.Car_BodyNoData;
                    mn_DataSeq = Global_Variables.frm_BodyNum_write.Car_DataSeq;
                    mstr_DriveType = Global_Variables.frm_BodyNum_write.Car_DriveType;
                }
                up_cmd.Parameters.AddWithValue("@Seq", mn_DataSeq);
                up_cmd.Parameters.AddWithValue("@BodyNo", mstr_BodyNoData);
                up_cmd.Parameters.AddWithValue("@Carcd", mstr_Cartype);

                up_cmd.Parameters.AddWithValue("@HVAC", mstr_EvaPipe);
                if (Global_Variables.mo_VisionSetting.lb_tempTotalResult == true)
                {
                    up_cmd.Parameters.AddWithValue("@Result", "OK");
                }
                else
                {
                    up_cmd.Parameters.AddWithValue("@Result", "NG");
                }

                for (int i = 0; i < 25; i++)
                {
                    if (cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0 || cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0 || cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0 || cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] == 0)

                    {
                        cls_FormMainProvider.frmMainLoad.str_write_DBdataX[i] = 0;
                    }

                }
                up_cmd.Parameters.AddWithValue("@CAM1_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[0]);
                up_cmd.Parameters.AddWithValue("@CAM1_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[0]);
                up_cmd.Parameters.AddWithValue("@CAM2_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[1]);
                up_cmd.Parameters.AddWithValue("@CAM2_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[1]);
                up_cmd.Parameters.AddWithValue("@CAM3_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[2] + "/" + cls_FormMainProvider.frmMainLoad.str_write_DBdataX[2 + (Global_Variables.mn_ScreenLayout_W * Global_Variables.mn_ScreenLayout_H)]);
                up_cmd.Parameters.AddWithValue("@CAM3_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[2] + "/" + cls_FormMainProvider.frmMainLoad.str_write_DBdataY[2 + (Global_Variables.mn_ScreenLayout_W * Global_Variables.mn_ScreenLayout_H)]);
                up_cmd.Parameters.AddWithValue("@CAM4_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[3]);
                up_cmd.Parameters.AddWithValue("@CAM4_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[3]);
                up_cmd.Parameters.AddWithValue("@CAM5_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[4]);
                up_cmd.Parameters.AddWithValue("@CAM5_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[4]);
                up_cmd.Parameters.AddWithValue("@CAM6_X", cls_FormMainProvider.frmMainLoad.str_write_DBdataX[5]);
                up_cmd.Parameters.AddWithValue("@CAM6_Y", cls_FormMainProvider.frmMainLoad.str_write_DBdataY[5]);


                Conn.Open();
                up_cmd.ExecuteNonQuery();
                Conn.Close();
            }
            catch (Exception es)
            {
                //MessageBox.Show(es.Message);
                lo_Logger = new cls_Log();
                lo_Logger.Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Update Fail");
                lo_Logger.Display_Log(1, "<cls_VisionSetting.Auto_Inspection>, MES Update Fail");


                Global_Variables.mo_VisionSetting.lb_ResetTrg = true;
                cls_FormMainProvider.frmMainLoad.lb_Output3.BackColor = Color.Red;
            }
        }
    }
}