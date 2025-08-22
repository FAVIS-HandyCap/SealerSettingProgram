using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Cognex.VisionPro;
using Cognex.VisionPro.Display;
using System.Runtime.InteropServices;

namespace FAVIS
{
    class CSmRay_HeightTool : CTool
    {
        private const int MAX_WIDTH = 1000;
        private const int MAX_HEIGHT = 1000;

        int m_nImageWidth = 953;
        int m_nImageHeight = 1000;  // CONSTANT.SMRAY_PROFILE;

        public struct ST_RESULT_DATA
        {
            public double dWidth_X1;
            public double dWidth_X2;

            public double dHeight_X;

            public double dWidth;
            public double dHeight;
            public double dCenterHeight;
        }

        public struct ST_RESULT_DATA_AVG
        {
            public double dLowWidth;
            public double dMeanWidth;
            public double dHighWidth;

            public double dLowHeight;
            public double dMeanHeight;
            public double dHighHeight;

            public long nLowHeightZero;
            public long nMeanHeightZero;
            public long nHighHeightZero;

            //public double dPositionX;
        }

        public CBlobTool m_BlobTool = new CBlobTool();

        public ST_RESULT_DATA[] m_stResultData;
        public ST_RESULT_DATA_AVG m_stResultDataAvg;

        private ushort[] m_wImage;

 
        private float m_fCalib_X = (float)0.1850;
        private float m_fCalib_Y = (float)0.0350;

        public bool m_bAutoSearch_Zero;
        public int m_nHeightZeroFixValue;
        public int m_nHeightMaxValue;

        public int m_nGap;
        public int m_nHeightZeroWidth;

        public int m_nThBlob;
        public int m_nBlobMin;
        public int m_nBlobMax;
        public int m_nBlobConnetivityMin;
        public int m_nBlobMorpology;
        public int m_nBlobMorpologyDilate;

        //tolerance
        public double m_fToleranceHeightMin;
        public double m_fToleranceHeightMax;

        public CogImage16Grey m_FilterdImage = new CogImage16Grey();

        public CSmRay_HeightTool()
        {
            m_nToolType = TOOL_TYPE.SMRAY_HEIGHT;

            m_wImage = new ushort[MAX_WIDTH * MAX_HEIGHT];

            m_stResultData = new ST_RESULT_DATA[MAX_HEIGHT];
            m_stResultDataAvg = new ST_RESULT_DATA_AVG();

            InitValue();
        }

        public CSmRay_HeightTool(string strName)
        {
            m_nToolType = TOOL_TYPE.SMRAY_HEIGHT;

            m_strName = strName;

            m_wImage = new ushort[MAX_WIDTH * MAX_HEIGHT];

            m_stResultData = new ST_RESULT_DATA[MAX_HEIGHT];
            m_stResultDataAvg = new ST_RESULT_DATA_AVG();

            InitValue();
        }

        public void InitValue()
        {
            m_BlobTool.m_nPolarity = 1;
            m_nThBlob = 10000;


        }

        public override bool LoadParam()
        {

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.LoadParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////



            string szResult;

            // Auto Search Zero base
            szResult = m_INIfile.ReadValue("COMMON", "AutoSearch");

            if (szResult != "")
            {
                m_bAutoSearch_Zero = (Convert.ToBoolean(szResult));
            }
            else
            {
                m_bAutoSearch_Zero = false;
            }

            //m_nHeightZeroFixValue
            szResult = m_INIfile.ReadValue("COMMON", "FixedZero");

            if (szResult != "")
            {
                m_nHeightZeroFixValue = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nHeightZeroFixValue = 0;
            }

            //m_nHeightMaxValue
            szResult = m_INIfile.ReadValue("COMMON", "HeightMax");

            if (szResult != "")
            {
                m_nHeightMaxValue = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nHeightMaxValue = 65536;
            }

            //m_nGap
            szResult = m_INIfile.ReadValue("COMMON", "Gap");

            if (szResult != "")
            {
                m_nGap = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nGap = 100;
            }

            //m_nHeightZeroWidth
            szResult = m_INIfile.ReadValue("COMMON", "HeightZeroWidth");

            if (szResult != "")
            {
                m_nHeightZeroWidth = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nHeightZeroWidth = 20;
            }

            // Blob
            szResult = m_INIfile.ReadValue("COMMON", "BlobTh");

            if (szResult != "")
            {
                m_nThBlob = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nThBlob = 128;
            }

            // Blob Min
            szResult = m_INIfile.ReadValue("COMMON", "BlobMin");

            if (szResult != "")
            {
                m_nBlobMin = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nBlobMin = 100;
            }

            // Blob Max
            szResult = m_INIfile.ReadValue("COMMON", "BlobMax");

            if (szResult != "")
            {
                m_nBlobMax = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nBlobMax = 10000;
            }

            // Blob ConnetivityMin
            szResult = m_INIfile.ReadValue("COMMON", "ConnetivityMin");

            if (szResult != "")
            {
                m_nBlobConnetivityMin = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nBlobConnetivityMin = 100;
            }

            // Blob Morpology
            szResult = m_INIfile.ReadValue("COMMON", "Morpology");

            if (szResult != "")
            {
                m_nBlobMorpology = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nBlobMorpology = 0;
            }

            // Blob Morpology Dilate
            szResult = m_INIfile.ReadValue("COMMON", "MorpologyDilate");

            if (szResult != "")
            {
                m_nBlobMorpologyDilate = (Convert.ToInt32(szResult));
            }
            else
            {
                m_nBlobMorpologyDilate = 0;
            }

            // tolerance height Min
            szResult = m_INIfile.ReadValue("TOLERANCE", "HeightMin");

            if (szResult != "")
            {
                m_fToleranceHeightMin = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fToleranceHeightMin = 5;
            }

            // tolerance height Max
            szResult = m_INIfile.ReadValue("TOLERANCE", "HeightMax");

            if (szResult != "")
            {
                m_fToleranceHeightMax = (Convert.ToDouble(szResult));
            }
            else
            {
                m_fToleranceHeightMax = 10;
            }


            return true;
        }

        public override bool SaveParam()
        {

            ////////////////////////////////////////////////////////////////////////
            //부모 클래스의 Save_Param 먼저 실행 ( 공통 사항 Save )
            if (base.SaveParam() == false)
            {
                return false;
            }
            ////////////////////////////////////////////////////////////////////////


            m_INIfile.WriteValue("COMMON", "AutoSearch", Convert.ToString(m_bAutoSearch_Zero));
            m_INIfile.WriteValue("COMMON", "FixedZero", Convert.ToString(m_nHeightZeroFixValue));
            m_INIfile.WriteValue("COMMON", "HeightMax", Convert.ToString(m_nHeightMaxValue));
            m_INIfile.WriteValue("COMMON", "Gap", Convert.ToString(m_nGap));
            m_INIfile.WriteValue("COMMON", "HeightZeroWidth", Convert.ToString(m_nHeightZeroWidth));

            m_INIfile.WriteValue("COMMON", "BlobTh", Convert.ToString(m_nThBlob));
            m_INIfile.WriteValue("COMMON", "BlobMin", Convert.ToString(m_nBlobMin));
            m_INIfile.WriteValue("COMMON", "BlobMax", Convert.ToString(m_nBlobMax));
            m_INIfile.WriteValue("COMMON", "ConnetivityMin", Convert.ToString(m_nBlobConnetivityMin));
            m_INIfile.WriteValue("COMMON", "Morpology", Convert.ToString(m_nBlobMorpology));
            m_INIfile.WriteValue("COMMON", "MorpologyDilate", Convert.ToString(m_nBlobMorpologyDilate));

            m_INIfile.WriteValue("TOLERANCE", "HeightMin", Convert.ToString(m_fToleranceHeightMin));
            m_INIfile.WriteValue("TOLERANCE", "HeightMax", Convert.ToString(m_fToleranceHeightMax));

            return true;
        }

        /**
         *	@para			byImage    : 반환받을 이미지 버퍼
         *	@return		    bool       : 처리 결과
         *	@description	출력된 이미지 버퍼를 반환
        */
        public bool GetRawImage_16Grey(CogImage16Grey cogImage, ref ushort[] wImage)
        {
            if (wImage.Length <= 0) return false;
            
            bool bResult = true;

            try
            {
                int nWidth = cogImage.Width;
                int nHeight = cogImage.Height;
                IntPtr ptImageBuffer = new IntPtr();
                short[] wTemp;
                int x, y;
                int nIndex1, nIndex2, nIndex3, nIndex4;

                int nStride = 0;
                IntPtr nScan0;
                ICogImage16PixelMemory CogImagePixelMem;

                CogImagePixelMem = cogImage.Get16GreyPixelMemory(CogImageDataModeConstants.ReadWrite, 0, 0, cogImage.Width, cogImage.Height);

                nStride = CogImagePixelMem.Stride;
                nScan0 = CogImagePixelMem.Scan0;

                ptImageBuffer = nScan0;

                wTemp = new short[nStride * nHeight];
                Marshal.Copy(ptImageBuffer, wTemp, 0, nStride * nHeight);

                for (y = 0; y < nHeight; y++)
                {
                    nIndex1 = y * nWidth;
                    nIndex3 = y * nStride;

                    for (x = 0; x < nWidth; x++)
                    {
                        nIndex2 = nIndex1 + x;
                        nIndex4 = nIndex3 + x;

                        wImage[nIndex2] = (ushort)wTemp[nIndex4];
                    }
                }

                CogImagePixelMem.Dispose();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;
            }

            return bResult;
        }

        public bool GetRawImage_8Grey(CogImage8Grey cogImage, ref byte[] byImage)
        {
            if (byImage.Length <= 0) return false;

            bool bResult = true;

            try
            {
                int nWidth = cogImage.Width;
                int nHeight = cogImage.Height;
                IntPtr ptImageBuffer = new IntPtr();
                byte[] byTemp;
                int x, y;
                int nIndex1, nIndex2, nIndex3, nIndex4;

                int nStride = 0;
                IntPtr nScan0;
                ICogImage8PixelMemory CogImagePixelMem;

                CogImagePixelMem = cogImage.Get8GreyPixelMemory(CogImageDataModeConstants.ReadWrite, 0, 0, cogImage.Width, cogImage.Height);

                nStride = CogImagePixelMem.Stride;
                nScan0 = CogImagePixelMem.Scan0;

                ptImageBuffer = nScan0;

                byTemp = new byte[nStride * nHeight];
                Marshal.Copy(ptImageBuffer, byTemp, 0, nStride * nHeight);

                for (y = 0; y < nHeight; y++)
                {
                    nIndex1 = y * nWidth;
                    nIndex3 = y * nStride;

                    for (x = 0; x < nWidth; x++)
                    {
                        nIndex2 = nIndex1 + x;
                        nIndex4 = nIndex3 + x;

                        byImage[nIndex2] = byTemp[nIndex4];
                    }
                }

                CogImagePixelMem.Dispose();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                bResult = false;
            }

            return bResult;
        }

        


        public bool Calculate_Width(CogImage8Grey cog_image)
        {
            if (cog_image == null)
            {
                return false;
            }

            bool bResult = true;

            int nWidth = cog_image.Width;
            int nHeight = cog_image.Height;
            byte[] byImage = new byte[m_nImageWidth * m_nImageHeight];

            try
            {
                GetRawImage_8Grey(cog_image, ref byImage);
                
                int nStartGapX = (int)((CogRectangleAffine)m_RegionRect).CenterX - (int)((CogRectangleAffine)m_RegionRect).SideXLength / 2;

                if (nStartGapX < 0)
                    nStartGapX = 0;

                int nEndGapX = nStartGapX + nWidth;

                if (nEndGapX > m_nImageWidth)
                    nEndGapX = m_nImageWidth;

                int nStartGapY = (int)((CogRectangleAffine)m_RegionRect).CenterY - (int)((CogRectangleAffine)m_RegionRect).SideYLength / 2;

                if (nStartGapY < 0)
                    nStartGapY = 0;

                int nEndGapY = nStartGapY + nHeight;

                if (nEndGapY > m_nImageHeight)
                    nEndGapY = m_nImageHeight;

                ////////////////////////////////////////////////////////

                int x, y;
                int nIndex1, nIndex2;
                int nHeightYPos = 0;

                int nSearchCount = 0;
                double dLowValue = 1000;
                double dHighValue = 0;
                double dSum = 0;

        
                //////////////////////////////////////////////////////////////////////////////////////////////
                // Blob으로 찾은 이미지에서 좌우측으로 Edge 검색

                for (y = 0; y < nHeight; y++)
                {
                    nIndex1 = y * nWidth;

                    nHeightYPos = y + nStartGapY;

                    for (x = 0; x < nWidth; x++)
                    {
                        nIndex2 = nIndex1 + x;

                        if (nIndex2 >= (nWidth * nHeight))
                            continue;

                        if (byImage[nIndex2] == 255)
                        {
                            m_stResultData[nHeightYPos].dWidth_X1 = x + nStartGapX;

                            for (x = nWidth; x > 0; x--)
                            {
                                nIndex2 = nIndex1 + x;

                                if (nIndex2 >= (nWidth * nHeight))
                                    continue;

                                if (byImage[nIndex2] == 255)
                                {
                                    m_stResultData[nHeightYPos].dWidth_X2 = x + nStartGapX + 1;

                                    if (m_stResultData[nHeightYPos].dWidth_X2 > m_nImageWidth)
                                    {
                                        m_stResultData[nHeightYPos].dWidth_X2 = m_nImageWidth;
                                    }

                                    break;
                                }
                            }

                            if (m_stResultData[nHeightYPos].dWidth_X1 != 0 && m_stResultData[nHeightYPos].dWidth_X2 != 0)
                            {
                                m_stResultData[nHeightYPos].dWidth = (m_stResultData[nHeightYPos].dWidth_X2 - m_stResultData[nHeightYPos].dWidth_X1) * m_fCalib_X;

                                if (m_stResultData[nHeightYPos].dWidth == 0)
                                {
                                    m_stResultData[nHeightYPos].dWidth = 1 * m_fCalib_X;
                                }

                                if (m_stResultData[nHeightYPos].dWidth > dHighValue)
                                    dHighValue = m_stResultData[nHeightYPos].dWidth;

                                if (m_stResultData[nHeightYPos].dWidth < dLowValue)
                                    dLowValue = m_stResultData[nHeightYPos].dWidth;

                                dSum += m_stResultData[nHeightYPos].dWidth;

                                nSearchCount++;
                            }

                            break;
                        }
                    }
                }

                m_stResultDataAvg.dLowWidth = dLowValue;
                m_stResultDataAvg.dHighWidth = dHighValue;
                m_stResultDataAvg.dMeanWidth = (dSum / nSearchCount);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;
            }

            return bResult;
        }

        /**
 *	@author			김장호
 * 	@date			2015. 07. 20
 *
 *	@func			Calculate_Width_Filtering() 
 *	@para		    nCamIndex     : Camera Index
 *	                nBlobIndex    : Blob Index
 *	                enumViewType  : View Type
 *	@return			bool          : 처리 결과
 *	@description	Blob 결과 이미지를 가지고 폭 측정
 *	                Filtering : 동일한 라인에 Blob이 여러개일 경우
 *	                            바로 이전 라인과 제일 가까운 결과값으로 적용
 *	                            (주변에 간섭이 있을 경우 필터링하기 위해 사용) 
*/
        public bool Calculate_Width_Filtering(CogImage8Grey cog_image)
        {
            bool bResult = true;

            int nWidth = m_nImageWidth;
            int nHeight = m_nImageHeight;
            byte[] byImage = new byte[m_nImageWidth * m_nImageHeight];

            try
            {
                GetRawImage_8Grey(cog_image, ref byImage);



                int nStartGapX = (int)((CogRectangleAffine)m_NewFixtureRegion).CenterX - (int)((CogRectangleAffine)m_NewFixtureRegion).SideXLength / 2;

                if (nStartGapX < 0)
                    nStartGapX = 0;

                int nEndGapX = nStartGapX + nWidth;

                if (nEndGapX > nWidth)
                    nEndGapX = nWidth;

                int nStartGapY = (int)((CogRectangleAffine)m_NewFixtureRegion).CenterY - (int)((CogRectangleAffine)m_NewFixtureRegion).SideYLength / 2;

                if (nStartGapY < 0)
                    nStartGapY = 0;

                int nEndGapY = nStartGapY + nHeight;

                if (nEndGapY > nHeight)
                    nEndGapY = nHeight;

                ////////////////////////////////////////////////////////

                int x, y, k;
                int nIndex1, nIndex2;

                int nXPos = 0;
                int nYPos = 0;
                int nResultCount = 0;
                int[] nTempX1 = new int[50];
                int[] nTempX2 = new int[50];
                int[] nTempCenter = new int[50];
                bool bStartEdge = true;
                int nSearchIndex = 0;
                int nMinValue = 10000;
                int nBeforeLineCenter;

                //if (CxGlobalVariable.m_stToleranceParam[nCamIndex, nBlobIndex].dOriginX > 0)
                //{
                //    nBeforeLineCenter = (int)CxGlobalVariable.m_stToleranceParam[nCamIndex, nBlobIndex].dOriginX;
                //}
                //else
                {
                    nBeforeLineCenter = nWidth / 2;
                }

                int nSearchCount = 0;
                double dLowValue = 1000;
                double dHighValue = 0;
                double dSum = 0;

  
                for (y = 0; y < nHeight; y++)
                {
                    nIndex1 = y * nWidth;

                    //////////////////////////////////////////////////////////////////////////////////////////////
                    // 라인별 Blob 시작과 끝 위치 저장

                    nResultCount = 0;
                    bStartEdge = true;

                    for (x = 0; x < nWidth; x++)
                    {
                        nIndex2 = nIndex1 + x;

                        if (nIndex2 >= (nWidth * nHeight))
                            continue;

                        if (bStartEdge == true)
                        {
                            if (byImage[nIndex2] == 255)
                            {
                                nTempX1[nResultCount] = x;

                                bStartEdge = false;
                            }
                        }
                        else
                        {
                            if (byImage[nIndex2] == 128)
                            {
                                nTempX2[nResultCount] = x - 1;

                                bStartEdge = true;
                                nResultCount++;

                                if (nResultCount >= 50)
                                    break;
                            }
                        }
                    }

                    //////////////////////////////////////////////////////////////////////////////////////////////
                    // 한 라인에 Blob이 여러 개인 경우 이전 위치와 가장 가까운 Blob 적용

                    nYPos = y + nStartGapY;

                    if (nYPos < 0)
                        nYPos = 0;

                    if (nYPos > nHeight)
                        nYPos = nHeight;

                    if (nResultCount > 0)
                    {
                        for (k = 0; k < nResultCount; k++)
                        {
                            nTempCenter[k] = nBeforeLineCenter - (nStartGapX + nTempX1[k] + ((nTempX2[k] - nTempX1[k]) / 2));
                            if (nTempCenter[k] < 0)
                                nTempCenter[k] *= -1;
                        }

                        nSearchIndex = 0;
                        nMinValue = 10000;

                        for (k = 0; k < nResultCount; k++)
                        {
                            if (nTempCenter[k] < nMinValue)
                            {
                                nSearchIndex = k;
                                nMinValue = nTempCenter[k];
                            }
                        }

                        nXPos = nTempX1[nSearchIndex] + nStartGapX;

                        if (nXPos < 0)
                            nXPos = 0;

                        if (nXPos > nWidth)
                            nXPos = nWidth;

                        m_stResultData[nYPos].dWidth_X1 = nXPos;

                        nXPos = nTempX2[nSearchIndex] + nStartGapX;

                        if (nXPos < 0)
                            nXPos = 0;

                        if (nXPos > nWidth)
                            nXPos = nWidth;

                        m_stResultData[nYPos].dWidth_X2 = nXPos;

                        nBeforeLineCenter = (nStartGapX + nTempX1[nSearchIndex] + ((nTempX2[nSearchIndex] - nTempX1[nSearchIndex]) / 2));

                    }

                    //////////////////////////////////////////////////////////////////////////////////////////////
                    // 폭 계산

                    if (m_stResultData[nYPos].dWidth_X1 != 0 && m_stResultData[nYPos].dWidth_X2 != 0)
                    {
                        m_stResultData[nYPos].dWidth = (m_stResultData[nYPos].dWidth_X2 - m_stResultData[nYPos].dWidth_X1) * m_fCalib_X;

                        if (m_stResultData[nYPos].dWidth == 0)
                        {
                            m_stResultData[nYPos].dWidth = 1 * m_fCalib_X;
                        }

                        if (m_stResultData[nYPos].dWidth > dHighValue)
                            dHighValue = m_stResultData[nYPos].dWidth;

                        if (m_stResultData[nYPos].dWidth < dLowValue)
                            dLowValue = m_stResultData[nYPos].dWidth;

                        dSum += m_stResultData[nYPos].dWidth;

                        nSearchCount++;
                    }
                }

                m_stResultDataAvg.dLowWidth = dLowValue;
                m_stResultDataAvg.dHighWidth = dHighValue;
                m_stResultDataAvg.dMeanWidth = (dSum / nSearchCount);

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;
            }

            return bResult;
        }

        /**
    *	@author			김장호
    * 	@date			2015. 04. 29
    *
    *	@func			Calculate_Height() 
    *	@para		    nCamIndex     : Camera Index
    *	                nBlobIndex    : Blob Index
    *	                enumViewType  : View Type
    *	@return			bool          : 처리 결과
    *	@description	측정된 폭 안에서 최대 높이 측정
   */
        public bool Calculate_Height(CogImage16Grey cog_image)
        {
            bool bResult = true;

            int i = 0;
            int x;
            int nIndex1, nIndex2;
            int nStartX, nEndX;
            ushort wTopValue = 0;
            ushort wTopCenterValue = 0;
            int nTopIndex = -1;
            int nCenterX = 0;

            int nSearchCount = 0;
            double dLowValue = 1000;
            double dHighValue = 0;
            double dSum = 0;

            long nLowHeightZeroValue = 65535;
            long nHighHeightZeroValue = 0;
            long nHeightZeroTemp = 0;
            long nHeightZeroSum = 0;
            long nHeightZeroSumCount = 0;

            long nHeightZeroValue = 0;

            double dHeightOffset = 0;
   
            //int nGap = CxGlobalVariable.m_stToleranceParam[nCamIndex, nBlobIndex].nHeightZeroGap;
            //int HeightZeroWidth = CxGlobalVariable.m_stToleranceParam[nCamIndex, nBlobIndex].nHeightZero_Width;

            int nWidth = cog_image.Width;
            int nHeight = cog_image.Height;
            //byte[] byImage = new byte[m_nImageWidth * m_nImageHeight];

            try
            {
                GetRawImage_16Grey(cog_image, ref m_wImage);


                int nStartGapX = (int)((CogRectangleAffine)m_RegionRect).CenterX - (int)((CogRectangleAffine)m_RegionRect).SideXLength / 2;

                if (nStartGapX < 0)
                    nStartGapX = 0;

                //int nEndGapX = nStartGapX + nWidth;
                int nEndGapX = (int)((CogRectangleAffine)m_RegionRect).CenterX + (int)((CogRectangleAffine)m_RegionRect).SideXLength / 2;

                if (nEndGapX > m_nImageWidth)
                    nEndGapX = m_nImageWidth;

                int nStartGapY = (int)((CogRectangleAffine)m_RegionRect).CenterY - (int)((CogRectangleAffine)m_RegionRect).SideYLength / 2;

                if (nStartGapY < 0)
                    nStartGapY = 0;

                //int nEndGapY = nStartGapY + nHeight;
                int nEndGapY = (int)((CogRectangleAffine)m_RegionRect).CenterY + (int)((CogRectangleAffine)m_RegionRect).SideYLength / 2;

                if (nEndGapY > m_nImageHeight)
                    nEndGapY = m_nImageHeight;

                ////////////////////////////////////////////////////////

                for (i = nStartGapY; i < nEndGapY; i++)
                {
                    if (m_stResultData[i].dWidth == 0)
                    {
                        continue;
                    }

                    nTopIndex = -1;
                    wTopValue = 0;

                    nIndex1 = i * nWidth;

                    nStartX = (int)m_stResultData[i].dWidth_X1;
                    nEndX = (int)m_stResultData[i].dWidth_X2;

                    if (nStartX == nEndX)
                    {
                        nEndX += 1;
                    }

                    /////////////////////////////////////////////////////////////////
                    // 찾은 너비에서 가장 높은 위치 검색

                    for (x = nStartX; x < nEndX; x++)
                    {
                        nIndex2 = nIndex1 + x;

                        if (m_wImage[nIndex2] > wTopValue && m_wImage[nIndex2] <= m_nHeightMaxValue)
                        {
                            nTopIndex = x;
                            wTopValue = m_wImage[nIndex2];
                        }
                    }

                    if (nTopIndex != -1)
                    {
                        /////////////////////////////////////////////////////////////////
                        // 가장 높은 위치를 기준으로 바닥면의 값 자동 검색
                        // 바닥면은 설정된 영역의 평균값 적용

                        nStartX = nTopIndex + m_nGap;
                        nEndX = nTopIndex + m_nGap + m_nHeightZeroWidth;

                        nHeightZeroValue = 0;
                        nHeightZeroTemp = 0;
                        nHeightZeroSumCount = 0;

                        for (x = nStartX; x < nEndX; x++)
                        {
                            if (x >= nWidth)
                            {
                                continue;
                            }

                            nIndex2 = nIndex1 + x;

                            if ((m_wImage[nIndex2] < (wTopValue / 2)) || m_wImage[nIndex2] <= 0)
                            {
                                continue;
                            }

                            nHeightZeroTemp += m_wImage[nIndex2];
                            nHeightZeroSumCount++;
                        }

                        if (nHeightZeroSumCount > 0)
                        {
                            nHeightZeroValue = nHeightZeroTemp / nHeightZeroSumCount;
                        }

                        if (nHeightZeroValue <= 0)
                        {
                            nHeightZeroValue = m_nHeightZeroFixValue;
                        }

                        if (nHeightZeroValue > nHighHeightZeroValue)
                            nHighHeightZeroValue = nHeightZeroValue;

                        if (nHeightZeroValue < nLowHeightZeroValue)
                            nLowHeightZeroValue = nHeightZeroValue;

                        nHeightZeroSum += nHeightZeroValue;

                        /////////////////////////////////////////////////////////////////
                        // 높이 계산

                        if (m_bAutoSearch_Zero == false)
                        {
                            nHeightZeroValue = m_nHeightZeroFixValue;
                        }

                        m_stResultData[i].dHeight_X = nTopIndex;

                        m_stResultData[i].dHeight = ((wTopValue - nHeightZeroValue) * m_fCalib_Y) + dHeightOffset;

                        //nCenterX = (int)(m_stResultData[i].dWidth_X1 + Math.Truncate(((m_stResultData[i].dWidth_X2 - m_stResultData[i].dWidth_X1) / 2) - 1));
                        nCenterX = (int)(m_stResultData[i].dWidth_X1 + ((m_stResultData[i].dWidth_X2 - m_stResultData[i].dWidth_X1) / 2));

                        nIndex2 = nIndex1 + nCenterX;

                        wTopCenterValue = 0;
                        wTopCenterValue += m_wImage[nIndex2];
                        wTopCenterValue += m_wImage[nIndex2 - 1];
                        wTopCenterValue += m_wImage[nIndex2 + 1];

                        wTopCenterValue = (ushort)(wTopCenterValue / 3);

                        m_stResultData[i].dCenterHeight = ((wTopCenterValue - nHeightZeroValue) * m_fCalib_Y) + dHeightOffset;

                        if (m_stResultData[i].dCenterHeight <= 0)
                        {
                            m_stResultData[i].dCenterHeight = ((wTopValue - nHeightZeroValue) * m_fCalib_Y) + dHeightOffset;
                        }

                        if (m_stResultData[i].dHeight > dHighValue)
                            dHighValue = m_stResultData[i].dHeight;

                        if (m_stResultData[i].dHeight < dLowValue)
                            dLowValue = m_stResultData[i].dHeight;

                        dSum += m_stResultData[i].dHeight;

                        nSearchCount++;
                    }
                }

                if (dHighValue == 0)
                {
                    dHighValue = dLowValue;
                }

                m_stResultDataAvg.dLowHeight = dLowValue;
                m_stResultDataAvg.dHighHeight = dHighValue;
                m_stResultDataAvg.dMeanHeight = (dSum / nSearchCount);

                m_stResultDataAvg.nLowHeightZero = nLowHeightZeroValue;
                m_stResultDataAvg.nHighHeightZero = nHighHeightZeroValue;
                m_stResultDataAvg.nMeanHeightZero = (nHeightZeroSum / nSearchCount);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                bResult = false;
            }

            return bResult;
        }

        public bool DecisionTolerance(CogDisplay display)
        {
            bool bNG_Height = true;

            int nStartX = (int)((CogRectangleAffine)m_RegionRect).CenterX - (int)((CogRectangleAffine)m_RegionRect).SideXLength / 2;

            if (nStartX < 0)
                nStartX = 0;

            int nEndX = (int)((CogRectangleAffine)m_RegionRect).CenterX + (int)((CogRectangleAffine)m_RegionRect).SideXLength / 2;

            if (nEndX > m_nImageWidth)
                nEndX = m_nImageWidth;

            int nStartY = (int)((CogRectangleAffine)m_RegionRect).CenterY - (int)((CogRectangleAffine)m_RegionRect).SideYLength / 2;

            if (nStartY < 0)
                nStartY = 0;

            int nEndY = (int)((CogRectangleAffine)m_RegionRect).CenterY + (int)((CogRectangleAffine)m_RegionRect).SideYLength / 2;

            if (nEndY > m_nImageHeight)
                nEndY = m_nImageHeight;

            ////////////////////////////////////////////////////////
            //////////////////////////////////////////////////////////////////////////////////////
            // 높이 Tolerance 계산

            int nRegionStart = 0;
            int nRegionHeight = 0;

            int nNGIndex = 0;
            double dMinValue_NG = 1000;
            double dMaxValue_NG = 0;

            nRegionStart = 0;
            nNGIndex = 0;

            double dMinHeight = m_fToleranceHeightMin;
            double dMaxHeight = m_fToleranceHeightMax;

            int nHeightMinThickness = 10; //임시

            int y = 0;
            for (y = nStartY; y < nEndY; y++)
            {
                if (m_stResultData[y].dHeight < dMinHeight || m_stResultData[y].dHeight > dMaxHeight)
                {
                    if (nRegionStart == 0)
                    {
                        nRegionStart = y;

                        dMinValue_NG = 1000;
                        dMaxValue_NG = -1000;

                        if (m_stResultData[y].dHeight > dMaxValue_NG)
                            dMaxValue_NG = m_stResultData[y].dHeight;

                        if (m_stResultData[y].dHeight < dMinValue_NG)
                            dMinValue_NG = m_stResultData[y].dHeight;
                    }
                    else
                    {
                        if (m_stResultData[y].dHeight > dMaxValue_NG)
                            dMaxValue_NG = m_stResultData[y].dHeight;

                        if (m_stResultData[y].dHeight < dMinValue_NG)
                            dMinValue_NG = m_stResultData[y].dHeight;
                    }
                }
                else
                {
                    if (nRegionStart != 0)
                    {
                        nRegionHeight = (y - nRegionStart);

                        if (nRegionHeight <= 0)
                            nRegionHeight = 1;

                        if (nRegionHeight >= nHeightMinThickness)
                        {
                            //if (bNG_Height == false)
                            //    nResult += 4;

                            bNG_Height = false;
                            nNGIndex++;

                            CogRectangleAffine rect = new CogRectangleAffine(m_RegionRect);
                            rect.CenterY = nRegionStart + (nRegionHeight / 2);
                            rect.SideXLength = m_RegionRect.SideXLength / 2;
                            rect.SideYLength = nRegionHeight;
                            rect.Color = CogColorConstants.Red;

                            display.StaticGraphics.Add(rect, null);

                            //if (enumViewType == ENUM_VIEW_TYPE.VIEW_MAIN)
                            //{
                            //    m_xCogDisplay_InspectResult.DrawRectangleArea(dCX, (nRegionStart + (nRegionHeight / 2)), dWidth / 2, nRegionHeight, 0, 0, ENUM_COG_COLOR.Red);

                            //    strMsg = string.Format("Height NG {0:D} - Low = {1:F3} mm , High = {2:F3} mm , Thickness = {3:D}", nNGIndex, dMinValue_NG, dMaxValue_NG, nRegionHeight);
                            //    m_MainDlg.SetLogMessage(ENUM_MSG_TYPE.MSG_ALARM, strMsg);
                            //    m_MainDlg.SetLogMessage(ENUM_MSG_TYPE.MSG_TRACE, strMsg);
                            //}
                            //else if (enumViewType == ENUM_VIEW_TYPE.VIEW_SETUP)
                            //{
                            //    m_xCogDisplay_Setup_InspectResult.DrawRectangleArea(dCX, (nRegionStart + (nRegionHeight / 2)), dWidth / 2, nRegionHeight, 0, 0, ENUM_COG_COLOR.Red);

                            //    strMsg = string.Format("Height NG {0:D} - Low = {1:F3} mm , High = {2:F3} mm , Thickness = {3:D}", nNGIndex, dMinValue_NG, dMaxValue_NG, nRegionHeight);
                            //    m_MainDlg.ModelSettingDlg.SetLogMessage(ENUM_MSG_TYPE.MSG_ALARM, strMsg);
                            //}
                        }

                        nRegionStart = 0;
                    }
                }
            }

            if (nRegionStart != 0)
            {
                nRegionHeight = (y - nRegionStart - 1);

                if (nRegionHeight <= 0)
                    nRegionHeight = 1;

                if (nRegionHeight >= nHeightMinThickness)
                {
                    //if (bNG_Height == false)
                    //    nResult += 4;

                    bNG_Height = false;
                    nNGIndex++;

                    CogRectangleAffine rect = new CogRectangleAffine(m_RegionRect);
                    rect.CenterY = nRegionStart + (nRegionHeight / 2);
                    rect.SideXLength = m_RegionRect.SideXLength / 2;
                    rect.SideYLength = nRegionHeight;
                    rect.Color = CogColorConstants.Red;

                    display.StaticGraphics.Add(rect, null);

                    //if (enumViewType == ENUM_VIEW_TYPE.VIEW_MAIN)
                    //{
                    //    m_xCogDisplay_InspectResult.DrawRectangleArea(dCX, (nRegionStart + (nRegionHeight / 2)), dWidth / 2, nRegionHeight, 0, 0, ENUM_COG_COLOR.Red);

                    //    strMsg = string.Format("Height NG {0:D} - Low = {1:F3} mm , High = {2:F3} mm , Thickness = {3:D}", nNGIndex, dMinValue_NG, dMaxValue_NG, nRegionHeight);
                    //    m_MainDlg.SetLogMessage(ENUM_MSG_TYPE.MSG_ALARM, strMsg);
                    //    m_MainDlg.SetLogMessage(ENUM_MSG_TYPE.MSG_TRACE, strMsg);
                    //}
                    //else if (enumViewType == ENUM_VIEW_TYPE.VIEW_SETUP)
                    //{
                    //    m_xCogDisplay_Setup_InspectResult.DrawRectangleArea(dCX, (nRegionStart + (nRegionHeight / 2)), dWidth / 2, nRegionHeight, 0, 0, ENUM_COG_COLOR.Red);

                    //    strMsg = string.Format("Height NG {0:D} - Low = {1:F3} mm , High = {2:F3} mm , Thickness = {3:D}", nNGIndex, dMinValue_NG, dMaxValue_NG, nRegionHeight);
                    //    m_MainDlg.ModelSettingDlg.SetLogMessage(ENUM_MSG_TYPE.MSG_ALARM, strMsg);
                    //}
                }

                nRegionStart = 0;
            }

            return bNG_Height;
        }





        public void Filtering_MaxHeight(CogImage16Grey cogImage)
        {
            GetRawImage_16Grey(cogImage, ref m_wImage);

            ////////////////////////////////////////////////////////
            int nIndex1, nIndex2;
            for (int y = 0; y < cogImage.Height; y++)
            {
                nIndex1 = y * cogImage.Width;

                for (int x = 0; x < cogImage.Width; x++)
                {
                    nIndex2 = nIndex1 + x;

                    if (m_wImage[nIndex2] < m_nHeightZeroFixValue || m_wImage[nIndex2] > m_nHeightMaxValue)
                    {
                       m_wImage[nIndex2] = 0;
                    }
                }
            }

            ICogImage16RootBuffer m_CogImageRoot;
            m_CogImageRoot = new CogImage16Root();

            m_CogImageRoot.Initialize(cogImage.Width, cogImage.Height, Marshal.UnsafeAddrOfPinnedArrayElement(m_wImage, 0), cogImage.Width, null);

            m_FilterdImage.SetRoot(m_CogImageRoot);

        }

        public override bool Run(ICogImage cogImage, CogDisplay display)
        {
            bool bResult = true;
            CogGraphicLabel label = new CogGraphicLabel();
            label.Alignment = CogGraphicLabelAlignmentConstants.TopLeft;

            if (m_bUse == false)
            {
                return true;
            }

            if (cogImage == null)
            {
                return false;
            }

            if (cogImage.ToString() != "Cognex.VisionPro.CogImage16Grey")
            {
                return false;
            }

            m_fDistFromOriginX = 0;
            m_fDistFromOriginY = 0;


            // 일정높이 이상은 모두 필터링
            Filtering_MaxHeight((CogImage16Grey)cogImage);


            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            // Fixture값 적용
            //base.Run(cogImage, display);
            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            m_BlobTool.m_RegionRect = m_RegionRect;
            m_BlobTool.m_nThreshold = m_nThBlob;
            m_BlobTool.m_nMinArea = m_nBlobMin;
            m_BlobTool.m_nMaxArea = m_nBlobMax;
            m_BlobTool.m_nConnectivityMin = m_nBlobConnetivityMin;

            m_BlobTool.m_nMorphologyCount = m_nBlobMorpology;
            //m_BlobTool.m_nMorphologyDilate = m_nBlobMorpologyDilate;

            if (m_BlobTool.Run(m_FilterdImage, display) == false)
            {
                label.X = 20;
                label.Y = 20;
                label.Text = "[NG] Blob condition!";
                label.Color = CogColorConstants.Red;

                display.StaticGraphics.Add(label, null);

                CogRectangleAffine r = new CogRectangleAffine(m_RegionRect);
                r.Color = CogColorConstants.Red;
                display.StaticGraphics.Add(r, null);


                return false;
            }

            double fHeight = m_RegionRect.SideYLength;

            if (fHeight > m_FilterdImage.Height)
            {
                fHeight = m_FilterdImage.Height;
            }

            // action 20190402
            //if( m_BlobTool.m_LargestHeight < fHeight-4)
            //{
            //    label.X = 20;
            //    label.Y = 20;
            //    label.Text = "[NG] Sealer!";
            //    label.Color = CogColorConstants.Red;


            //    display.StaticGraphics.Add(label, null);

            //    CogRectangleAffine r = new CogRectangleAffine(m_RegionRect);
            //    r.Color = CogColorConstants.Red;
            //    display.StaticGraphics.Add(r, null);

            //    return false;
            //}


            //if (Calculate_Width(m_BlobTool.Get_BlobResultImage()) == false)
            //{
            //    label.X = 20;
            //    label.Y = 20;
            //    label.Text = "Failed to Calculate Width!";
            //    label.Color = CogColorConstants.Red;

            //    display.StaticGraphics.Add(label, null);

            //    return false;
            //}

            //if (Calculate_Height((CogImage16Grey)cogImage) == false)
            //{
            //    label.X = 20;
            //    label.Y = 20;
            //    label.Text = "Failed to Calculate Height!";
            //    label.Color = CogColorConstants.Red;

            //    display.StaticGraphics.Add(label, null);

            //    return false;
            //}

            //DecisionTolerance(display);






            return bResult;
        }



    }
}
