using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

using Cognex.VisionPro;

namespace FAVIS
{
    public class CInspect_HoleDistance : CInspect
    {
        public double m_fMasterDistance;            // 마스터 바디의 홀 간격
        public double m_fCamShift_X;                   // 카메라간 X 편차
        public double m_fCamShift_Y;                   // 카메라간 Y 간격

        public PointF m_Origin_LH = new PointF(); 
        public PointF m_Origin_RH = new PointF();

        public double m_Calib_LH;   
        public double m_Calib_RH;

        public PointF m_HoleResult_LH = new PointF();   // 패턴찾은 결과
        public PointF m_HoleResult_RH = new PointF();   // 패턴찾은 결과

        public double m_fResult_HoleDistance;

        public CInspect_HoleDistance()
        {
            m_bUse = true;
        }


        public CInspect_HoleDistance(string strName)
        {
            m_bUse = true;

            m_strInspect = strName;
        }


        public override void LoadParam()
        {
            // 베이스 클래스 먼저 실행
            base.LoadParam();

            // 필요한 부분 추가 로딩
            string szResult = m_IniFile.ReadValue("CAM_OFFSET", "X");
            if (szResult != "")
            {
                m_fCamShift_X = Convert.ToDouble(szResult);
            }

            szResult = m_IniFile.ReadValue("CAM_OFFSET", "Y");
            if (szResult != "")
            {
                m_fCamShift_Y = Convert.ToDouble(szResult);
            }
     
        }

        public override void SaveParam()
        {
            // 베이스 클래스 먼저 실행
            base.SaveParam();

            // 필요한 부분 추가 로딩
            m_IniFile.WriteValue("CAM_OFFSET", "X", Convert.ToString(m_fCamShift_X));
            m_IniFile.WriteValue("CAM_OFFSET", "Y", Convert.ToString(m_fCamShift_Y));

        }

        
        public bool SetZeroBody(PointF posL, PointF PosR)
        {
            
            if (m_fMasterDistance == 0)
            {
                MessageBox.Show("No Master distance!");
                return false;
            }

            if (m_Calib_LH == 0 || m_Calib_RH == 0)
            {
                MessageBox.Show("No Calibration data!");
                return false;
            }

            m_Origin_LH = posL;
            m_Origin_RH = PosR;

#if false
            double LH_Y = (CONSTANT.RES_Y - m_Origin_LH.Y) * m_Calib_LH;
            double RH_Y = m_Origin_RH.Y * m_Calib_RH;

            // 마스터 바디가 진행방향과 수평하다고 가정하고.. (카메라LH 기준으로 쉬프트 량만 계산)
            m_fCamDist_Y = m_fMasterDistance - LH_Y - RH_Y;                                     //카메라간 간격(Y) 구해놓음
            m_fCamDist_X = (m_Origin_LH.X * m_Calib_LH) - (m_Origin_RH.X * m_Calib_RH);         // 카메라 X편차 구해놓음(카메라LH 기준)
#else
            //double LH_X = (CONSTANT.RES_X - m_Origin_LH.X) * m_Calib_LH;
            double LH_X = (CONSTANT.RES_X - m_Origin_LH.X) * m_Calib_LH;
            double RH_X = m_Origin_RH.X * m_Calib_RH;

            // 마스터 바디가 똑바르다고 가정하고.. (카메라LH 기준으로 쉬프트 량 계산)
            m_fCamShift_X = m_fMasterDistance - LH_X - RH_X;                                     //카메라간 간격(X) 구해놓음
            m_fCamShift_Y = (m_Origin_LH.Y * m_Calib_LH) - (m_Origin_RH.Y * m_Calib_RH);         // 카메라 Y편차 구해놓음(카메라LH 기준)
#endif

            return true;
        }


        public override bool Run(ICogImage input_image = null)
        {
            if (m_Calib_LH == 0 || m_Calib_RH == 0)
            {
                return false;
            }

            bool bRet = true;
            double sx, sy, ex, ey;

            sx = m_HoleResult_LH.X * m_Calib_LH;
            sy = m_HoleResult_LH.Y * m_Calib_LH;

            ex = (CONSTANT.RES_X * m_Calib_LH) + (m_HoleResult_RH.X * m_Calib_RH) + m_fCamShift_X;
            ey = (m_HoleResult_RH.Y * m_Calib_RH) + m_fCamShift_Y;

            m_fResult_HoleDistance = Math.Sqrt(Math.Pow(sx - ex, 2) + Math.Pow(sy - ey, 2));


            m_Display.InteractiveGraphics.Clear();
            m_Display.StaticGraphics.Clear();

            CogGraphicLabel label = new CogGraphicLabel();

            label.X = 100;
            label.Y = 100;
            label.Text = "Hole Distance = " + m_fResult_HoleDistance.ToString("0.000");

            m_Display.StaticGraphics.Add(label, null);


            return bRet; 
        }

    }
}
