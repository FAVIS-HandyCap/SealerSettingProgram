using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using FileManagement;
using System.Windows.Forms;

namespace PBS_OUT
{
    public class CSignalTower
    {

        //[DllImport("Qtvc_dll.dll")]
        [DllImport("Qtvc_dll.dll",CharSet = CharSet.Unicode, CallingConvention=CallingConvention.Cdecl)]
        public static unsafe extern bool Tcp_Qu_RW(int iPort, byte* pbIp, byte* pbData);

        private int m_nID;

        private string m_strIpAddress;
        private int m_nPort;

        public string m_strName;

        private int[] m_nIp = new int[4];


        public bool m_bAlive;


        public CSignalTower()
        {
            m_strIpAddress = "";
            m_nPort = 20000;

            for (int i = 0; i < 4; i++)
            {
                m_nIp[i] = new int();
            }

            m_bAlive = true;
        }

        public void SetID(int nID)
        {
            m_nID = nID;
        }

        public void SetIpAddress(string strIp)
        {
            m_strIpAddress = strIp;

            string[] szString = m_strIpAddress.Split(new char[]{'.'});   //string szString[] = String.Split(new char[] { '\t', '\n', '\r' });

            for (int i = 0; i < 4; i++)
            {
                m_nIp[i] = Convert.ToInt16( szString[i] );
            }
        }

        public void SetPort(int nPort)
        {
            m_nPort = nPort;
        }

        public void Load()
        {
            CIniFile CxIni = new CIniFile();

            string strPath = Application.StartupPath + "\\CONFIG\\SignalTower.ini";

            CxIni.set_INI_Path(strPath);

            string szSection, szResult;

            szSection = "SignalTower_" + m_nID.ToString();

            szResult= CxIni.ReadValue(szSection, "IP");
            if (szResult != "")
            {
                SetIpAddress(szResult);
            }
            else
            {
                SetIpAddress("192.168.10.200");
            }

            szResult = CxIni.ReadValue(szSection, "Port");
            if (szResult != "")
            {
                SetPort( Convert.ToInt16(szResult) );
            }
            else
            {
                SetPort(20000);
            }

            szResult = CxIni.ReadValue(szSection, "Name");
            if (szResult != "")
            {
                m_strName = szResult.Trim();
            }
            else
            {
                m_strName = "Site#" + (m_nID + 1).ToString();
            }

        }

        public unsafe bool ClearAll()
        {
            byte* c_pIdata = stackalloc byte[10];
            byte* c_pIpadd = stackalloc byte[6];

            c_pIdata[0] = 1;		// 1-write  0-read
            c_pIdata[1] = 0;
            //sound 25ea model group select   0-4:
            //c_pIdata[1]  = 3;	

            c_pIdata[2] = 0;        // lamp1 RED
            c_pIdata[3] = 0;		// lamp2 Yellow
            c_pIdata[4] = 0;		// lamp3 Green
            c_pIdata[5] = 0;		// lamp4 Blue
            c_pIdata[6] = 0;		// lamp4 White
            c_pIdata[7] = 0;		// sound

            c_pIpadd[0] = (byte)m_nIp[0];
            c_pIpadd[1] = (byte)m_nIp[1];
            c_pIpadd[2] = (byte)m_nIp[2];
            c_pIpadd[3] = (byte)m_nIp[3];

            return Tcp_Qu_RW(m_nPort, c_pIpadd, c_pIdata);
        }

        public unsafe bool RedOn(byte bOn, byte bBuzzer = 0)
        {
            byte* c_pIdata = stackalloc byte[10];
            byte* c_pIpadd = stackalloc byte[6];

            c_pIdata[0] = 1;		// 1-write  0-read
            c_pIdata[1] = 0;
            //sound 25ea model group select   0-4:
            //c_pIdata[1]  = 3;	

            c_pIdata[2] = Convert.ToByte(bOn);          // lamp1 RED
            c_pIdata[3] = 0;		                    // lamp2 Yellow
            c_pIdata[4] = 0;		                    // lamp3 Green
            c_pIdata[5] = 0;		                    // lamp4 Blue
            c_pIdata[6] = 0;		                    // lamp4 White
            c_pIdata[7] = bBuzzer;		                // sound (0:off, 1:fire-warn, 2:Emergency, 3:Ambulance, 4:Pi-Pi-Pi, 5:Continue)

            c_pIpadd[0] = (byte)m_nIp[0];
            c_pIpadd[1] = (byte)m_nIp[1];
            c_pIpadd[2] = (byte)m_nIp[2];
            c_pIpadd[3] = (byte)m_nIp[3];

            return Tcp_Qu_RW(m_nPort, c_pIpadd, c_pIdata);
        }

        public unsafe bool YellowOn(byte bOn, byte bBuzzer = 0)
        {
            byte* c_pIdata = stackalloc byte[10];
            byte* c_pIpadd = stackalloc byte[6];

            c_pIdata[0] = 1;		// 1-write  0-read
            c_pIdata[1] = 0;
            //sound 25ea model group select   0-4:
            //c_pIdata[1]  = 3;	

            c_pIdata[2] = 0;                            // lamp1 RED
            c_pIdata[3] = Convert.ToByte(bOn); ;		// lamp2 Yellow
            c_pIdata[4] = 0;		                    // lamp3 Green
            c_pIdata[5] = 0;		                    // lamp4 Blue
            c_pIdata[6] = 0;		                    // lamp4 White
            c_pIdata[7] = bBuzzer;		                // sound (0:off, 1:fire-warn, 2:Emergency, 3:Ambulance, 4:Pi-Pi-Pi, 5:Continue)

            c_pIpadd[0] = (byte)m_nIp[0];
            c_pIpadd[1] = (byte)m_nIp[1];
            c_pIpadd[2] = (byte)m_nIp[2];
            c_pIpadd[3] = (byte)m_nIp[3];

            return Tcp_Qu_RW(m_nPort, c_pIpadd, c_pIdata);
        }

        public unsafe bool GreenOn(byte bOn, byte bBuzzer = 0)
        {
            byte* c_pIdata = stackalloc byte[10];
            byte* c_pIpadd = stackalloc byte[6];

            c_pIdata[0] = 1;		// 1-write  0-read
            c_pIdata[1] = 0;
            //sound 25ea model group select   0-4:
            //c_pIdata[1]  = 3;	

            c_pIdata[2] = 0;                            // lamp1 RED
            c_pIdata[3] = 0 ;		                    // lamp2 Yellow
            c_pIdata[4] = Convert.ToByte(bOn);		    // lamp3 Green
            c_pIdata[5] = 0;		                    // lamp4 Blue
            c_pIdata[6] = 0;		                    // lamp4 White
            c_pIdata[7] = bBuzzer;		                // sound (0:off, 1:fire-warn, 2:Emergency, 3:Ambulance, 4:Pi-Pi-Pi, 5:Continue)

            c_pIpadd[0] = (byte)m_nIp[0];
            c_pIpadd[1] = (byte)m_nIp[1];
            c_pIpadd[2] = (byte)m_nIp[2];
            c_pIpadd[3] = (byte)m_nIp[3];

            return Tcp_Qu_RW(m_nPort, c_pIpadd, c_pIdata);
        }

        public unsafe bool TurnOn(byte bRed, byte bYellow, byte bGreen, byte bBuzzer = 0)
        {
            byte* c_pIdata = stackalloc byte[10];
            byte* c_pIpadd = stackalloc byte[6];

            c_pIdata[0] = 1;		// 1-write  0-read
            c_pIdata[1] = 0;
            //sound 25ea model group select   0-4:
            //c_pIdata[1]  = 3;	

            c_pIdata[2] = bRed;                            // lamp1 RED
            c_pIdata[3] = bYellow;		                    // lamp2 Yellow
            c_pIdata[4] = Convert.ToByte(bGreen);		    // lamp3 Green
            c_pIdata[5] = 0;		                    // lamp4 Blue
            c_pIdata[6] = 0;		                    // lamp4 White
            c_pIdata[7] = bBuzzer;		                // sound (0:off, 1:fire-warn, 2:Emergency, 3:Ambulance, 4:Pi-Pi-Pi, 5:Continue)

            c_pIpadd[0] = (byte)m_nIp[0];
            c_pIpadd[1] = (byte)m_nIp[1];
            c_pIpadd[2] = (byte)m_nIp[2];
            c_pIpadd[3] = (byte)m_nIp[3];

            return Tcp_Qu_RW(m_nPort, c_pIpadd, c_pIdata);
        }

        public unsafe string ReadStatus()
        {
            bool b_chk = false;
            string m_str = "";

            byte* c_pIdata = stackalloc byte[10];
            byte* c_pIpadd = stackalloc byte[6];

            c_pIdata[0] = 0;		// 1-write  0-read

            c_pIpadd[0] = (byte)m_nIp[0];
            c_pIpadd[1] = (byte)m_nIp[1];
            c_pIpadd[2] = (byte)m_nIp[2];
            c_pIpadd[3] = (byte)m_nIp[3];

            b_chk = Tcp_Qu_RW(m_nPort, c_pIpadd, c_pIdata);

            if (b_chk)
            {
                m_bAlive = true;

                //if (c_pIdata[2] == 0) m_str += " R-OFF/";
                //else if (c_pIdata[2] == 1) m_str += " R-ON/";
                //else m_str += " R-BLINK/";

                //if (c_pIdata[3] == 0) m_str += " Y-OFF/";
                //else if (c_pIdata[3] == 1) m_str += " Y-ON/";
                //else m_str += " Y-BLINK/";

                //if (c_pIdata[7] == 0) m_str += " Sound-OFF/";
                //else m_str += " Sound-ON/";


                if (c_pIdata[2] == 1 || c_pIdata[2] == 2)
                {
                    m_str = "R-ON";
                }
                else if (c_pIdata[3] == 1 || c_pIdata[3] == 2)
                {
                    m_str = "Y-ON";
                }
                else if (c_pIdata[4] == 1 || c_pIdata[4] == 2)
                {
                    m_str = "G-ON";
                }
                else
                {
                    m_str = "OFF";
                }

            }
            else
            {
                m_bAlive = false;
            }

            return m_str;
        }

    }   
}
