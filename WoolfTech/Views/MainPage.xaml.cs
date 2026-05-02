using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using WoolfTech.Scripts;
using WoolfTech.Scripts.Filers;

namespace WoolfTech.Views
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            VersionText();
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProfilePage());
        }

        private void Setting_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SettingsPage());
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {
            NameCheck();
        }

        /// <summary>
        /// Проверка заполнения имени
        /// </summary>
        private void NameCheck()
        {
            if (Properties.Settings.Default.Name == "")
            {
                MessageBox.Show("Заполните профиль!");
            }
            else
            {
                PlayGameAsync();
            }

        }

        /// <summary>
        /// Асинхронный запуск игры
        /// </summary>
        private async Task PlayGameAsync()
        {
            #region SetingsGame
            string java = LauncherConst.GAME_DIRECTORY + @"\java_x64\jre1.8.0_51\bin\javaw.exe";

            string JavaParametrs = $"-Xmx{Properties.Settings.Default.Ram}M -Xms{Properties.Settings.Default.Ram}M";
            string Addition = "-XX:HeapDumpPath=MojangTricksIntelDriversForPerformance_javaw.exe_minecraft.exe.heapdump";
            string Java_Natives = $"-Djava.library.path={LauncherConst.GAME_DIRECTORY}/natives/";
            string Org_Natives = $"-Dorg.lwjgl.librarypath={LauncherConst.GAME_DIRECTORY}/natives/";
            #region Librares
            string Librares = $"-cp \"{LauncherConst.LIB_PATH}com/mojang/patchy/1.1/patchy-1.1.jar;" +
                              $"{LauncherConst.LIB_PATH}oshi-project/oshi-core/1.1/oshi-core-1.1.jar;" +
                              $"{LauncherConst.LIB_PATH}net/java/dev/jna/jna/4.4.0/jna-4.4.0.jar;" +
                              $"{LauncherConst.LIB_PATH}net/java/dev/jna/platform/3.4.0/platform-3.4.0.jar;" +
                              $"{LauncherConst.LIB_PATH}com/ibm/icu/icu4j-core-mojang/51.2/icu4j-core-mojang-51.2.jar;" +
                              $"{LauncherConst.LIB_PATH}net/sf/jopt-simple/jopt-simple/5.0.3/jopt-simple-5.0.3.jar;" +
                              $"{LauncherConst.LIB_PATH}com/paulscode/codecjorbis/20101023/codecjorbis-20101023.jar;" +
                              $"{LauncherConst.LIB_PATH}com/paulscode/codecwav/20101023/codecwav-20101023.jar;" +
                              $"{LauncherConst.LIB_PATH}com/paulscode/libraryjavasound/20101123/libraryjavasound-20101123.jar;" +
                              $"{LauncherConst.LIB_PATH}com/paulscode/librarylwjglopenal/20100824/librarylwjglopenal-20100824.jar;" +
                              $"{LauncherConst.LIB_PATH}com/paulscode/soundsystem/20120107/soundsystem-20120107.jar;" +
                              $"{LauncherConst.LIB_PATH}io/netty/netty-all/4.1.9.Final/netty-all-4.1.9.Final.jar;" +
                              $"{LauncherConst.LIB_PATH}com/google/guava/guava/21.0/guava-21.0.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/commons/commons-lang3/3.5/commons-lang3-3.5.jar;" +
                              $"{LauncherConst.LIB_PATH}commons-io/commons-io/2.5/commons-io-2.5.jar;" +
                              $"{LauncherConst.LIB_PATH}commons-codec/commons-codec/1.10/commons-codec-1.10.jar;" +
                              $"{LauncherConst.LIB_PATH}net/java/jinput/jinput/2.0.5/jinput-2.0.5.jar;" +
                              $"{LauncherConst.LIB_PATH}net/java/jutils/jutils/1.0.0/jutils-1.0.0.jar;" +
                              $"{LauncherConst.LIB_PATH}com/google/code/gson/gson/2.8.0/gson-2.8.0.jar;" +
                              $"{LauncherConst.LIB_PATH}com/mojang/authlib/1.5.25/authlib-1.5.25.jar;" +
                              $"{LauncherConst.LIB_PATH}com/mojang/realms/1.10.22/realms-1.10.22.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/commons/commons-compress/1.8.1/commons-compress-1.8.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/httpcomponents/httpclient/4.3.3/httpclient-4.3.3.jar;" +
                              $"{LauncherConst.LIB_PATH}commons-logging/commons-logging/1.1.3/commons-logging-1.1.3.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/httpcomponents/httpcore/4.3.2/httpcore-4.3.2.jar;" +
                              $"{LauncherConst.LIB_PATH}it/unimi/dsi/fastutil/7.1.0/fastutil-7.1.0.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/logging/log4j/log4j-api/2.8.1/log4j-api-2.8.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/logging/log4j/log4j-core/2.8.1/log4j-core-2.8.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/lwjgl/lwjgl/lwjgl/2.9.4-nightly-20150209/lwjgl-2.9.4-nightly-20150209.jar;" +
                              $"{LauncherConst.LIB_PATH}org/lwjgl/lwjgl/lwjgl_util/2.9.4-nightly-20150209/lwjgl_util-2.9.4-nightly-20150209.jar;" +
                              $"{LauncherConst.LIB_PATH}org/lwjgl/lwjgl/lwjgl/2.9.2-nightly-20140822/lwjgl-2.9.2-nightly-20140822.jar;" +
                              $"{LauncherConst.LIB_PATH}org/lwjgl/lwjgl/lwjgl_util/2.9.2-nightly-20140822/lwjgl_util-2.9.2-nightly-20140822.jar;" +
                              $"{LauncherConst.LIB_PATH}org/lwjgl/lwjgl/lwjgl-platform/2.9.2-nightly-20140822/lwjgl-platform-2.9.2-nightly-20140822-natives-windows.jar;" +
                              $"{LauncherConst.LIB_PATH}net/java/jinput/jinput-platform/2.0.5/jinput-platform-2.0.5-natives-windows.jar;" +
                              $"{LauncherConst.LIB_PATH}com/mojang/text2speech/1.10.3/text2speech-1.10.3.jar;" +
                              $"{LauncherConst.LIB_PATH}com/mojang/text2speech/1.10.3/text2speech-1.10.3.jar;" +
                              $"{LauncherConst.LIB_PATH}ca/weblite/java-objc-bridge/1.0.0/java-objc-bridge-1.0.0.jar;" +
                              $"{LauncherConst.LIB_PATH}ca/weblite/java-objc-bridge/1.0.0/java-objc-bridge-1.0.0.jar;" +
                              $"{LauncherConst.GAME_DIRECTORY}/versions/1.12.2/1.12.2.jar;" +
                              $"{LauncherConst.LIB_PATH}net/minecraftforge/forge/1.12.2-14.23.5.2860/forge-1.12.2-14.23.5.2860.jar;" +
                              $"{LauncherConst.LIB_PATH}org/ow2/asm/asm-debug-all/5.2/asm-debug-all-5.2.jar;" +
                              $"{LauncherConst.LIB_PATH}net/minecraft/launchwrapper/1.12/launchwrapper-1.12.jar;" +
                              $"{LauncherConst.LIB_PATH}org/jline/jline/3.5.1/jline-3.5.1.jar;" +
                              $"{LauncherConst.LIB_PATH}com/typesafe/akka/akka-actor_2.11/2.3.3/akka-actor_2.11-2.3.3.jar;" +
                              $"{LauncherConst.LIB_PATH}com/typesafe/config/1.2.1/config-1.2.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/scala-actors-migration_2.11/1.1.0/scala-actors-migration_2.11-1.1.0.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/scala-compiler/2.11.1/scala-compiler-2.11.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/plugins/scala-continuations-library_2.11/1.0.2_mc/scala-continuations-library_2.11-1.0.2_mc.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/plugins/scala-continuations-plugin_2.11.1/1.0.2_mc/scala-continuations-plugin_2.11.1-1.0.2_mc.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/scala-library/2.11.1/scala-library-2.11.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/scala-parser-combinators_2.11/1.0.1/scala-parser-combinators_2.11-1.0.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/scala-reflect/2.11.1/scala-reflect-2.11.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/scala-swing_2.11/1.0.1/scala-swing_2.11-1.0.1.jar;" +
                              $"{LauncherConst.LIB_PATH}org/scala-lang/scala-xml_2.11/1.0.2/scala-xml_2.11-1.0.2.jar;" +
                              $"{LauncherConst.LIB_PATH}lzma/lzma/0.0.1/lzma-0.0.1.jar;" +
                              $"{LauncherConst.LIB_PATH}java3d/vecmath/1.5.2/vecmath-1.5.2.jar;" +
                              $"{LauncherConst.LIB_PATH}net/sf/trove4j/trove4j/3.0.3/trove4j-3.0.3.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/maven/maven-artifact/3.5.3/maven-artifact-3.5.3.jar;" +
                              $"{LauncherConst.LIB_PATH}net/sf/jopt-simple/jopt-simple/5.0.3/jopt-simple-5.0.3.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/logging/log4j/log4j-api/2.15.0/log4j-api-2.15.0.jar;" +
                              $"{LauncherConst.LIB_PATH}org/apache/logging/log4j/log4j-core/2.15.0/log4j-core-2.15.0.jar\"";
            #endregion
            string JVM = "-d64 -XX:+UnlockExperimentalVMOptions -XX:+UseG1GC -XX:G1NewSizePercent=20 -XX:G1ReservePercent=20 -XX:MaxGCPauseMillis=50 -XX:G1HeapRegionSize=32M";
            string ClassName = "net.minecraft.launchwrapper.Launch";
            string WindowSize = "--width 925 --height 530";
            string User = $"--username {Properties.Settings.Default.Name}";
            string Version = "--version forge 1.12.2-14.23.5.2860";
            string GameDir = $"--gameDir {LauncherConst.GAME_DIRECTORY}";
            string AssetIndex = "--assetIndex 1.12";
            string AssetDir = $"--assetsDir {LauncherConst.GAME_DIRECTORY}/assets/";
            string UUID = "--uuid uuu";
            string AccessToken = "--accessToken uuu";
            string UserType = "--userType mojang";
            string VersionType = "--tweakClass net.minecraftforge.fml.common.launcher.FMLTweaker --versionType Forge";

            string args = $"{JavaParametrs} {Addition} {Java_Natives} {Org_Natives} " +
                          $"{Librares} {JVM} {ClassName} {WindowSize} {User} {Version} " +
                          $"{GameDir} {AssetDir} {UUID} {AccessToken} {UserType} {VersionType} {AssetIndex}";
            #endregion

            //Процесс запуска игры
            ProcessStartInfo info = new ProcessStartInfo()
            {
                FileName = java,
                Arguments = args,
                //Логи
                RedirectStandardError = true,
                UseShellExecute = false
            };            

            //Загрузка файлов игры
            var downloader = new FileDownloader();

            //Подписываемся на события
            downloader.OnTotalSizeCalculated += (size) =>
            {
                Console.WriteLine($"Будет загружено: {size} байт");
                InfoBar.Maximum = Convert.ToInt32(size);
                InfoBar.Visibility = Visibility.Visible;
            };

            downloader.OnDownloadProgress += (downloadedBytes) =>
            {
                Console.WriteLine($"Загружено: {downloadedBytes} байт");
                InfoBar.Value += downloadedBytes;
            };

            downloader.OnLoadComplete += () =>
            {
                Console.WriteLine("Загрузка завершена!");
                InfoBar.Title = "Загрузка завершена!";
                InfoBar.Visibility = Visibility.Hidden;
            };

            try
            {
                await downloader.StartDownloadAsync();
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Загрузка была отменена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
            finally
            {
                downloader.Dispose();
            }

            Process Minecraft = Process.Start(info);
            Minecraft.BeginErrorReadLine();
        }

        private void VersionText()
        {
            string curver = Assembly.GetExecutingAssembly().GetName().Version.ToString(2);
            Version.Text = $"v{curver}";
        }
    }
}
