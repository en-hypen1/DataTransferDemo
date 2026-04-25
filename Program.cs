using System;
using System.Windows.Forms;

namespace DataTransferDemo
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Shtojmë disa përdorues të paracaktuar për demo
           /* UserSession.AllUsers.Add(new User
            {
                Id = 1,
                Emri = "John",
                Mbiemri = "Doe",
                Email = "john.doe@example.com",
                Mosha = 28,
                Profesioni = "Software Engineer",
                NgjyraPreferuar = "🔵 Blu",
                DataRegjistrimit = DateTime.Now.AddDays(-5)
            });

            UserSession.AllUsers.Add(new User
            {
                Id = 2,
                Emri = "Jane",
                Mbiemri = "Smith",
                Email = "jane.smith@example.com",
                Mosha = 25,
                Profesioni = "UX Designer",
                NgjyraPreferuar = "🟣 Vjollce",
                DataRegjistrimit = DateTime.Now.AddDays(-3)
            });*/

            Application.Run(new MainForm());
        }
    }
}