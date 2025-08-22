////////////////////////////////////////////////////////////////////////////////////////////////////
//	@author			김장호
//	@date			2015. 04.  
//
//	@Class			CxSmartRay
//
//	@Purpose		SmartRay 라이브러리 모듈화
//
//	@Usage			ex) <초기화>
//                      CxSmartRay m_xSmartRay;
//                      m_xSmartRay = new CxSmartRay();
//                      
//                      m_xSmartRay.Initialize();
//                      m_xSmartRay.Open();
//                     
//                      <Grab / Live>
//                      m_xSmartRay.Grab();
//                      m_xSmartRay.Live();
//
//                      <해제>
//                      m_xSmartRay.Close();
////////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

using SRAPI_CSharp;
using Cognex.VisionPro;
using System.Threading;

namespace FAVIS
{
    public class CxSmartRay :ICamera, IDisposable
    {
        public struct ST_IMAGE_DATA
        {
            public int nWidth;
            public int nHeight;
            public short[] wImage_Profile;
            public short[] wImage_Intensity;
        };

        SRAPI.StatusCB m_CB_Status = new SRAPI.StatusCB(CallBack_StatusHandle);
        SRAPI.CBFuncDefaultMode m_CB_Default = new SRAPI.CBFuncDefaultMode(CallBack_GrabFinish);

        private const int MAX_HEIGHT = 5000;
        private const int MAX_WIDTH = 1204;

        private static short[] m_wProfileData = new short[MAX_WIDTH * MAX_HEIGHT];
        private static short[] m_wIntensityData = new short[MAX_WIDTH * MAX_HEIGHT];

        private static short[] m_wProfileDatacp = new short[MAX_WIDTH * MAX_HEIGHT];
        private static short[] m_wIntensityDatacp = new short[MAX_WIDTH * MAX_HEIGHT];

        private static short[] m_wlltData = new short[MAX_WIDTH * MAX_HEIGHT];


        private static Queue<ST_IMAGE_DATA> m_Queue;

        private static int m_nWidth = 0;
        private static int m_nHeight = 0;

        private static bool m_bInput0 = false;
        private static bool m_bInput1 = false;
        private static bool m_bInput2 = false;
        private static bool m_bInput3 = false;

        private static int m_nAliveCount = 0;
        private static bool m_bAlive = false;

        private int m_nSensorId;

        private int m_nPacketSize = 0;
        private int m_nNumOfProfiles = 0;

        private bool m_bUseROI = false;
        private int m_nROI_StartX = 0;
        private int m_nROI_StartY = 0;
        private int m_nROI_Width = 0;
        private int m_nROI_Height = 0;

        private int m_nGain = 0;
        private int m_nDoubleExposure = 0;
        private int m_nExposureTime_First = 0;
        private int m_nExposureTime_Second = 0;

        public bool m_bInitialized = false;

        private string m_strRootPath = "";

        private CogImage16Grey m_CogImage = new CogImage16Grey();

        private CLog m_Log = new CLog();

        public CxSmartRay()
        {
            m_Queue = new Queue<ST_IMAGE_DATA>();

            m_nPacketSize = CONSTANT.SMRAY_PROFILE;
            m_nNumOfProfiles = CONSTANT.SMRAY_PROFILE;

            m_nDoubleExposure = 0;
            m_nExposureTime_First = 100;
            m_nExposureTime_Second = 100;
        }

        ~CxSmartRay()
        {
            Close();

            m_Queue.Clear();
        }

        public CAM_TYPE TypeOfCamera
        {
            get { return CAM_TYPE.SMARTLAY; }
        }


        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			Initialize() 
         *	@para		    없음
         *	@return			bool        : 처리 결과
         *	@description	초기화
        */
        public bool Initialize()
        {
            bool bResult = true;
            string Api_Version = "";

            try
            {
                int ret = SRAPI.getAPIVersion(ref Api_Version);
                if (ret != 0)
                    Debug.WriteLine("\rAPI Version Error. Errorcode: " + ret);
                else
                {
                    Debug.WriteLine("\rSmartRay API Ver :");
                    Debug.WriteLine(Api_Version);
                }

                ret = SRAPI.init(m_CB_Status);

                if (ret != 0)
                {
                    bResult = false;
                    Debug.WriteLine("\rSR_API_Init Error" + ret);
                }
                else
                {
                    m_bInitialized = true;
                    Debug.WriteLine("\rSR_API_Init Success");
                }

                ret = -100;

                ret = SRAPI.registerUserCB(SRAPI.Constants.SRCB_SENSORDEFAULTMODE, 0x8020, m_CB_Default);
                if (ret != 0)
                {
                    bResult = false;
                    Debug.WriteLine("\rRegister  Default Data Callback Error" + ret);
                }
                else
                {
                    Debug.WriteLine("\rRegistered: Default Data Callback");
                }



                Debug.WriteLine("\rSmartRay API Initialized");
            }
            catch (System.Exception ex)
            {
                bResult = false;
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			Open() 
         *	@para		    없음
         *	@return			bool        : 처리 결과
         *	@description	연결
        */
        public bool Open(int id)
        {
            bool bResult = true;
            string SensorName = "Sensor0";

            try
            {
                if (Initialize() == false)
                {
                    return false;
                }

                System.Threading.Thread.Sleep(500);

                m_nSensorId = SRAPI.connectSensor(SensorName, SRAPI.Constants.DEFAULT_IP_ADR, SRAPI.Constants.DEFAULT_PORT_NUM);

                int timeout = 100;
                while (timeout > 0)
                {
                    System.Windows.Forms.Application.DoEvents();
                    System.Threading.Thread.Sleep(100);

                    if (Connected == true)
                    {
                        break;
                    }

                    timeout--;
                }

                if (timeout <= 0)
                {
                    Debug.WriteLine("\rSensor Not Connected: Instance: " + m_nSensorId);
                    return false;
                }

                if (m_nSensorId >= 0)
                {
                    Debug.WriteLine("\rSensor Connection Requested: Instance: " + m_nSensorId);
                    Debug.WriteLine("\rSee the console window for connection status ");
                    Debug.WriteLine("\rIf the Sensor is Alive, Click Configure to configure the Sensor");

                    // 2018.04.27 kgd add
                    // 박이사님 요청으로 Calibration File Load 주석처리
                    //LoadLutFile(System.Windows.Forms.Application.StartupPath + "\\CONFIG\\SmartRay\\SRN_00-00-1566.lut");
                }
                else
                {
                    bResult = false;
                    Debug.WriteLine("\rSensor Not Connected: Instance: " + m_nSensorId);
                }
            }
            catch (System.Exception ex)
            {
                bResult = false;
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			Close() 
         *	@para		    없음
         *	@return			없음
         *	@description	연결 해제
        */
        public void Close()
        {
            Dispose();
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        public void Dispose(bool disposing)
        {

            try
            {
                if (Connected == true)
                {
                    string sensname = "";
                    int ret = 100;
                    ret = SRAPI.getName(m_nSensorId, ref sensname);
                    ret = 100;
                    ret = SRAPI.disconnectSensor(sensname);

                    m_bInitialized = false;
                }

                m_Queue.Clear();
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }


        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			CallBack_StatusHandle() 
         *	@para		    ...
         *	@return			int
         *	@description	IO 상태 콜백 함수
        */
        public static int CallBack_StatusHandle(int SensorId, int msgType, int msgdata1, int msgdata2, string msg)
        {
            string strMsg = msg;

            if (msgType == SRAPI.Constants.MSGTYPE_DATA && msgdata1 == SRAPI.Constants.DATATYPE_IO)
            {
                if ((msgdata2 & 0x100) > 0)
                    m_bInput0 = true;
                else
                    m_bInput0 = false;

                if ((msgdata2 & 0x200) > 0)
                    m_bInput1 = true;
                else
                    m_bInput1 = false;

                if ((msgdata2 & 0x400) > 0)
                    m_bInput2 = true;
                else
                    m_bInput2 = false;

                if ((msgdata2 & 0x800) > 0)
                    m_bInput3 = true;
                else
                    m_bInput3 = false;
            }

            if ((msgType == 4) && msgdata1 == 1)
            {
                m_bAlive = true;
                m_nAliveCount++;
            }
            else
                Console.WriteLine(strMsg);

            return 0;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			CallBack_GrabFinish() 
         *	@para		    ...
         *	@return			int
         *	@description	영상 획득시 콜백 함수
        */

/*
        public static int CallBack_GrabFinish(int sensorId, int dattyp, int startX, int height, int width, ref short[] profile, ref short[] intensity, ref short[] llt, int numExtData, ref int[] extData)
        {
            Console.WriteLine("In Callback Profile");
            Debug.WriteLine("CallBack Grab Finish Start");

            //if (Header.b_SMInspection != true && Header.b_SmartGrab != true)
            //{
            //    return 0;

            //    Debug.WriteLine("\rExit CallBack Grab Finish");
            //}

            try
            {
                //Array.Copy(profile, m_wProfileData, height * width);
                Array.Copy(intensity, m_wIntensityData, height * width);
                Array.Copy(llt, m_wlltData, height * width);

                Debug.WriteLine("\rCallBack Grab Finish 2");
                /////////////////////////////////////////////////////////////
                // Z-MAP

                int ret = -100;
                int i = 0;
                int j = 0;

                uint unT_width = 0;

                float field_of_view_limits = (float)0;
                float lateral_start_pos = (float)0;
                float lateral_end_pos = (float)0;

                float fLat_Resolution_Y = (float)0.1850;
                float fVer_Resolution_Z = (float)0.0350;

                Debug.WriteLine("\rCallBack Grab Finish 3");

                ret = SRAPI.RemapWorldToMatrixDimension(sensorId, startX, width, fLat_Resolution_Y, fVer_Resolution_Z, ref unT_width, ref field_of_view_limits, ref lateral_start_pos, ref lateral_end_pos);

                if (ret == 0)
                    Debug.WriteLine("\rRemap Dimension 3D Success ");
                else
                    Debug.WriteLine("\rRemap Dimension 3D Failed " + ret);

                /////////////////////////////////////////////////////////////////////////
                Debug.WriteLine("\rCallBack Grab Finish 4");

                IntPtr prof = Marshal.AllocHGlobal(width * height * sizeof(short));         //이거 안되면
                //IntPtr prof = Marshal.AllocCoTaskMem(width * height * sizeof(short));     //이거로 

                Marshal.Copy(profile, 0, prof, width * height);


                SRAPI.SR_3DPOINT[,] world = new SRAPI.SR_3DPOINT[height, width];



                ret = SRAPI.CreateWorldData_Img(sensorId, startX, width, height, prof, ref world);

                if (ret == 0)
                    Debug.WriteLine("\rCreate 3D Success ");
                else
                    Debug.WriteLine("\rCreate 3D Failed " + ret);

                //////////////////////////////////////////////////////////////////

                ushort[] intens = new ushort[width * height];

                ushort[] lltData = new ushort[width * height];

                ushort[] iS = new ushort[unT_width * height];

                ushort[] zS = new ushort[unT_width * height];

                ushort[] ltS = new ushort[unT_width * height];

                for (i = 0; i < height; i++)
                {
                    for (j = 0; j < width; j++)
                    {
                        intens[(i * width) + j] = (ushort)m_wIntensityData[(i * width) + j];
                        lltData[(i * width) + j] = (ushort)m_wlltData[(i * width) + j];
                    }
                }


                ret = SRAPI.RemapWorldToMatrix_Ext(sensorId, ref world, intens, lltData, startX, (uint)width, (uint)height, fLat_Resolution_Y, fVer_Resolution_Z, ref iS, ref zS, ref ltS, ref unT_width);

                if (ret == 0)
                    Debug.WriteLine("\rRemap 3D Success ");
                else
                    Debug.WriteLine("\rRemap 3D Failed " + ret);

                ///////////////////////////////////////////////////////////
                Debug.WriteLine("\rCallBack Grab Finish 9");

                //m_wProfileDatacp = Enumerable.Repeat((ushort)0x0000, MAX_WIDTH * MAX_HEIGHT).ToArray();

                Array.Copy(zS, m_wProfileDatacp, height * unT_width);

                Array.Copy(iS, m_wIntensityDatacp, height * unT_width);

                m_nWidth = (int)unT_width;
                m_nHeight = height;

                ///////////////////////////////////////////////////////////

                Debug.WriteLine("\rCallBack Grab Finish 10");

                ST_IMAGE_DATA stImage = new ST_IMAGE_DATA();

                stImage.nWidth = m_nWidth;
                stImage.nHeight = height;


                stImage.wImage_Profile = new ushort[m_nWidth * height];

                Array.Copy(m_wProfileDatacp, stImage.wImage_Profile, height * m_nWidth);


                stImage.wImage_Intensity = new ushort[m_nWidth * height];

                Array.Copy(m_wIntensityDatacp, stImage.wImage_Intensity, height * m_nWidth);


                m_Queue.Enqueue(stImage);


                Debug.WriteLine("\rCallBack Grab Finish Complete");

                Marshal.FreeHGlobal(prof);
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);

                Debug.WriteLine("\rCallBack_GrabFinish Error");
            }

            return 0;
        }
*/

        
        public static int CallBack_GrabFinish(int sensorId, int dattyp, int startX, int height, int width, ref short[] profile, ref short[] intensity, ref short[] llt, int numExtData, ref int[] extData)
        {
            Console.WriteLine("In Callback Profile");

            try
            {
                m_wProfileDatacp = Enumerable.Repeat((short)0x0000, MAX_HEIGHT * MAX_HEIGHT).ToArray();

                Array.Copy(profile, m_wProfileData, height * width);
                Array.Copy(intensity, m_wIntensityData, height * width);

                m_nWidth = width;
                m_nHeight = height;

                ///////////////////////////////////////////////////////////

                int i = 0;
                int j = 0;
                int maxp = 0;
                int maxi = 0;
                int divp = 1;
                int divi = 1;

                for (i = 0; i < height; i++)
                {
                    for (j = 0; j < width; j++)
                    {
                        m_wProfileDatacp[(i * width) + j] = m_wProfileData[(i * width) + j];
                        m_wIntensityDatacp[(i * width) + j] = m_wIntensityData[(i * width) + j];

                        if (m_wProfileDatacp[(i * width) + j] > maxp)
                            maxp = m_wProfileDatacp[(i * width) + j];

                        if (m_wIntensityDatacp[(i * width) + j] > maxi)
                            maxi = m_wIntensityDatacp[(i * width) + j];
                    }
                }

                maxp = (maxp == 0) ? 1 : maxp;
                maxi = (maxi == 0) ? 1 : maxi;

                //divp = 32767 / maxp;
                //divi = 32767 / maxi;

                divp = 5;

                for (i = 0; i < height; i++)
                {
                    for (j = 0; j < width; j++)
                    {
                        m_wProfileDatacp[(i * width) + j] = (short)(m_wProfileDatacp[(i * width) + j] * divp);
                        m_wIntensityDatacp[(i * width) + j] = (short)(m_wIntensityDatacp[(i * width) + j] * divi);
                    }
                }

                ///////////////////////////////////////////////////////////

                ST_IMAGE_DATA stImage = new ST_IMAGE_DATA();

                stImage.nWidth = width;
                stImage.nHeight = height;

                stImage.wImage_Profile = new short[width * height];
                Array.Copy(m_wProfileDatacp, stImage.wImage_Profile, height * width);

                stImage.wImage_Intensity = new short[width * height];
                Array.Copy(m_wIntensityDatacp, stImage.wImage_Intensity, height * width);

                m_Queue.Enqueue(stImage);
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return 0;
        }

         
        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			Connected() 
         *	@para		    없음
         *	@return			int
         *	@description	연결 상태 반환
        */
        public bool Connected
        {
            get
            {
                bool bResult = false;

                try
                {
                    int conState = SRAPI.getConnectionState(m_nSensorId);
                    if (conState == SRAPI.Constants.STATE_CAMERA_CONNECTED)
                    {
                        bResult = true;
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.WriteLine(ex.Message);
                }
                
                return bResult;
            }
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			ImageWidth() 
         *	@para		    없음
         *	@return			int
         *	@description	Profile Image Width 반환
        */
        public int ImageWidth
        {
            get
            {
                return m_nWidth;
            }
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			ImageHeight() 
         *	@para		    없음
         *	@return			int
         *	@description	Profile Image Height 반환
        */
        public int ImageHeight
        {
            get
            {
                return m_nHeight;
            }
        }

        /**
         *	@author			김장호
         * 	@date			2015. 06. 01
         *
         *	@func			RootPath() 
         *	@para		    string : Root 경로
         *	@return			없음
         *	@description	Root 경로 설정
        */
        public string RootPath
        {
            set
            {
                m_strRootPath = value;
            }
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			LoadConfigParam() 
         *	@para		    strFileName     : 설정 파일명 (*.par)
         *	@return			bool            : 처리 결과
         *	@description	카메라 설정 파일 로드
        */
        public bool LoadConfigParam(string strFileName)
        {
            bool bResult = true;

            try
            {
                if (Connected == true)
                {
                    Debug.WriteLine("\rThe Sensor is connected");

                    int ret = -100;
                    //ret = SRAPI.readCamParsFromFile("ECCO55_3DFixedMode.par");
                    //ret = SRAPI.readCamParsFromFile("ECCO55_3DContinuousMode.par");

                    ret = SRAPI.readCamParsFromFile(strFileName);
                    PrintLog("Start Smartlay Load readCamParsFromFile");
                    if (ret != 0)
                    {
                        bResult = false;
                        Debug.WriteLine("\rReadCamParsFromFile Failed " + ret);
                    }
                    else
                    {
                        Debug.WriteLine("\rReadCamParsFromFile Success");
                    }

                    if (m_bUseROI)
                    {
                        ret = SRAPI.setImager(m_nSensorId, m_nROI_StartX, m_nROI_StartY, m_nROI_Width, m_nROI_Height, 1, m_nGain);
                    }
                    else
                    {
                        ret = SRAPI.getSensorSize(m_nSensorId, out m_nROI_Width, out m_nROI_Height);
                        ret = SRAPI.setImager(m_nSensorId, 0, 0, m_nROI_Width, m_nROI_Height, 1, m_nGain);
                    }

                    ret = SRAPI.sendParsToCam(m_nSensorId);
                    PrintLog("Start Smartlay Load sendParsToCam");
                    if (ret != 0)
                    {
                        bResult = false;
                        Debug.WriteLine("\rSendParsToCam Failed " + ret);
                    }
                    else
                    {
                        Debug.WriteLine("\rSendParsToCam Success");
                        Debug.WriteLine("\rClick Start to start the sensor");
                    }

                    PrintLog("Start Smartlay Load Complete");
                }
                else
                {
                    bResult = false;
                    Debug.WriteLine("\rThe Sensor is not connected");
                }
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 06. 25
         *
         *	@func			LoadLutFile() 
         *	@para		    LoadLutFile     : 설정 파일명 (*.lut)
         *	@return			bool            : 처리 결과
         *	@description	카메라 Lut (캘리브레이션) 파일 로드
        */
        public bool LoadLutFile(string strFileName)
        {
            bool bResult = true;

            try
            {
                if (Connected == true)
                {
                    Debug.WriteLine("\rThe Sensor is connected");

                    int ret = -100;

                    ret = SRAPI.loadLutFromFile(m_nSensorId, strFileName);

                    if (ret != 0)
                    {
                        bResult = false;
                        Debug.WriteLine("\rloadLutFromFile Failed " + ret);
                    }
                    else
                    {
                        Debug.WriteLine("\rloadLutFromFile Success");
                    }
                }
                else
                {
                    bResult = false;
                    Debug.WriteLine("\rThe Sensor is not connected");
                }
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			Stop() 
         *	@para		    없음
         *	@return			bool    : 처리 결과
         *	@description	정지 (Live 모드시 정지할 경우 사용)
        */
        public bool Stop()
        {
            bool bResult = true;

            try
            {
                if (Connected == true)
                {
                    PrintLog("Start Stop Connected == true");
                    int ret = SRAPI.stopSensor(m_nSensorId);
                    if (ret != 0)
                    {
                        bResult = false;
                        Debug.WriteLine("\rSensor Stop Failed" + ret);
                        PrintLog("Start Stop Failed");
                    }
                    else
                    {                        
                        Debug.WriteLine("\rSensor Stopped");
                        PrintLog("Start Stop");
                    }
                }
                else
                {
                    PrintLog("Start Stop Connected == false");
                }
            }
            catch (System.Exception ex)
            {
                bResult = false;
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }


        public ICogImage Acquire_Image()
        {

            return null;
        }

        private void Finish_Grab()
        {
        }






        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			Grab() 
         *	@para		    없음
         *	@return			bool    : 처리 결과
         *	@description	영상 획득
        */
        public bool Grab()
        {
            bool bResult = true;

            try
            {
                Debug.WriteLine("\rSmart Grab Start");

                if (Connected == true)
                {
                    int ret = -100;

                    Stop();

                    //string strFile = "C:\\ECCO55_3DFixedMode.par";
                    //if (LoadConfigParam(strFile) == true)

                    if (LoadConfigParam(System.Windows.Forms.Application.StartupPath + "\\CONFIG\\SmartRay\\ECCO55_3DFixedMode.par") == true)
                    {
                        if (m_bUseROI)
                        {
                            ret = SRAPI.setImager(m_nSensorId, m_nROI_StartX, m_nROI_StartY, m_nROI_Width, m_nROI_Height, 1, m_nGain);
                        }
                        else
                        {
                            ret = SRAPI.getSensorSize(m_nSensorId, out m_nROI_Width, out m_nROI_Height);
                            ret = SRAPI.setImager(m_nSensorId, 0, 0, m_nROI_Width, m_nROI_Height, 1, m_nGain);
                        }

                        ret = SRAPI.setExposure(m_nSensorId, m_nDoubleExposure, m_nExposureTime_First, m_nExposureTime_Second);

                        SRAPI.SetAcquireParam(m_nSensorId, 1, 0, (ushort)m_nNumOfProfiles);
                    }

                    ClearImageBuffer();

                    //-----------------------하드웨어 트리거---------------------------------------------------------------------------------------------------
                    //하드웨어 트리거 아니면 이 부분 주석
                    //int nTmode = 0;
                    //int nTsource = 0;
                    //int nTedge = 0;
                    //int nToutputselect = 0;
                    //int nTtrigfrq = 0;
                    //int nTtrigcnt = 0;
                    //int nTtrigoffset = 0;

                    //ret = SRAPI.getTrigger(m_nSensorId, ref nTmode, ref nTsource, ref nTedge, ref nToutputselect, ref nTtrigfrq, ref nTtrigcnt, ref nTtrigoffset); ;

                    //nTmode = 4;
                    //nTsource = 0;
                    //nTedge = 0;
                    //nToutputselect = 0;
                    ////nTtrigfrq = 0;
                    //nTtrigcnt = 0;
                    //nTtrigoffset = 0;

                    //nTtrigfrq = SRAPI.getFps(m_nSensorId);
                    //ret = SRAPI.setTrigger(m_nSensorId, nTmode, nTsource, nTedge, nToutputselect, nTtrigfrq, nTtrigcnt, nTtrigoffset);
                    //----------------------------------------------------------------------------------------------------------------------------------------------

                    //SetProfile(m_nPacketSize, m_nNumOfProfiles);

                    ret = SRAPI.startSensor(m_nSensorId);

                    if (ret != 0)
                    {
                        bResult = false;
                        Debug.WriteLine("\rSensor Start Failed" + ret);
                    }
                    else
                    {
                        Debug.WriteLine("\rSensor Started");
                        Debug.WriteLine("\rSee the console window for results");
                        Debug.WriteLine("\rUse Display buttons to view respective results");
                        Debug.WriteLine("\rClick Configure button for a different mode");
                    }
                }

                Debug.WriteLine("\rSmart Grab Finish");
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine("\rSmart Grab Error");

                bResult = false;
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			Live() 
         *	@para		    없음
         *	@return			bool    : 처리 결과
         *	@description	영상 획득 - Live
        */
        public bool Live()
        {
            bool bResult = true;

            try
            {
                
                if (Connected == true)
                {
                    int ret = -100;

                    PrintLog("Start Live Connected == true");

                    Stop();

                    //string strFile = "C:\\ECCO55_3DContinuousMode.par";
                    //if (LoadConfigParam(strFile) == true)

                    if (LoadConfigParam(System.Windows.Forms.Application.StartupPath + "\\CONFIG\\SmartRay\\ECCO55_3DContinuousMode.par") == true)
                    {
                        if (m_bUseROI)
                        {
                            ret = SRAPI.setImager(m_nSensorId, m_nROI_StartX, m_nROI_StartY, m_nROI_Width, m_nROI_Height, 1, m_nGain);
                        }
                        else
                        {
                            ret = SRAPI.getSensorSize(m_nSensorId, out m_nROI_Width, out m_nROI_Height);
                            ret = SRAPI.setImager(m_nSensorId, 0, 0, m_nROI_Width, m_nROI_Height, 1, m_nGain);

                        }

                        ret = SRAPI.setExposure(m_nSensorId, m_nDoubleExposure, m_nExposureTime_First, m_nExposureTime_Second);
                        SetProfile(m_nPacketSize, m_nNumOfProfiles);
                        PrintLog("Start Live SetProfile");
                    }

                    ClearImageBuffer();

                    PrintLog("Start Live ClearImageBuffer");

                    ret = SRAPI.startSensor(m_nSensorId);

                    if (ret != 0)
                    {
                        bResult = false;
                        Debug.WriteLine("\rSensor Start Failed" + ret);
                    }
                    else
                    {
                        Debug.WriteLine("\rSensor Started");
                        Debug.WriteLine("\rSee the console window for results");
                        Debug.WriteLine("\rUse Display buttons to view respective results");
                        Debug.WriteLine("\rClick Configure button for a different mode");
                        PrintLog("Start Live Sensor Started");
                    }
                }
                else
                {
                    PrintLog("Start Live Connected == false");
                }
            }
            catch (System.Exception ex)
            {
                bResult = false;
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			LaserOnOff() 
         *	@para		    bOn     : 레이져 On / Off 여부
         *	@return			없음
         *	@description	레이져 On / Off
        */
        public void LaserOnOff(bool bOn)
        {
            int ret = 0;

            if (Connected == true)
            {
                if (bOn == true)
                {
                    ret = SRAPI.setLaser(m_nSensorId, SRAPI.Constants.LASER_CONTINOUS, SRAPI.Constants.LASER_DONOTCHANGE, SRAPI.Constants.LASER_ENABLE, 100);
                }
                else
                {
                    ret = SRAPI.setLaser(m_nSensorId, SRAPI.Constants.LASER_CONTINOUS, SRAPI.Constants.LASER_DONOTCHANGE, SRAPI.Constants.LASER_DISABLE, 100);
                }
            }
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			SetExposure() 
         *	@para		    nUseDoubleExposure     : Exposure Double 사용 여부 (0 - disable , 1- enable)
         *	                nFirstValue            : 1 Exposure Time 값
         *	                nSecondValue           : 2 Exposure Time 값
         *	@return			없음
         *	@description	Exposure Time 설정
        */
        public void SetExposure(int nUseDoubleExposure, int nFirstValue, int nSecondValue)
        {
            m_nDoubleExposure = nUseDoubleExposure;
            m_nExposureTime_First = nFirstValue;
            m_nExposureTime_Second = nSecondValue;


            if (Connected == true)
            {
                SRAPI.setExposure(m_nSensorId, nUseDoubleExposure, nFirstValue, nSecondValue);
            }
        }

        public void Set_Exposure(double fExp)
        {
            m_nDoubleExposure = 0;
            m_nExposureTime_First = (int)fExp;
            m_nExposureTime_Second = (int)fExp;

            if (Connected == true)
            {
                SRAPI.setExposure(m_nSensorId, m_nDoubleExposure, m_nExposureTime_First, m_nExposureTime_Second);
            }
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			SetGain() 
         *	@para		    nValue     : Gain 값
         *	@return			없음
         *	@description	Gain 설정
        */
        public void SetGain(int nValue)
        {
            m_nGain = nValue;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			SetProfile() 
         *	@para		    nPacketSize     : Packet Size
         *	                nNumOfProfiles  : Profile 수량
         *	@return			없음
         *	@description	Profile 수량 설정
        */
        public void SetProfile(int nPacketSize, int nNumOfProfiles)
        {
            try
            {
                int ret = -100;

                m_nPacketSize = nPacketSize;
                m_nNumOfProfiles = nNumOfProfiles;

                if (Connected == true)
                {
                    ret = SRAPI.SetParamProfile(m_nSensorId, nPacketSize, nNumOfProfiles);
                }
            }
            catch (System.Exception ex)
            {
            	System.Diagnostics.Debug.Print("[ERROR] " + ex.Message);
            }

        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			SetROI() 
         *	@para		    nStartX     : Start X
         *	                nStartY     : Start Y
         *	                nWidth      : Width
         *	                nHeight     : Height
         *	@return			없음
         *	@description	ROI 설정
        */
        public void SetROI(bool bUse, int nStartX, int nStartY, int nWidth, int nHeight)
        {
            try
            {
                int ret = -100;

                m_bUseROI = bUse;

                m_nROI_StartX = nStartX;
                m_nROI_StartY = nStartY;
                m_nROI_Width = nWidth;
                m_nROI_Height = nHeight;

                if (Connected == true)
                {
                    ret = SRAPI.setImager(m_nSensorId, nStartX, nStartY, nWidth, nHeight, 1, m_nGain);
                }
            }
            catch (System.Exception ex)
            {
            	System.Diagnostics.Debug.Print("[ERROR] " + ex.Message);
            }

        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			ClearImageBuffer() 
         *	@para		    없음
         *	@return			없음
         *	@description	Image Buffer 저장 초기화
        */
        public void ClearImageBuffer()
        {
            try
            {
                m_Queue.Clear();
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 01
         *
         *	@func			GetImageBufferCount() 
         *	@para		    없음
         *	@return			int         : Image Buffer 수량
         *	@description	Image Buffer 저장된 수량 반환
        */
        public int GetBufferCount()
        {
            int nResult = 0;

            try
            {
                nResult = m_Queue.Count;
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return nResult;
        }

        /**
         *	@author			김장호
         * 	@date			2015. 04. 02
         *
         *	@func			GetImageBuffer() 
         *	@para		    wProfile    : Profile Image Buffer
         *	                wIntensity  : Intensity Image Buffer
         *	@return			bool        : 처리 결과
         *	@description	Image Buffer 반환
        */
        public bool GetImageBuffer(ref ushort[] wProfile, ref ushort[] wIntensity)
        {
            bool bResult = true;

            try
            {
                if (m_Queue.Count > 0)
                {
                    ST_IMAGE_DATA stImage = (ST_IMAGE_DATA)m_Queue.Dequeue();

                    Array.Copy(stImage.wImage_Profile, wProfile, m_nWidth * m_nHeight);
                    Array.Copy(stImage.wImage_Intensity, wIntensity, m_nWidth * m_nHeight);
                }
            }
            catch (System.Exception ex)
            {
                bResult = false;
                Debug.WriteLine(ex.Message);
            }

            return bResult;
        }

        public ICogImage GetProfileImage()
        {
            try
            {
                if (m_Queue.Count > 0)
                {
                    ST_IMAGE_DATA stImage = (ST_IMAGE_DATA)m_Queue.Dequeue();

                    ICogImage16RootBuffer m_CogImageRoot;
                    m_CogImageRoot = new CogImage16Root();

                    m_CogImageRoot.Initialize(ImageWidth, ImageHeight, Marshal.UnsafeAddrOfPinnedArrayElement(stImage.wImage_Profile, 0), ImageWidth, null);

                    m_CogImage.SetRoot(m_CogImageRoot);

                    return m_CogImage;
                }
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return null;
        }
        private void PrintLog(string strLog)
        {  
            strLog = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + strLog;         

            m_Log.Write(strLog);

        }
    }
}
