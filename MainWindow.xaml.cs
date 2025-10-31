using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;

namespace ProcessDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void BtnNotepad_Click(object sender, RoutedEventArgs e)
        {
            var p = Process.Start("notepad.exe");
            await Task.Delay(3000);
            if (!p.HasExited) p.Kill();
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            Task.Run(() =>
            {
                Dispatcher.Invoke(() => textBox.Text = "Обновлено из потока");
            });
        }

        private void BtnCmd_Click(object sender, RoutedEventArgs e)
        {
            var psi = new ProcessStartInfo("cmd.exe")
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            var proc = Process.Start(psi);
            proc.StandardInput.WriteLine("dir");
            string output = proc.StandardOutput.ReadToEnd();
            Dispatcher.Invoke(() => textBox.Text = output);
        }
    }
}
