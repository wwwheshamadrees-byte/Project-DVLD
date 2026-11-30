using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusnessLayer;

namespace Project_DVLD
{
    public partial class frmListApplicationType : Form
    {

        private static DataTable _dtAllApplicationTypes;


    

        public frmListApplicationType()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frm = new frmEditApplicationType(Convert.ToInt32(dgvApplicationType.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void frmListApplicationType_Load(object sender, EventArgs e)
        {
            _dtAllApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvApplicationType.DataSource = _dtAllApplicationTypes;

            lblRecordsCount.Text = dgvApplicationType.Rows.Count.ToString();

            if (dgvApplicationType.Rows.Count > 0)
            {
                dgvApplicationType.Columns[0].HeaderText = "ID";
                dgvApplicationType.Columns[0].Width = 110;
                dgvApplicationType.Columns[1].HeaderText = "Title";
                dgvApplicationType.Columns[1].Width = 350;
                dgvApplicationType.Columns[2].HeaderText = "Fees";
                dgvApplicationType.Columns[2].Width = 100;
            }
        }
    }
}
