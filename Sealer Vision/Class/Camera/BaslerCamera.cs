using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Basler.Pylon;
using Cognex.VisionPro;


namespace FAVIS
{
    public unsafe class BaslerCamera
    {
        const int cTimeOutMs = 20000;
        private Camera lo_baslercam_forLive;

        private Camera[] m_Camera = new Camera[CONSTANT.MAX_CAMERA];
        private List<ICameraInfo> m_listBaslerCameraInfo = new List<ICameraInfo>();

        public CogImage8Grey[] m_CogImage8Grey = new CogImage8Grey[CONSTANT.MAX_CAMERA];

        IntPtr m_ptrImage;

        byte* m_pRed;
        byte* m_pGreen;
        byte* m_pBlue;


        public unsafe BaslerCamera()
        {
            List<ICameraInfo> allCameras = CameraFinder.Enumerate();

            if (allCameras.Count <= 0)
            {
                return;
            }

            m_Camera = new Camera[allCameras.Count];

            // Loop over all cameras found.
            for (int i = 0; i < allCameras.Count; i++)
            {
                bool bAvailable = false;
                foreach (ICameraInfo cameraInfo in allCameras)
                {
                    if (cameraInfo[CameraInfoKey.UserDefinedName] == (i + 1).ToString()) //카메라 ID 비교
                    {
                        m_listBaslerCameraInfo.Add(cameraInfo);
                        //MessageBox.Show(lstrList_CameraIP_List[i] + " is available.");
                        bAvailable = true;
                        break;
                    }
                }

                if (bAvailable == false)
                {
                    MessageBox.Show("CamID : " + (i + 1).ToString() + " is not available.");
                }
            }

            m_ptrImage = Marshal.AllocHGlobal(CONSTANT.RES_X * CONSTANT.RES_Y * 4);

            m_pRed = (byte*)Marshal.AllocHGlobal(CONSTANT.RES_X * CONSTANT.RES_Y);
            m_pGreen = (byte*)Marshal.AllocHGlobal(CONSTANT.RES_X * CONSTANT.RES_Y);
            m_pBlue = (byte*)Marshal.AllocHGlobal(CONSTANT.RES_X * CONSTANT.RES_Y);
        }

        public BaslerCamera(List<string> pstr_CameraIP_List)
        {
            List<ICameraInfo> allCameras = CameraFinder.Enumerate();
            List<string> lstrList_CameraIP_List = new List<string>();

            foreach (string EachCameraList in pstr_CameraIP_List)
            {
                lstrList_CameraIP_List.Add(EachCameraList);
            }

            // Loop over all cameras found.
            for (int i = 0; i < lstrList_CameraIP_List.Count; i++)
            {
                bool lb_checkIP_Available = false;
                foreach (ICameraInfo cameraInfo in allCameras)
                {
                    if (lstrList_CameraIP_List[i] == cameraInfo[CameraInfoKey.DeviceIpAddress])
                    {

                        m_listBaslerCameraInfo.Add(cameraInfo);
                        //MessageBox.Show(lstrList_CameraIP_List[i] + " is available.");
                        lb_checkIP_Available = true;
                        break;
                    }
                }

                if (lb_checkIP_Available == false)
                {
                    MessageBox.Show(lstrList_CameraIP_List[i] + " is not available.");
                }
            }
        }



        public bool Initialize()
        {
            bool bRet = true;

            for (int i = 0; i < m_listBaslerCameraInfo.Count; i++)
            {
                m_CogImage8Grey[i] = new CogImage8Grey();

                m_Camera[i] = new Camera(m_listBaslerCameraInfo[i]);

                m_Camera[i].CameraOpened += Configuration.AcquireContinuous;

                m_Camera[i].Open();

                // Enable the chunk mode.
                if (!m_Camera[i].Parameters[PLCamera.ChunkModeActive].TrySetValue(true))
                {
                    throw new Exception("The camera doesn't support chunk features");
                }

                // Enable frame counter chunk if possible.
                if (m_Camera[i].Parameters[PLCamera.ChunkSelector].TrySetValue(PLCamera.ChunkSelector.Framecounter))
                {
                    m_Camera[i].Parameters[PLCamera.ChunkEnable].SetValue(true);
                }
                // Enable generic counters if possible (USB camera devices).
                else if (m_Camera[i].Parameters[PLCamera.ChunkSelector].TrySetValue(PLCamera.ChunkSelector.CounterValue))
                {
                    m_Camera[i].Parameters[PLCamera.ChunkEnable].SetValue(true);
                    m_Camera[i].Parameters[PLCamera.CounterSelector].SetValue(PLCamera.CounterSelector.Counter1);
                    m_Camera[i].Parameters[PLCamera.CounterEventSource].SetValue(PLCamera.CounterEventSource.FrameStart);
                }

                // Enable CRC checksum chunks.
                m_Camera[i].Parameters[PLCamera.ChunkSelector].SetValue(PLCamera.ChunkSelector.PayloadCRC16);
                m_Camera[i].Parameters[PLCamera.ChunkEnable].SetValue(true);

                string strValue;
                strValue = m_Camera[i].Parameters[PLCamera.PixelFormat].GetValue();

                //Gamma Enable -> false
                Set_GammaEnable(i, false);

                if (strValue != "Mono8")
                {
                    int max_try = 10;

                    m_Camera[i].Parameters[PLCamera.BalanceWhiteAuto].SetValue(PLCamera.BalanceWhiteAuto.Once);

                    while (true)
                    {
                        strValue = m_Camera[i].Parameters[PLCamera.BalanceWhiteAuto].GetValue();

                        Grab_Image(i);

                        if (strValue == "Off" || max_try == 0)
                        {
                            break;
                        }

                        max_try--;
                    }
                }

                if (m_Camera[i].IsOpen == true)
                {
                    bRet &= true;
                }
                else
                {
                    bRet = false;
                }

            }

            return bRet;
        }


        public unsafe void Close()
        {
            for (int i = 0; i < m_listBaslerCameraInfo.Count; i++)
            {
                if (m_Camera[i].IsOpen == true)
                {
                    m_Camera[i].StreamGrabber.Stop();
                    m_Camera[i].Close();
                }
            }

            Marshal.FreeHGlobal((IntPtr)m_pRed);
            Marshal.FreeHGlobal((IntPtr)m_pGreen);
            Marshal.FreeHGlobal((IntPtr)m_pBlue);

        }


        public bool Set_Exposure(int nCamID, double dExpTime_us)
        {
            if (nCamID < 0 || nCamID >= m_listBaslerCameraInfo.Count)
            {
                return false;
            }

            if (dExpTime_us < 10)
            {
                return false;
            }

            if (m_Camera[nCamID].IsOpen == true)
            {
                m_Camera[nCamID].Parameters[PLCamera.ExposureTimeAbs].SetValue(dExpTime_us);
            }

            return true;
        }

        public bool Set_GammaEnable(int nCamID, bool dValue)
        {
            if (nCamID < 0 || nCamID >= m_listBaslerCameraInfo.Count)
            {
                return false;
            }

            if (m_Camera[nCamID].IsOpen == true)
            {
                m_Camera[nCamID].Parameters[PLCamera.GammaEnable].TrySetValue(dValue); // If the GammaEnable parameter is writable, enable it.
            }

            return true;
        }

        public bool Set_GammaValue(int nCamID, double dValue)
        {
            if (nCamID < 0 || nCamID >= m_listBaslerCameraInfo.Count)
            {
                return false;
            }

            if (m_Camera[nCamID].IsOpen == true)
            {
                m_Camera[nCamID].Parameters[PLCamera.Gamma].SetValue(dValue);
            }

            return true;
        }

        public unsafe ICogImage Grab_Image(int nCamID)
        {
            if (nCamID < 0 || nCamID >= m_listBaslerCameraInfo.Count)
                return null;

            if (m_Camera[nCamID] == null || m_Camera[nCamID].IsOpen == false)
                return null;

            PixelDataConverter tempPixelDataConverter = new PixelDataConverter();
            ICogImage8RootBuffer CogImage8RootBuffer = new CogImage8Root();
            CogImage8Grey lo_Cog8Image = new CogImage8Grey();
            CogImage24PlanarColor lo_Cog24Image = new CogImage24PlanarColor();
            IDisposable tempDisposable = null;

            m_Camera[nCamID].StreamGrabber.Start(1);

            try
            {
                IGrabResult grabResult = m_Camera[nCamID].StreamGrabber.RetrieveResult(5000, TimeoutHandling.ThrowException);

                using (grabResult)
                {
                    if (grabResult.GrabSucceeded)
                    {
                        if (grabResult.PixelTypeValue == PixelType.Mono8)
                        {
                            byte[] buffer = grabResult.PixelData as byte[];

                            Marshal.Copy(buffer, 0, m_ptrImage, grabResult.Width * grabResult.Height);

                            CogImage8RootBuffer.Initialize(grabResult.Width, grabResult.Height, m_ptrImage, grabResult.Width, tempDisposable);

                            m_CogImage8Grey[nCamID].SetRoot(CogImage8RootBuffer);

                            CogImage8RootBuffer = null;

                            m_Camera[nCamID].StreamGrabber.Stop();

                            return m_CogImage8Grey[nCamID];  // (ICogImage)lo_Cog8Image;
                        }
                        // Manage Color Image
                        else // if (grabResult.PixelTypeValue == PixelType.YUV422packed)
                        {
                            Bitmap bitmap = new Bitmap(grabResult.Width, grabResult.Height, PixelFormat.Format24bppRgb);
                            BitmapData bmpData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadWrite, bitmap.PixelFormat);

                            tempPixelDataConverter.OutputPixelFormat = PixelType.RGB8packed;
                            IntPtr ptrBmp = bmpData.Scan0;
                            tempPixelDataConverter.Convert(ptrBmp, bmpData.Stride * bitmap.Height, grabResult); //Exception handling TODO
                            bitmap.UnlockBits(bmpData);
                            //lo_Cog24Image = new CogImage24PlanarColor(bitmap);


                            byte* Buff = (byte*)ptrBmp;
                            int Width = grabResult.Width;
                            int Height = grabResult.Height;


                            // rgb 채널 데이터 추출
                            for (int Y = 0; Y < Height - 1; Y++)
                            {
                                for (int X = 0; X < Width - 1; X++)
                                {
                                    m_pRed[Y * Width + X] = Buff[(Y * Width * 3) + (X * 3 + 0)];
                                    m_pGreen[Y * Width + X] = Buff[(Y * Width * 3) + (X * 3 + 1)];
                                    m_pBlue[Y * Width + X] = Buff[(Y * Width * 3) + (X * 3 + 2)];
                                }
                            }


                            ICogImage8RootBuffer CogImage8RootBuffer_Red = new CogImage8Root();
                            ICogImage8RootBuffer CogImage8RootBuffer_Green = new CogImage8Root();
                            ICogImage8RootBuffer CogImage8RootBuffer_Blue = new CogImage8Root();


                            CogImage8RootBuffer_Red.Initialize(Width, Height, (IntPtr)m_pRed, Width, tempDisposable);
                            CogImage8RootBuffer_Green.Initialize(Width, Height, (IntPtr)m_pGreen, Width, tempDisposable);
                            CogImage8RootBuffer_Blue.Initialize(Width, Height, (IntPtr)m_pBlue, Width, tempDisposable);

                            lo_Cog24Image.SetRoots(CogImage8RootBuffer_Red, CogImage8RootBuffer_Green, CogImage8RootBuffer_Blue);

                            m_Camera[nCamID].StreamGrabber.Stop();

                            return (ICogImage)lo_Cog24Image;
                        }

                    } //end of if (grabResult.GrabSucceeded)
                    else
                    {
                        m_Camera[nCamID].StreamGrabber.Stop();
                        return null;
                    }

                } //end of using

            } // end of try
            catch
            {
                m_Camera[nCamID].StreamGrabber.Stop();
                return null;
            }

        }

        public void ContinuousShot(int pn_CameraID)
        {
            try
            {
                lo_baslercam_forLive = new Camera(m_listBaslerCameraInfo[pn_CameraID]);
                {
                    // Start the grabbing of images until grabbing is stopped.
                    lo_baslercam_forLive.Open();
                    lo_baslercam_forLive.Parameters[PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.Continuous);
                    //lo_baslercam_forLive.StreamGrabber.ImageGrabbed += OnImageGrabbed;
                    lo_baslercam_forLive.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
                }
            }
            catch
            {

            }
        }

        public void Stop()
        {
            // Stop the grabbing.
            try
            {
                lo_baslercam_forLive.StreamGrabber.Stop();
                lo_baslercam_forLive.Close();
                lo_baslercam_forLive.Dispose();
                ImageWindow.Close(0);
            }
            catch
            {
                //ShowException(exception);
            }
        }

    }
}
