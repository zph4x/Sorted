using System;
using System.Windows.Forms;
using System.IO;
using System.Threading;

namespace Sorted.UI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            // Global Exception Handler Scaffold
            System.Windows.Forms.Application.ThreadException += new ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            try
            {
                System.Windows.Forms.Application.Run(new Sorted.UI.Views.SortEditor());
            }
            catch (Exception ex)
            {
                LogException(ex);
                MessageBox.Show("A fatal error occurred. Check error.log for details.", "Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            LogException(e.Exception);
            MessageBox.Show("An unexpected error occurred. " + e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            LogException(e.ExceptionObject as Exception);
            // This is likely terminal
        }

        static void LogException(Exception ex)
        {
            try 
            {
                File.AppendAllText("error.log", DateTime.Now + ": " + ex.ToString() + Environment.NewLine);
            }
            catch 
            {
                // If logging fails, we can't do much.
            }
        }
    }
}
