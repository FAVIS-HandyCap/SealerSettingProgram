using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows.Forms;
using Automation.BDaq;

namespace Advantech
{
    public static class CAdvantech_DIO
    {
        private static Automation.BDaq.InstantDiCtrl DigitalInput;
        private static Automation.BDaq.InstantDoCtrl DigitalOutput;

        /// <summary> Define Digital Input Port 1
        /// 0 : bit 0 ~ 7
        /// 1 : bit 8 ~ 15
        /// 2 : bit 16 ~ 23
        /// 3 : bit 24 ~ 31
        /// </summary>
        private static byte[] m_InputData = new byte[4];

     
        /// <summary> Define Digital Output Port 1
        /// 0 : bit 0 ~ 7
        /// 1 : bit 8 ~ 15
        /// 2 : bit 16 ~ 23
        /// 3 : bit 24 ~ 31
         /// </summary>
        private static byte[] m_OuputData = new byte[4];

        public static bool IsInit()
        {
            return (DigitalInput.Initialized & DigitalOutput.Initialized);
        }


        public static bool Init()
        {
            DigitalInput = new Automation.BDaq.InstantDiCtrl();

            try
            {
                DigitalInput.SelectedDevice = new DeviceInformation("PCI-1750,BID#0");
            }
            catch
            {
                //MessageBox.Show("No device be selected or device open failed!", "StaticDI");
            }

            if (!DigitalInput.Initialized)
            {
                //MessageBox.Show("No device be selected or device open failed!", "StaticDI");
                return false;
            }


            DigitalOutput = new Automation.BDaq.InstantDoCtrl();
            try
            {
                DigitalOutput.SelectedDevice = new DeviceInformation("PCI-1750,BID#0");
            }
            catch
            {
                //MessageBox.Show("No device be selected or device open failed!", "StaticDO");
            }

            if (!DigitalOutput.Initialized)
            {
                //MessageBox.Show("No device be selected or device open failed!", "StaticDO");
                return false;
            }

            return true;
        }



        public static bool Read_Din(int bitnum, ref bool bResult )
        {
            if (DigitalInput == null)
            {
                return false;
            }

            if (DigitalInput.Initialized == false)
            {
                return false;
            }

            ErrorCode err;
            byte vin_PortData = 0;

//bResult = true;
//return true;

            err = DigitalInput.Read((int)(bitnum/8), out vin_PortData);

            if (err != ErrorCode.Success)
            {
                return false;
            }


            if (((vin_PortData >> (bitnum % 8)) & 0x01) == 1)
                bResult = false;
            else
                bResult = true;


            return true;
        }

        public static bool Read_Din_Range(int startnum, int count, ref int nResult)
        {
            if (DigitalInput == null)
            {
                return false;
            }

            if (DigitalInput.Initialized == false)
            {
                return false;
            }

            ErrorCode err;
            int mask = 0;
            int total_val = 0;
            int port_count = ( (startnum + count) / 8 );

            for (int i = 0; i <= port_count; i++)
            {
                err = DigitalInput.Read(i, out m_InputData[i]);

                if (err != ErrorCode.Success)
                {
                    return false;
                }
            }

            for (int i = 0; i <= port_count; i++)
            {
                total_val += (m_InputData[port_count - i] << (8 * (port_count - i)));
            }

            // Range(start 부터 start+count 까지)만 1인 Mask 만들기
            for (int i = 0; i < startnum + count; i++)
            {
               if (i < count)
                    mask += (1 << i);   // 1을 추가해서 왼쪽으로 민다 
                else
                    mask <<= 1;         // 0을 추가해서 왼쪽으로 민다
            }

            nResult = total_val & mask;


            return true;
        }


        public static bool Write_Dout(int BitNo, int val)
        {
            if (DigitalOutput == null)
            {
                return false;
            }

            if (DigitalOutput.Initialized == false)
            {
                return false;
            }

            ErrorCode err;
            byte Old_Dout, New_Dout=0;
            int mask;

            //기존 상태 읽기
            err = DigitalOutput.Read((int)(BitNo / 8), out Old_Dout);

            if (err != ErrorCode.Success)
            {
                return false;
            }

            if (val == 0)
            {
                mask = 1 << (BitNo % 8);
                mask= ~mask;
                New_Dout = (byte)(Old_Dout & mask);
            }
            else
            {
                mask = 1 << (BitNo % 8);
                New_Dout = (byte)(Old_Dout | mask);
            }

            //해당 Bit만 쓰기(mask)
            err = DigitalOutput.Write((int)(BitNo / 8), New_Dout);

            if (err != ErrorCode.Success)
            {
                return false;
            }

            return true;

        }

    }
}
