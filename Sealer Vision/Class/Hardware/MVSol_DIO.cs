using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using MVSOL;

namespace MVSol
{
    public static class CMVSol_DIO
    {
        public static mvedio32l4_pci pci = new mvedio32l4_pci();

        private const int MVS_LED_MODE_LED_LATCH = 1;
        private const int MVS_DIO_MODE_LED_LATCH = 1;

        private const int MVS_LED_MODE_LED_Strobe = 5;
        private const int MVS_DIO_MODE_LED_Strobe = 5;

        private static bool b_InitBoard;
        private static int i_BoardCount;

        public static bool[] b_InputChOn = new bool[16];

        public static bool Fn_InitBoard()
        {
            try
            {
                pci.Intialize();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                return false;
            }
        }


        public static bool InitializeBoard()
        {
            try
            {
                if (Fn_InitBoard())
                {
                    if (pci.BoardCount > 0)
                    {
                        for (int i = 0; i < pci.BoardCount; i++)
                        {

                            pci.MvsSetDIEnableAll(i, 0xFFFF);
                            pci.MvsSetDITypeAll(i, 0xFFFF);

                            pci.MvsSetDOEnableAll(i, 0xFFFF);
                            pci.MvsSetDOTypeAll(i, 0xFFFF);

                            for (int j = 0; j < 16; j++)
                            {
                                pci.MvsSetDOModeCh(i, j, MVS_DIO_MODE_LED_LATCH);
                            }

                            pci.MvsSetDOValueAll(i, 0);  //0x0000

                            for (int j = 0; j < 4; j++)
                            {
                                pci.MvsSetLEDModeCh(i, j, MVS_LED_MODE_LED_LATCH);
                                pci.MvsSetLEDPWMBrightnessCh(i, j, 0);
                            }
                        }

                        b_InitBoard = true;
                        i_BoardCount = pci.BoardCount;

                        return b_InitBoard;
                    }
                    else
                    {
                        b_InitBoard = false;
                        MessageBox.Show("Init Light Board search Error !!!!");

                        return b_InitBoard;
                    }
                }
                else
                {
                    b_InitBoard = false;
                    MessageBox.Show("Init Light Board Error !!!!");

                    return b_InitBoard;
                }
            }
            catch
            {
                b_InitBoard = false;
                MessageBox.Show("lInitializeBoard Error !!!!");

                return b_InitBoard;
            }

        }

        public static void LightMode(Boolean b_check, long l_Value, long l_CurValue)
        {
            //if (b_check == true)
            //{
            for (int j = 0; j < 4; j++)
            {
                pci.MvsSetLEDEventChannelCh(0, 1, 0);
                pci.MvsSetLEDDurationCh(0, j, 250);  //보드 , 체널 , 값
                pci.MvsSetLEDModeCh(0, j, MVS_LED_MODE_LED_Strobe);
                pci.MvsSetLEDPWMBrightnessCh(0, j, l_CurValue);  //보드 , 체널 , 값
            }
            //}
            //else
            //{
            //for (int j = 0; j < 4; j++)
            //{
            //    pci.MvsSetLEDModeCh(0, j, MVS_LED_MODE_LED_LATCH);
            //    pci.MvsSetLEDDurationCh(0, j, 200);  //보드 , 체널 , 값
            //    pci.MvsSetLEDCCBrightnessCh(0, j, l_Value);  //보드 , 체널 , 값
            //}
            //}
        }

        public static void CloseMVS()
        {
            try
            {
                if (b_InitBoard = true && i_BoardCount > 0)
                {
                    for (int i = 0; i < i_BoardCount; i++)
                    {
                        pci.MvsSetLEDOutAll(i, 0);
                        pci.MvsSetDOValueAll(i, 0);
                    }

                }

                pci.Release();
            }
            catch
            {
                pci.Release();
            }
        }

        public static void LightBoardOnOff(int iBoardNum, int iLightCh, long iLightParam, Boolean bOnoff)
        {
            try
            {

                if (bOnoff == true)
                {
                    pci.MvsSetLEDPWMBrightnessCh(iBoardNum, iLightCh, iLightParam);
                    pci.MvsSetLEDOutCh(iBoardNum, iLightCh, bOnoff);
                }
                else
                {
                    pci.MvsSetLEDOutCh(iBoardNum, iLightCh, bOnoff);
                }
            }
            catch
            {

            }
        }

        public static void LightBoardSet(int iBoardNum, int iLightCh, long iLightParam)
        {
            try
            {
                bool bRet;
                bRet = pci.MvsSetLEDCCBrightnessCh(iBoardNum, iLightCh, iLightParam);

            }
            catch
            {

            }
        }

        //output
        public static void MvsSetOutput(int iOutCh, bool bOn)
        {
            try
            {
                pci.MvsSetDOValueCh(0, iOutCh, bOn);
            }
            catch
            {

            }
        }

        public static bool MvsSetOutputCheck(int iOutCh)
        {
            try
            {
                return pci.MvsGetDOValueCh(0, iOutCh);
            }
            catch
            {


                return false;
            }
        }


        //input
        public static bool MvsInputOn(int iInputCh)
        {
            try
            {
                return pci.MvsGetDIValueCh(0, iInputCh);
            }
            catch
            {


                return false;
            }
        }


        public static void MvsInputOnCheck()
        {
            try
            {
                for (int i = 0; i < 16; i++)
                {
                    b_InputChOn[i] = MvsInputOn(i);
                }
            }
            catch
            {

            }
        }

        public static bool Read_Din(int bitnum)
        {
            bool bResult = false;
            byte vin_PortData = 0;

            //bResult = true;
            //return true;

            bResult = pci.MvsGetDIValueCh(0, bitnum);

            //bResult = DigitalInput.Read((int)(bitnum / 8), out vin_PortData);

            if (!bResult)
            {
                return false;
            }


            if (((vin_PortData >> (bitnum % 8)) & 0x01) == 1)
                bResult = false;
            else
                bResult = true;

            return true;
        }
    }
}
