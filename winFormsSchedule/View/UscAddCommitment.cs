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
    public partial class UscAddCommitment : UserControl
    {
        public UscAddCommitment()
        {
            InitializeComponent();

            btnClear.Click += OnBtnClearClick;
            btnSave.Click += OnBtnSaveClick;
        }

        private void OnBtnSaveClick(object? sender, EventArgs e)
        {
            if (CheckIfIsValid())
            {
                DateTime dt = dtpDate.Value;

                Commitment commitment = new Commitment()
                {
                    Title = txbTitle.Text,
                    Descr = txbDescription.Text,
                    TimeDate = dt.Date.Add(dtpHour.Value.TimeOfDay)
                };

                DatabaseController.AddCommitment(commitment);

                MessageBoxController.ShowSuccess("Compromisso salvo com sucesso.");

                OnBtnClearClick(null, null);
            }
            else MessageBoxController.ShowError("Preencha o título e a descrição do compromisso.");
        }

        private bool CheckIfIsValid()
        {
            return !string.IsNullOrWhiteSpace(txbDescription.Text) && !string.IsNullOrWhiteSpace(txbTitle.Text);
        }

        private void OnBtnClearClick(object? sender, EventArgs e)
        {
            txbTitle.Clear();
            txbDescription.Clear();
            dtpHour.Value = DateTime.Now;
            dtpDate.Value = DateTime.Now;
        }
    }
}
