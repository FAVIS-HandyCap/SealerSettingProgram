using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows.Forms;
using Cognex.VisionPro;

namespace FAVIS
{
    public enum CAM_TYPE
    {
        BASELER,
        UEYE,
        DS1101,
        CIC,
        GOCATOR
    }

    public enum TRIGGER_MODE
    {
        SOFTWARE_TRIGGER,
        HARDWARE_TRIGGER
    }

    public class WHITE_BALANCE
    {
        public double fRed;
        public double fGreen;
        public double fBlue;

        public WHITE_BALANCE()
        {
            fRed = 2.0;
            fGreen = 1.0;
            fBlue = 1.5;
        }
    }

    public interface ICamera
    {
        //int ID { get; set; }

        CAM_TYPE TypeOfCamera { get; }

        String IpAdderss { get; set; }

        String Name { get; }

        bool Open(int id = 0);

        bool Open(string ip_address);


        void Close();

        void Set_Exposure(double fExp);

        bool Set_TriggerMode(TRIGGER_MODE mode);

        void Set_GammaValue(double fGamma);

        void Set_GammaEnable(bool dValue);

        ICogImage Acquire_Image();

    }

    
    public class CCamManager
    {
        public List<ICamera> m_CamList = new List<ICamera>();

        public int Count;

        public CCamManager()
        {
            
        }

        public bool Load_CameraList()
        {
            string szResult;
            CINIFile INIfile = new CINIFile();

            string strPath = Application.StartupPath + "\\CONFIG\\CameraList.ini";

            INIfile.set_INI_Path(strPath);

            szResult = INIfile.ReadValue("COMMON", "Total");

            if (szResult != "")
            {
                Count = (Convert.ToInt16(szResult));
            }
            else
            {
                Count = 0;
            }


            for (int i = 0; i < Count; i++)
            {
                szResult = INIfile.ReadValue("Camera" + i, "Type");

                if (szResult.ToUpper() == "BASELER")
                {
                    
                }
                else if (szResult.ToUpper() == "UEYE")
                {
                    CUEye uEye = new CUEye();
                    Add(uEye);
                }
                else if (szResult.ToUpper() == "DS1101")
                {
                    CognexDS DS1101 = new CognexDS();
                    Add(DS1101);
                }
                else if (szResult.ToUpper() == "CIC")
                {
                    CognexCIC CIC = new CognexCIC();
                    Add(CIC);
                }
                //else if (szResult.ToUpper() == "SMARTLAY")
                //{
                //    CxSmartRay SmRay = new CxSmartRay();
                //    SmRay.RootPath = "da";
                //    Add(SmRay);
                //}
                else if (szResult.ToUpper() == "GOCATOR")
                {
                    CGocator go = new CGocator();
                    Add(go);

                    szResult = INIfile.ReadValue("Camera" + i, "IP");
                    if (szResult != "")
                    {
                        go.IpAdderss = szResult;
                    }
                }
                else
                {
                    return false;
                }
            }


            return true;
        }


        public void Add(ICamera camera)
        {
            m_CamList.Add(camera);

            //count of camera
            //Count = m_CamList.Count;
        }

        public ICamera Camera(int index)
        {
            IEnumerator iEnum = m_CamList.GetEnumerator();

            for (int i = 0; i < m_CamList.Count; i++)
            {
                iEnum.MoveNext();

                if (i == index)
                {
                    return (ICamera)iEnum.Current;
                }
            }

            return null;
        }


        public bool Open()
        {
            bool bOpen = true;

            ICamera camera = null;
            IEnumerator iEnum = m_CamList.GetEnumerator();

            for (int i = 0; i < m_CamList.Count; i++)
            {
                iEnum.MoveNext();

                camera = (ICamera)iEnum.Current;

                if (camera == null)
                {
                    bOpen = false;
                    continue;
                }

                
                if (camera.IpAdderss != null)
                {
                    bOpen = camera.Open(camera.IpAdderss) & bOpen;
                }
                else
                {
                    bOpen = camera.Open(i + 1) & bOpen;
                }

                ////test //2024.03.10 long ========================================
                //string GoaccelratorIpAddress;
                //GoaccelratorIpAddress = "192.168.1.11";

                //if (GoaccelratorIpAddress != null)
                //{
                //    bOpen = camera.Open(GoaccelratorIpAddress) & bOpen;
                //}
                //else
                //{
                //    bOpen = camera.Open(i + 1) & bOpen;
                //}
                ////test //2024.03.10 long ========================================




            }

            return bOpen;
        }

        public void Close()
        {
            ICamera camera = null;
            IEnumerator iEnum = m_CamList.GetEnumerator();

            for (int i = 0; i < m_CamList.Count; i++)
            {
                iEnum.MoveNext();

                camera = (ICamera)iEnum.Current;

                if (camera != null)
                {
                    camera.Close();
                }
            }
        }

        public ICogImage Acquire(int index)
        {
            ICamera camera = null;
            IEnumerator iEnum = m_CamList.GetEnumerator();

            for (int i = 0; i < m_CamList.Count; i++)
            {
                iEnum.MoveNext();

                if (i == index)
                {
                    camera = (ICamera)iEnum.Current;

                    return camera.Acquire_Image();
                }
            }

            return null;
        }

        public void Set_Exposure(int index, double fExp)
        {
            try
            {
                ICamera camera = null;
                IEnumerator iEnum = m_CamList.GetEnumerator();

                for (int i = 0; i < m_CamList.Count; i++)
                {
                    iEnum.MoveNext();

                    if (i == index)
                    {
                        camera = (ICamera)iEnum.Current;

                        camera.Set_Exposure(fExp);

                        return;
                    }
                }
            }
            catch
            {
                Program.MainForm.PrintLog("@@@ Failed to Set_Exposure!!!");
            }

            return;
        }

        public void Set_TriggerMode(int index, TRIGGER_MODE mode)
        {
            ICamera camera = null;
            IEnumerator iEnum = m_CamList.GetEnumerator();

            for (int i = 0; i < m_CamList.Count; i++)
            {
                iEnum.MoveNext();

                if (i == index)
                {
                    camera = (ICamera)iEnum.Current;
                                       
                    camera.Set_TriggerMode(mode);

                    return;
                }
            }

            return;
        }

        public void Set_GammaValue(int index, double fGamma)
        {

        }
    }
    
}
