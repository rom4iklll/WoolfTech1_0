using System.Net;

namespace WoolfTech.Scripts.Filers
{
    internal class InternetTest
    {
        /// <summary>
        /// Проверяет подключение к хостингу
        /// </summary>
        public static bool InternetPing()
        {
            try
            {
                Dns.GetHostEntry(LauncherConst.URL_REFERENCE);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
