using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace FAVIS
{
    interface IDataBase
    {
        string m_strConnectingString { get; set; }

        bool Open();

        void Close();

        string ExcuteQuery(string strQuery, DataGridView view = null);


     }
}
