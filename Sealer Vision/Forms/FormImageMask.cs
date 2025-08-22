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
    public partial class FormImageMask : Form
    {
        
        public FormImageMask()
        {
            InitializeComponent();
        }

        private void FormImageMask_Load(object sender, EventArgs e)
        {
            Program.MainForm.m_frmSetup.m_bApplyMask = false;
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            Program.MainForm.m_frmSetup.m_bApplyMask = true;
            this.Close();
        }

        private void cogImageMaskEditV2_Load(object sender, EventArgs e)
        {

        }
    }
}
