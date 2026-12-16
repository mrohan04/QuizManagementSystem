using System.Data.SqlClient;
using System.Windows.Forms;

namespace Quiz_Management_System
{
    internal static class FormHelpers
    {
        public static void ShowDialog(Form owner, Form child)
        {
            using (child)
            {
                child.ShowDialog(owner);
            }
        }

        public static SqlInfoMessageEventHandler CreateSqlInfoMessageHandler(string caption)
        {
            return (sender, args) =>
            {
                if (!string.IsNullOrWhiteSpace(args.Message))
                    MessageBox.Show(args.Message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
        }
    }
}
