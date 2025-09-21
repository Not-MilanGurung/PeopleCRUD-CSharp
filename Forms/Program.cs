using Forms.Middleware;
using System.Runtime.CompilerServices;

namespace Forms
{
    internal static class Program
    {
        private static DatabaseConnection connection = new DatabaseConnection();
        private static RegisterForm registerForm = new RegisterForm();
        private static DataForm dataForm = new DataForm();
        public static RegisterForm RegisterForm { get { return registerForm; } }
        public static DataForm DataForm { get {return dataForm; } }
        public static DatabaseConnection Connection { get { return connection; } }
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Program.connection.connect();

            Application.Run(Program.RegisterForm);

            Program.connection.disconnect();
        }
    }
}