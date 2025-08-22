using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;
using Cognex.VisionPro;
using Cognex.VisionPro.Exceptions;
using Cognex.VisionPro.FGGigE;

namespace FAVIS
{
    class CognexDS : ICamera, IDisposable
    {
        private ICogAcqFifo m_CamFifo = null;

        private bool mDisposed = false;

        public CAM_TYPE TypeOfCamera
        {
            get { return CAM_TYPE.DS1101; }
        }

        public String Name
        {
            get { return "DS"; }
        }

        public String IpAdderss
        {
            get;
            set;
        }

        public bool Open(int id)
        {
            // Create acquisition fifo for the first Profile Camera framegrabber
            CogFrameGrabberGigEs fgs = new CogFrameGrabberGigEs();
            foreach (ICogFrameGrabber fg in fgs)
            {
                // Identifying profile cameras
                // Checking for the available video format allows for finding any Cognex profile camera
                // but blocks the cameras from using them in other applications. To avoid this, you can
                // check for the specific name of the framegrabber instead, or use a regexp: "DS1[1-9]00"
                try
                {
                    //TRACE("Profile camera found, trying to connect...");

                    if (fg.AvailableVideoFormats[0] == "Cognex NullFormat")
                    {
                        m_CamFifo = fg.CreateAcqFifo(fg.AvailableVideoFormats[0],
                                                     CogAcqFifoPixelFormatConstants.Format16Grey,
                                                     0,
                                                     true);
                    }
                }
                catch (CogAcqHardwareInUseException)
                {
                    // Profile Camera is busy
                    MessageBox.Show("Profile camera detected, but is busy!");
                    m_CamFifo = null;
                    continue;
                }
                catch (Exception ex)
                {
                    // Other error
                    MessageBox.Show("Profile camera initialization error: " + ex.Message);
                    m_CamFifo = null;
                    continue;
                }

                if (m_CamFifo != null)
                {
                    break;
                }
            }


            if (m_CamFifo != null)
            {
                // Add Grab complete event
                m_CamFifo.Complete += this.Acquire_Complete;
            }
            else
            {
                return false;
            }


            return true;
        }

        public bool Open(string ip_address)
        {
            return false;
        }

        /// <summary>
        /// Regular dispose implementation
        /// </summary>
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
            if (m_CamFifo == null)
            {
                return;
            }

            if (!mDisposed)
            {
                if (disposing)
                {
                    // Unsubscribe from complete event, disconnect GigE camera
                    m_CamFifo.Complete -= this.Acquire_Complete;
                    m_CamFifo.FrameGrabber.Disconnect(false);
                }

                mDisposed = true;
            }
        }


        public ICogImage Acquire_Image()
        {
            if (m_CamFifo == null)
            {
                return null;
            }

            // Throw exception if object already disposed
            if (mDisposed)
            {
                throw new ObjectDisposedException("ProfileCameraHelper");
            }

            try
            {
                int triggerNo;

                // Syncronous acquisition
                ICogImage retImg = m_CamFifo.Acquire(out triggerNo);

                return retImg;
            }
            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.ToString());
            }
            finally
            {
                m_CamFifo.Flush();
            }

            return null;
        }

        private void Acquire_Complete(object sender, CogCompleteEventArgs e)
        {
            // Throw exception if object already disposed
            if (mDisposed)
            {
                throw new ObjectDisposedException("ProfileCameraHelper");
            }
        }

        public void Close()
        {
            Dispose();
        }

        public void Set_Timeout(int nTimeout)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.Timeout = nTimeout;
        }

        public double Get_Timeout()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.Timeout;
        }


        public void Set_RangeHeight(int nHeight, int nTimeout = 10000)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            // Camera configuration
            int x, y, w, h;
            m_CamFifo.OwnedROIParams.GetROIXYWidthHeight(out x, out y, out w, out h);
            m_CamFifo.OwnedROIParams.SetROIXYWidthHeight(x, y, w, nHeight);
            m_CamFifo.Timeout = nTimeout;
        }

        public void Set_Exposure(double fExp)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedExposureParams.Exposure = fExp;
        }

        public double Get_Exposure()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedExposureParams.Exposure;
        }

        public void Set_GammaValue(double fGamma)
        {

        }

        public void Set_GammaEnable(bool dValue)
        {

        }

        public void Set_DetectionSensitivity(int value)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedProfileCameraParams.DetectionSensitivity = value;
        }

        public void Set_XScale(double fScale)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedRangeImageParams.XScale = fScale;
        }

        public double Get_XScale()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedRangeImageParams.XScale;
        }

        public void Set_YScale(double fScale)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedLineScanParams.ExpectedDistancePerLine = fScale;
        }

        public double Get_YScale()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedRangeImageParams.YScale;
        }

        public void Set_ZScale(double fScale)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedRangeImageParams.ZScale = fScale;
        }

        public double Get_ZScale()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedRangeImageParams.ZScale;
        }

        public void Set_AcqusitionDirection(bool bDirection)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedLineScanParams.AcquireDirectionPositive = bDirection;
        }

        public bool Get_AcqusitionDirection(bool bDirection)
        {
            if (m_CamFifo == null)
            {
                return false;
            }

            return m_CamFifo.OwnedLineScanParams.AcquireDirectionPositive;
        }

        public void Set_ZDetectionBase(double fValue)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedProfileCameraParams.ZDetectionBase = fValue;
        }

        public double Get_ZDetectionBase()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedProfileCameraParams.ZDetectionBase;
        }

        public void Set_ZDetectionHeight(double fValue)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedProfileCameraParams.ZDetectionHeight = fValue;
        }

        public double Get_ZDetectionHeight()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedProfileCameraParams.ZDetectionHeight;
        }

        public void Set_LaserMode(CogAcqLaserModeConstants value)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedProfileCameraParams.LaserMode = value;
        }

        public CogAcqLaserModeConstants Get_LaserMode()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedProfileCameraParams.LaserMode;
        }

        public void Set_CameraMode(CogAcqCameraModeConstants value)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedProfileCameraParams.CameraMode = value;
        }

        public CogAcqCameraModeConstants Get_CameraMode()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedProfileCameraParams.CameraMode;
        }

        public void Set_LaserDetectionMode(CogProfileCameraLaserDetectionModeConstants value)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedProfileCameraParams.LaserDetectionMode =  value;
        }

        public CogProfileCameraLaserDetectionModeConstants Get_LaserDetectionMode()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedProfileCameraParams.LaserDetectionMode;
        }

        public void Set_PeakDetectionMode(CogProfileCameraPeakDetectionModeConstants value)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedProfileCameraParams.PeakDetectionMode = value;
        }

        public CogProfileCameraPeakDetectionModeConstants Get_PeakDetectionMode()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedProfileCameraParams.PeakDetectionMode;
        }

        public void Set_MotionSpeed(double value)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedLineScanParams.ExpectedMotionSpeed = value;
        }

        public double Get_MotionSpeed()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedLineScanParams.ExpectedMotionSpeed;
        }


        public void Set_FirstPixelLocation(double location)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedRangeImageParams.FirstPixelLocation = location;
        }

        public double Get_FirstPixelLocation()
        {
            if (m_CamFifo == null)
            {
                return 0;
            }

            return m_CamFifo.OwnedRangeImageParams.FirstPixelLocation;
        }

        public bool Set_TriggerMode(TRIGGER_MODE mode)
        {

            return true;
        }
    }
}
