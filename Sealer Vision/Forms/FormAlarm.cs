using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FAVIS
{
    public partial class FormAlarm : Form
    {
        public bool m_bOK;

        public FormAlarm()
        {
            InitializeComponent();

            m_bOK = false;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
  
            m_bOK = true;
            this.Close();
 

        }

        private void FormAlarm_Load(object sender, EventArgs e)
        {

        }

    }
}
