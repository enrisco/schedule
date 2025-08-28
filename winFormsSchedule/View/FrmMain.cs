namespace winFormsSchedule
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();

            lblAddCommitment.MouseEnter += OnMainLabelsMouseEnter;
            lblConsultCommitment.MouseEnter += OnMainLabelsMouseEnter;

            lblAddCommitment.MouseClick += OnMainLabelClicked;
            lblConsultCommitment.MouseClick += OnMainLabelClicked;

            lblAddCommitment.MouseLeave += OnMainLabelMouseLeaves;
            lblConsultCommitment.MouseLeave += OnMainLabelMouseLeaves;
        }

        private void OnMainLabelsMouseEnter(object? sender, EventArgs e)
        {
            Label l = (Label)sender;

            if (l.ForeColor != Color.FromName("Gold"))
                l.ForeColor = Color.FromName("Khaki");
        }

        private void OnMainLabelClicked(object? sender, MouseEventArgs e)
        {
            if((Label)sender == lblAddCommitment)
            {
                lblConsultCommitment.ForeColor = Color.FromName("White");
                lblAddCommitment.ForeColor = Color.FromName("Gold");

                RevealPanels(uscAddCommitment);
            }
            else
            {
                lblAddCommitment.ForeColor = Color.FromName("White");
                lblConsultCommitment.ForeColor = Color.FromName("Gold");

                uscConsultCommitment.LoadCommitments();
                RevealPanels(uscConsultCommitment);
            }
        }

        private void OnMainLabelMouseLeaves(object? sender, EventArgs e)
        {
            Label l = (Label)sender;

            if(l.ForeColor != Color.FromName("Gold"))
                l.ForeColor = Color.FromName("White");
        }

        private void RevealPanels(UserControl uc)
        {
            uscConsultCommitment.Visible = false;
            uscAddCommitment.Visible = false;

            uc.Visible = true;
        }
    }
}
