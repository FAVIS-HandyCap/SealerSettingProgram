using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Cognex.VisionPro;
using Cognex.VisionPro.Exceptions;
using Cognex.VisionPro.FGGigE;
using uEye;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging;

namespace FAVIS
{
    class CUEye : ICamera, IDisposable
    {
        private uEye.Camera m_IDSCamera = new uEye.Camera();

        private bool mDisposed = false;

        public CAM_TYPE TypeOfCamera
        {
            get { return CAM_TYPE.UEYE; }
        }

        public String Name
        {
            get { return "UEYE"; }
        }

        public String IpAdderss
        {
            get;
            set;
        }

        public bool Open(int id)
        {
            uEye.Types.CameraInformation[] cameraList;
            uEye.Info.Camera.GetCameraList(out cameraList);


            foreach (uEye.Types.CameraInformation info in cameraList)
            {
                uEye.Defines.Status l_CameraStatus;

                try
                {
                    if (id == (Int32)info.CameraID)
                    {
                        l_CameraStatus = m_IDSCamera.Init((Int32)info.DeviceID | (Int32)uEye.Defines.DeviceEnumeration.UseDeviceID);
                        l_CameraStatus = m_IDSCamera.Memory.Allocate();

                        //l_CameraStatus = m_IDSCamera.Memory.Clear();

                        if (info.Model.Substring(info.Model.Length - 1, 1) == "M")
                        {
                            m_IDSCamera.Parameter.Load(Application.StartupPath + "\\CONFIG\\IDS_Camera_Param\\IDS_Mono_" + (info.CameraID).ToString() + ".ini");
                        }
                        else if (info.Model.Substring(info.Model.Length - 1, 1) == "C")
                        {
                            m_IDSCamera.Parameter.Load(Application.StartupPath + "\\CONFIG\\IDS_Camera_Param\\IDS_Color_" + (info.CameraID).ToString() + ".ini");
                        }

                        break;
                    }
                }
                catch (Exception e)
                {
                    MessageBox.Show(e.Message);
                }
            }


            return true;
        }

        public bool Open(string ip_address)
        {
            return false;
        }

        public ICogImage Acquire_Image()
        {
            ICogImage8RootBuffer lo_cogImage8RootBuffer = new CogImage8Root();
            CogImage8Grey lo_temp8GreyImage = new CogImage8Grey();
            CogImage24PlanarColor lo_temp24ColorImage; // = new CogImage24PlanarColor();
            //ICogImage lo_tempII;
            IDisposable lo_tempDisposable = null;
            //uEye.Defines.Status l_AcqustionStatus;


            //m_IDSCamera.Timing.Exposure.Set(pf_Exposure);
            //m_IDSCamera.Acquisition.Freeze(1); // 한번 그랩을 더 해주어야 익스포져가 바로 동작(?)

            //ProgramMainFunctions lo_TimeDelay = new ProgramMainFunctions();
            //lo_TimeDelay.Delay_time_ms(100);

            //mo_IDSCamera[pn_CameraIndex].Device.Feature.ShutterMode.Set(uEye.Defines.Shuttermode.Rolling);
            //mo_IDSCamera[pn_CameraIndex].Display.Mode.Set(uEye.Defines.DisplayMode.DiB);
            //mo_IDSCamera[pn_CameraIndex].PixelFormat.Set(uEye.Defines.ColorMode.RGB8Planar);
            //mo_IDSCamera[pn_CameraIndex].Device.Feature.MemoryMode.Set(uEye.Defines.MemoryMode.On);


            if (m_IDSCamera.Acquisition.Freeze(1) == uEye.Defines.Status.Success)
            {

                int s32MemId;
                Bitmap lo_tempBMP_Image;

                //m_IDSCamera.Acquisition.Freeze(1);

                m_IDSCamera.Memory.GetActive(out s32MemId);
                m_IDSCamera.Memory.Lock(s32MemId);
                m_IDSCamera.Memory.ToBitmap(s32MemId, out lo_tempBMP_Image);

                if (lo_tempBMP_Image != null)
                {
                    if (lo_tempBMP_Image.PixelFormat == System.Drawing.Imaging.PixelFormat.Format8bppIndexed)
                    {
                        BitmapData lo_tempBMP_Data = lo_tempBMP_Image.LockBits(new Rectangle(0, 0, lo_tempBMP_Image.Width, lo_tempBMP_Image.Height), ImageLockMode.ReadWrite, lo_tempBMP_Image.PixelFormat);

                        lo_cogImage8RootBuffer.Initialize(lo_tempBMP_Image.Width, lo_tempBMP_Image.Height, lo_tempBMP_Data.Scan0, lo_tempBMP_Data.Stride, lo_tempDisposable);
                        lo_temp8GreyImage.SetRoot(lo_cogImage8RootBuffer);
                        m_IDSCamera.Memory.Unlock(s32MemId);

                        return lo_temp8GreyImage.Copy(CogImageCopyModeConstants.CopyPixels);
                    }
                    else if (lo_tempBMP_Image.PixelFormat == System.Drawing.Imaging.PixelFormat.Format24bppRgb)
                    {
                        lo_temp24ColorImage = new CogImage24PlanarColor(lo_tempBMP_Image);
                        m_IDSCamera.Memory.Unlock(s32MemId);
                        return lo_temp24ColorImage.Copy(CogImageCopyModeConstants.CopyPixels);
                    }

                }
            }


            return null;
        }

        private void Acquire_Complete(object sender, CogCompleteEventArgs e)
        {
            // Throw exception if object already disposed
            //if (mDisposed)
            //{
            //    throw new ObjectDisposedException("ProfileCameraHelper");
            //}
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
            
            //if (m_CamFifo == null)
            //{
            //    return;
            //}

            //if (!mDisposed)
            //{
            //    if (disposing)
            //    {
            //        // Unsubscribe from complete event, disconnect GigE camera
            //        m_CamFifo.Complete -= this.Acquire_Complete;
            //        m_CamFifo.FrameGrabber.Disconnect(false);
            //    }

            //    mDisposed = true;
            //}
        }

        public void Close()
        {
            Dispose();
        }

        public void Set_Exposure(double fExp)
        {
            if (m_IDSCamera == null)
            {
                return;
            }

            m_IDSCamera.Timing.Exposure.Set(fExp);
        }

        public bool Set_TriggerMode(TRIGGER_MODE mode)
        {

            return true;
        }

        public void Set_GammaValue(double fGamma)
        {

        }

        public void Set_GammaEnable(bool dValue)
        {

        }
    }
}
