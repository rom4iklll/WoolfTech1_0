using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WoolfTech.Scripts
{
    public class LauncherConst
    {
        public static string GAME_DIRECTORY = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "/.WoolfTech";
        public static string URL_REFERENCE = @"woolftech.ru";
        public static string LOAD_REFERENCE = @"http://woolftech.ru/WoolfTech/";
        public static string LOAD_REFERENCE_LAUNCHER = @"http://woolftech.ru/WoolfTech.exe";
        public static string LOAD_REFERENCE_VERSION = @"http://woolftech.ru/versionLauncher.php?key=version";
        public static string LIB_PATH = LauncherConst.GAME_DIRECTORY + "/libraries/";
    }
}
