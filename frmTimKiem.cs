using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312741_NTTam_ChuDe3
{
    public partial class frmTimKiem : Form
    {
        public frmTimKiem()
        {
            InitializeComponent();
        }
        public DieuKientimKiem TimKiem { get; private set; }
        private void cboTimKiem_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblDieuKien.Text = cboDieuKien.Text + ":";
        }

        private void btnXacNhan_Click_1(object sender, EventArgs e)
        {
            TimKiem = new DieuKientimKiem();
            TimKiem.DieuKien = cboDieuKien.Text;
            TimKiem.DuLieu = txtDuLieu.Text;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
