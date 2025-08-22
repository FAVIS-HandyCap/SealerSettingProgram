using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Cognex.VisionPro;
using Cognex.VisionPro.Exceptions;
using Cognex.VisionPro.FGGigE;

namespace FAVIS
{
    class CognexCIC : ICamera, IDisposable
    {
        private ICogAcqFifo m_CamFifo = null;

        private bool mDisposed = false;

        public CAM_TYPE TypeOfCamera
        {
            get { return CAM_TYPE.CIC; }
        }

        public String Name
        {
            get { return "CIC"; }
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

                    if (fg.AvailableVideoFormats[0] == "Generic GigEVision (Bayer Color)")
                    {
                        m_CamFifo = fg.CreateAcqFifo(fg.AvailableVideoFormats[0],
                                                     CogAcqFifoPixelFormatConstants.Format32RGB,
                                                     0,
                                                     true);

                        //m_CamFifo.OutputPixelFormat = CogImagePixelFormatConstants.PackedBGR24;
                    }
                }
                catch (CogAcqHardwareInUseException)
                {
                    // Profile Camera is busy
                    
                    m_CamFifo = null;
                    continue;
                }
                catch (Exception ex)
                {
                    // Other error
                    //MessageBox.Show("Profile camera initialization error: " + ex.Message);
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

        public ICogImage Acquire_Image()
        {
            if (m_CamFifo == null)
            {
                return null;
            }

   
            try
            {
                int triggerNo;

                // Syncronous acquisition
                ICogImage retImg = m_CamFifo.Acquire(out triggerNo);

                return retImg;
            }
            catch (Exception ex)
            {
                //System.Windows.Forms.MessageBox.Show(ex.ToString());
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

        public void Close()
        {

        }

        public void Set_Exposure(double fExp)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            m_CamFifo.OwnedExposureParams.Exposure = fExp;

        }

        public void Set_WhiteBalance(double UGain, double VGain)
        {
            if (m_CamFifo == null)
            {
                return;
            }

            if (m_CamFifo.OwnedWhiteBalanceParams == null)
            {
                return;
            }

            m_CamFifo.OwnedWhiteBalanceParams.UGain = UGain;
            m_CamFifo.OwnedWhiteBalanceParams.VGain = VGain;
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
