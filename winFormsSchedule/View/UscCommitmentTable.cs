using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using winFormsSchedule.Model;

namespace winFormsSchedule.View
{
    public partial class UscCommitmentTable : UserControl
    {
        public UscCommitmentTable(Commitment commitment)
        {
            InitializeComponent();

            lblTime.Text = commitment.TimeDate.ToShortTimeString();
            lblTitle.Text = commitment.Title;
            lblDescription.Text = commitment.Descr;
        }
    }
}
