using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAVIS
{
    public class CGlobal
    {
        
        
        public struct ST_OPTION
        {
            public string strRead_IP;
            public int nRead_Port;
            public int nRead_DBNum;

            public string strWrite_IP;
            public int nWrite_Port;
            public int nWrite_DBNum;
        };

        


        public static string[] nReadBit = new string[16];


        public struct ST_READ_COMM_DATA_ADD
        {

            public int nReset;
            public int nMove;
            public int nTrigger;
            public int nComplete;
            public int nNumOfSection;
            public int nStart;
            public int nPass;


            public int nModelNum;
            public string strSeqNumber;
            public string strBodyNumber;

            public int nReadOneByte;



        };



        public struct ST_WRITE_COMM_DATA
        {
            public bool bVisionReady;
            public bool bOK;
            public bool bNG;
            public bool bInit;
            public bool bHeartbit;
        };

        public static ST_OPTION m_stOption = new ST_OPTION();
        
        //public static ST_READ_COMM_DATA m_stReadData = new ST_READ_COMM_DATA();
        public static ST_WRITE_COMM_DATA m_stWriteData = new ST_WRITE_COMM_DATA();

        public static ST_READ_COMM_DATA_ADD m_stReadDataAdd = new ST_READ_COMM_DATA_ADD();

        // 2023.10.09  long ========================================
        public static bool m_AutoRun;
        public static bool m_SettingFormRun =false;
        public static bool m_SettingFormWidthCalibration = false;
        // 2023.10.09  long ========================================

        // 2023.10.10  long ========================================
        //public static bool m_TotalOkNg = false;
        public static string m_strTotalOkNg;
        public static string m_DeviceOkNg;
        public static CLog m_GlobalLog = new CLog();
        public static string m_YearDateTime;
        public static string strProcessCode;

        public static string m_strDeviceId;
        public static string strInspectionYearDateTime;
        public static string m_strDataType;
        public static int m_intDataSize;
        public static string m_strCreateUser;
        public static string m_strFlag;
        // 2023.10.10  long ========================================


    }
}
