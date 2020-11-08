using System.Windows.Forms;

namespace MeetUsers
{
    static class FormTools
    {
        static internal void AddForm(Form newForm)
        {
            newForm.Show();
        }
        static internal void ChangeForm(Form newForm)
        {
            Form.ActiveForm.Hide();
            newForm.Show();
        }
    }
}
