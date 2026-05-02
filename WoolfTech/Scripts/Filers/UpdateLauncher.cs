using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;

namespace WoolfTech.Scripts.Filers
{
    internal class UpdateLauncher
    {
        private string curver = Assembly.GetExecutingAssembly().GetName().Version.ToString(2); //Получает текущую версию сборки
        private string exename = AppDomain.CurrentDomain.FriendlyName; //Название программы на клиенте
        private string exepath = Assembly.GetExecutingAssembly().Location; //Название программы на сервере

        /// <summary>
        /// Запускает процесс обновление лаунчера
        /// </summary>
        public async void UpdateAsync()
        {
            using (var client = new HttpClient())
            {
                if (InternetTest.InternetPing())
                {
                    try
                    {
                        string readver = await HttpResponseAsync(LauncherConst.LOAD_REFERENCE_VERSION);
                        if (Convert.ToDouble(curver, CultureInfo.InvariantCulture) != Convert.ToDouble(readver, CultureInfo.InvariantCulture))
                        {
                            using (var stream = await client.GetStreamAsync(LauncherConst.LOAD_REFERENCE_LAUNCHER))
                            using (var file = new FileStream("woolftech.exe", FileMode.CreateNew))
                                await stream.CopyToAsync(file);
                            Cmd($"taskkill /f /im \"{exename}\" && timeout /t 1 && del \"{exepath}\" && ren woolftech.exe \"{exename}\" && \"{exepath}\"");
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Сервер WoolfTech не отвечает :(");
                    }                    
                }
                else
                    MessageBox.Show("Проверьте соединение с интернетом!");
            }
        }

        private void Cmd(string line)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd",
                Arguments = $"/c {line}",
                WindowStyle = ProcessWindowStyle.Hidden
            });
        }

        async Task<string> HttpResponseAsync(string line)
        {
            using (var net = new HttpClient())
            {
                var response = await net.GetAsync(line);
                return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync() : null;
            }
        }
    }
}
