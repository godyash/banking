using System.Windows.Forms;
using CSharpBankingSystem;

namespace CSharpBankingSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            MessageBox.Show(
                $"Error: {e.Exception.Message}\n\nDetails:\n{e.Exception.StackTrace}",
                "NovaBank Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        };

        try
        {
            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Startup Error: {ex.Message}\n\nDetails:\n{ex.StackTrace}",
                "NovaBank Startup Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}