
using Library_Management_System.user;
using Library_Management_System.admin;
using System;
using System.Windows.Forms;

namespace Library_Management_System.user
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormLogin());
        }
    }
}
