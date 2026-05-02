using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using WoolfTech.Scripts.Filers;
using WoolfTech.Views;

namespace WoolfTech
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();            
            MainFrame.Content = new MainPage();

            //Обновление лаунчера
            Directory.SetCurrentDirectory(AppContext.BaseDirectory);

            var updateLauncher = new UpdateLauncher();
            updateLauncher.UpdateAsync();
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed) DragMove();
        }

        private void ExitButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Environment.Exit(0);
        }

        private void MinButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }
    }
}
