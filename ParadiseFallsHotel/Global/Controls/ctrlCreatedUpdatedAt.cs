
namespace ParadiseFalls.Global.Controls
{
    public partial class ctrlCreatedUpdatedAt : UserControl
    {
        public ctrlCreatedUpdatedAt()
        {
            InitializeComponent();
        }

        internal void DisplayCreationUpdateInfo(clsCreationModificationInfo creationModificationInfo)
        {
            lblCreatedByUserID.Text = creationModificationInfo.CreatedByUserID.ToString();
            lblCreatedAt.Text = creationModificationInfo.CreatedAt.ToShortDateString();
            if (creationModificationInfo.UpdatedByUserID != -1)
                lblUpdatedByUserID.Text = creationModificationInfo.UpdatedByUserID.ToString();
            if (creationModificationInfo.UpdatedAt != null)
                lblUpdatedAt.Text = creationModificationInfo.UpdatedAt?.ToShortDateString();
        }
    }
}
