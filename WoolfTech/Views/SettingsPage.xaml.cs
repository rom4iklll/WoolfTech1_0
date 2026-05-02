using System;
using System.Management;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Diagnostics;

namespace WoolfTech.Views
{
    /// <summary>
    /// Логика взаимодействия для SettingsPage.xaml
    /// </summary>
    public partial class SettingsPage : Page
    {
        int maxMemory = 0;
        public SettingsPage()
        {
            InitializeComponent();
            Ram();
            // Строка пути к корневой папке
            settingsPath.Text = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\.WoolfTech";
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void buttonPath_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = "explorer", Arguments = $"/n, /select, {settingsPath.Text}" });
        }
        
        private void Ram()
        {
            // Запрос к WMI для получения памяти ПК
            var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem");

            foreach (var obj in searcher.Get())
            {
                // Получаем общий объем оперативной памяти в килобайтах
                ulong totalMemory = (ulong)obj["TotalVisibleMemorySize"];
                maxMemory = Convert.ToInt32(totalMemory / 1024) - 2048;
            }

            slider.Maximum = maxMemory;

            if(Properties.Settings.Default.Ram <= 4096)
            {
                Properties.Settings.Default.Ram = 4096;
                Properties.Settings.Default.Save();
            }

            // Выводим выделенный объем ОЗУ
            ramBox.Text = Convert.ToString(Properties.Settings.Default.Ram);
        }

        private void defaul_Click(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Ram = maxMemory / 2;
            Properties.Settings.Default.Save();
            ramBox.Text = Convert.ToString(Properties.Settings.Default.Ram);
        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Ram = Convert.ToInt32(ramBox.Text);
            Properties.Settings.Default.Save();
        }
    }
}
