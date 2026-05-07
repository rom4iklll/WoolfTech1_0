using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using HtmlAgilityPack;

namespace WoolfTech.Scripts.Filers
{
    /// <summary>
    /// Класс для загрузки файлов с веб-сервера
    /// </summary>
    public class FileDownloader
    {
        // События для уведомления о прогрессе загрузки
        public event Action OnLoadComplete;
        public event Action<long> OnTotalSizeCalculated;
        public event Action<long> OnDownloadProgress;

        //Константы для улчучшения читаемости
        private int URL_PREFIX_LINGTH = LauncherConst.URL_PREFIX_LINGTH;

        //Токен отмены операций
        private CancellationTokenSource _cancellationTokenSource;

        //HTTP клиент для повторного использования
        private readonly HttpClient _httpClient;

        //Список найденных директорий и файлов
        private readonly HashSet<string> _discoveredPath = new HashSet<string>();

        public FileDownloader()
        {
            _httpClient = new HttpClient();
            _cancellationTokenSource = new CancellationTokenSource();
        }

        /// <summary>
        /// Запускает процесс загрузки файлов
        /// </summary>
        public async Task StartDownloadAsync()
        {
            try
            {
                await PerformDownloadAsync();
                OnLoadComplete?.Invoke();
            }
            catch (OperationCanceledException)
            {
                // Операция отменена пользователем
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Отменяет текущую загрузку
        /// </summary>
        public void CancelDownload()
        {
            _cancellationTokenSource?.Cancel();
        }

        /// <summary>
        /// Основная логика загрузки
        /// </summary>
        private async Task PerformDownloadAsync()
        {
            var baseUri = new Uri(LauncherConst.LOAD_REFERENCE);

            // Шаг 1: Найти все файлы и папки
            await DiscoverAllPathsAsync(baseUri.ToString());

            // Шаг 2: Вычислить общий размер
            var totalSize = await CalculateTotalSizeAsync();
            OnTotalSizeCalculated?.Invoke(totalSize);

            // Шаг 3: Загрузить все файлы
            await DownloadAllFilesAsync();
        }

        /// <summary>
        /// Проверяет локальное наличие фалов и папок
        /// </summary>
        private void DiscoverAllLocalPaths(string fullPath)
        {
            string relativePatth = ExtractRelativePath(fullPath);
            string localPath = Path.Combine(LauncherConst.GAME_DIRECTORY, relativePatth);

            if (!File.Exists(localPath))
            {
                _discoveredPath.Add(fullPath);
            }

            return;
        }

        /// <summary>
        /// Рекурсивно находит все пути к файлам и папкам
        /// </summary>
        private async Task DiscoverAllPathsAsync(string url)
        {
            try
            {
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                var htmlContent = await _httpClient.GetStringAsync(url);
                var document = new HtmlDocument();
                document.LoadHtml(htmlContent);

                var links = document.DocumentNode.SelectNodes("//a[@href]");                
                if (links == null) return;

                var tasks = new List<Task>();

                foreach (var link in links)
                {
                    var href = link.GetAttributeValue("href", string.Empty);
                    if (string.IsNullOrEmpty(href)) continue;

                    var fullPath = new Uri(new Uri(url), href).ToString();
                    DiscoverAllLocalPaths(fullPath);

                    if (href.EndsWith("/") && !href.EndsWith("../")) // Это папка
                    {
                        // Рекурсивно обрабатываем папку
                        tasks.Add(DiscoverAllPathsAsync(fullPath));
                    }
                }

                // Ждем завершения всех рекурсивных вызовов
                await Task.WhenAll(tasks);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Ошибка при получении содержимого {url}: {ex.Message}");
            }
            catch (OperationCanceledException)
            {
                throw; // Пробрасываем отмену дальше
            }
        }
        
        /// <summary>
        /// Вычисляем общий размер всех фалов для загрузки
        /// </summary>
        private async Task<long> CalculateTotalSizeAsync()
        {
            long totalSize = 0;

            var sizeTasks = _discoveredPath
                .Where(path => !path.EndsWith("/")) // Только файлы, не папки
                .Select(async path =>
                {
                    try
                    {
                        using var response = await _httpClient.GetAsync(path, HttpCompletionOption.ResponseContentRead); //Проверить второй вариант
                        return response.Content.Headers.ContentLength ?? 0;
                    }
                    catch
                    {
                        return 0L; // Если не удалось получить размер
                    }
                });

            var sizes = await Task.WhenAll(sizeTasks);
            totalSize = sizes.Sum();

            return totalSize;
        }

        /// <summary>
        /// Загружает все обнаруженные файлы
        /// </summary>
        private async Task DownloadAllFilesAsync()
        {
            foreach (var path in _discoveredPath)
            {
                _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                var relativePatth = ExtractRelativePath(path);
                if (string.IsNullOrEmpty(relativePatth)) continue;

                var localPath = Path.Combine(LauncherConst.GAME_DIRECTORY, relativePatth);

                if (path.EndsWith("/"))
                {
                    // Создаем директорию, если она не существует
                    await CreateDirectoryIfNotExistsAsync(localPath);
                }
                else
                {
                    // Загружаем файл, если он не существует
                    await DownloadFileIfNotExistsAsync(path, localPath);
                }
            }
        }

        /// <summary>
        /// Извлекает относительный путь из польного URL
        /// </summary>
        private string ExtractRelativePath(string fullPath)
        {
            if (fullPath.Length <= URL_PREFIX_LINGTH)
                return string.Empty;

            return fullPath.Substring(URL_PREFIX_LINGTH);
        }

        /// <summary>
        /// Создает директорию, если она не существует
        /// </summary>
        private async Task CreateDirectoryIfNotExistsAsync(string directoryPath)
        {
            await Task.Run(() =>
            {
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    //Console.WriteLine($"Создана папка: {directoryPath}");
                }
            });
        }

        /// <summary>
        /// Загружает файл, если он не существует локально
        /// </summary>
        private async Task DownloadFileIfNotExistsAsync(string remoteUrl, string localPath)
        {
            if (File.Exists(localPath))
            {
                //Console.WriteLine($"Файл уже существует: {localPath}");
                return;
            }

            try
            {
                // Создаем папку для файла, если она не существует
                var direcory = Path.GetDirectoryName(localPath);
                if (!string.IsNullOrEmpty(direcory) && !Directory.Exists(direcory))
                {
                    Directory.CreateDirectory(direcory);
                }

                using var response = await _httpClient.GetAsync(remoteUrl, _cancellationTokenSource.Token);
                response.EnsureSuccessStatusCode();

                using var fileStream = new FileStream(localPath, FileMode.Create);
                await response.Content.CopyToAsync(fileStream);// ,_cancellationTokenSource.Token);

                var fileSize = response.Content.Headers.ContentLength ?? 0;
                OnDownloadProgress?.Invoke(fileSize);

                //Console.WriteLine($"Загружен файл: {localPath}");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Ошибка загрузки файла {remoteUrl}: {ex.Message}");
                throw;
            }
        }
        /// <summary>
        /// Освобождает ресурсы
        /// </summary>
        public void Dispose()
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _httpClient?.Dispose();
        }
    }
}
