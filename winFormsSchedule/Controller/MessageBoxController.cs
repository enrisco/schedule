using System.Windows.Forms;

namespace winFormsSchedule.Controller
{
    class MessageBoxController
    {
        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static DialogResult ShowYesNo(string message)
        {
            return MessageBox.Show(message, "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
        }

        public static void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
