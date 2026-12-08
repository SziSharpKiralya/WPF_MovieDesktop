using System;
using System.Collections.Generic;
using System.Text;

namespace WPF_MovieDesktop
{
    public class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--stat")
            {
                // Run the application without GUI
                Console.WriteLine("Running in console mode...");
                MovieStats.Run();
            }
            else
            {
                // Run the WPF application
                var app = new App();
                app.InitializeComponent();
                app.Run();
            }
        }
    }
}
