using System.Windows.Forms;

namespace MeetUsers
{
    static class FastMessageBox
    {
        public static void Show(string message, bool error = false)
        {
            if (!error)
                MessageBox.Show(message, "");
            else
                MessageBox.Show(message, "", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
