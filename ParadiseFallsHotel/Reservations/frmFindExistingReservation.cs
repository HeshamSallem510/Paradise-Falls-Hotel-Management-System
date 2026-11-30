using ParadiseFalls.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParadiseFalls.Reservations
{
    public partial class frmFindExistingReservation : Form
    {
        public frmFindExistingReservation()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (!clsUtility.ValidateEmptyTextBox(txtReservationNumber, errorProvider1))
            {
                return;
            }

            clsReservation Reservation = await clsReservation.FindAsync(txtReservationNumber.Text.Trim());

            if (Reservation != null)
            {
                frmModifyExistingReservation frm = new frmModifyExistingReservation(Reservation);
                frm.ShowDialog();
                this.Close();
            }
        }

        private void txtReservationNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsUtility.HandleNumberEntering(sender, e);
        }
    }
}
