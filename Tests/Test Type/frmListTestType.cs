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
    public partial class frmListTestType : Form
    {
        private static DataTable _dtAllTestTypes;
        public frmListTestType()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmListTestType_Load(object sender, EventArgs e)
        {
            _dtAllTestTypes = clsTestType.GetAllTestTypes();

            dgvTestType.DataSource = _dtAllTestTypes;

            lblRecordsCount.Text = dgvTestType.Rows.Count.ToString();

            if (dgvTestType.Rows.Count > 0)
            {

                dgvTestType.Columns[0].HeaderText = "ID";
                dgvTestType.Columns[0].Width = 80;
                dgvTestType.Columns[1].HeaderText = "Title";
                dgvTestType.Columns[1].Width = 170;
                dgvTestType.Columns[2].HeaderText = "Description";
                dgvTestType.Columns[2].Width = 350;
                dgvTestType.Columns[3].HeaderText = "Fees";
                dgvTestType.Columns[3].Width = 100;

            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditTestType frm = new frmEditTestType(Convert.ToInt32(dgvTestType.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }
    }
}
