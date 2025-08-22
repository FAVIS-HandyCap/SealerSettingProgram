using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cognex.VisionPro;
using System.Collections;

namespace FAVIS
{
    class CInspect_Sealer : CInspect
    {
        public int m_nOverflow;
        public double m_fNgPercent;

        public CInspect_Sealer()
        {
            m_bUse = true;
        }

        public CInspect_Sealer(string strName)
        {
            m_bUse = true;

            m_strInspect = strName;
        }

        public override void LoadParam()
        {
            // 베이스 클래스 먼저 실행
            base.LoadParam();

            // 필요한 부분 추가 로딩
            string szResult = m_IniFile.ReadValue("FRAME_COUNT", "Overflow");
            if (szResult != "")
            {
                m_nOverflow = Convert.ToInt16(szResult);
            }
            else
            {
                m_nOverflow = 50;
            }

            szResult = m_IniFile.ReadValue("FRAME_COUNT", "NgPercent");
            if (szResult != "")
            {
                m_fNgPercent = Convert.ToDouble(szResult);
            }
            else
            {
                m_fNgPercent = 0;
            }

        }

        public override void SaveParam()
        {
            // 베이스 클래스 먼저 실행
            base.SaveParam();

            // 필요한 부분 추가 로딩
            m_IniFile.WriteValue("FRAME_COUNT", "Overflow", Convert.ToString(m_nOverflow));
            m_IniFile.WriteValue("FRAME_COUNT", "NgPercent", Convert.ToString(m_fNgPercent));

        }

        // Override : Grab & 검사 => 받은 영상으로 검사
        public override bool Run(ICogImage input_image = null)
        {
            bool bResult = true;

            IEnumerator new_ieum = m_ToolList.GetEnumerator();

            for (int k = 0; k < m_ToolList.Count; k++)
            {
                new_ieum.MoveNext();

                CTool tool = (CTool)new_ieum.Current;

                bResult = tool.Run(input_image, m_Display) & bResult;
            }

 
            return bResult;
        }

    }
}
