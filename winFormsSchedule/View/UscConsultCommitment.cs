using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using winFormsSchedule.Controller;
using winFormsSchedule.Model;

namespace winFormsSchedule.View
{
    public partial class UscConsultCommitment : UserControl
    {
        List<Commitment> commitments;

        public UscConsultCommitment()
        {
            InitializeComponent();
        }

        public void LoadCommitments()
        {
            tlpPanel.Controls.Clear();
            tlpPanel.RowStyles.Clear();
            tlpPanel.RowCount = 0;

            commitments = DatabaseController.SelectCommitment();

            DateTime? actualDay = null;

            foreach (var commitment in commitments)
            {
                if (actualDay == null || commitment.TimeDate.Date != actualDay.Value.Date)
                {
                    actualDay = commitment.TimeDate.Date;

                    AddDayLabel(actualDay.Value.ToLongDateString());
                }

                AddCommitment(new UscCommitmentTable(commitment));
            }
        }

        private void AddDayLabel(string day)
        {
            int rowIndex = tlpPanel.RowCount;
            tlpPanel.RowCount += 1;

            tlpPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            Label lbl = new Label();
            lbl.Text = day;
            lbl.Font = new Font(lbl.Font.FontFamily, 12, FontStyle.Bold);
            lbl.Anchor = AnchorStyles.Top;
            lbl.AutoSize = true;
            lbl.Margin = new Padding(0, 13, 0, 13);

            tlpPanel.Controls.Add(lbl, 0, rowIndex);
        }

        private void AddCommitment(UscCommitmentTable commitment)
        {
            int rowIndex = tlpPanel.RowCount;
            tlpPanel.RowCount += 1;

            tlpPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            commitment.Dock = DockStyle.Fill;

            tlpPanel.Controls.Add(commitment, 0, rowIndex);
        }
    }
}
