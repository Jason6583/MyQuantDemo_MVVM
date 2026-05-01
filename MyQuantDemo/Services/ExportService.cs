using CsvHelper;
using MyQuantDemo.Interfaces;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Xml;
using Formatting = Newtonsoft.Json.Formatting;

namespace MyQuantDemo.Services
{
    public class ExportService : IExportService
    {
        private readonly string _defaultExportDirectory;
        private readonly object _lockObject = new object();
        public ExportService()
        {
            // 默认导出到桌面目录下的"QuantDataExport"文件夹
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            _defaultExportDirectory = Path.Combine(desktopPath, "QuantDataExport");

            // 确保导出目录存在
            if (!Directory.Exists(_defaultExportDirectory))
            {
                Directory.CreateDirectory(_defaultExportDirectory);
            }
        }

        /// <summary>
        /// 导出数据到CSV文件
        /// </summary>
        public async Task<string> ExportToCsvAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (!IsValidFileName(fileName))
                throw new ArgumentException($"文件名无效: {fileName}");

            return await Task.Run(() =>
            {
                lock (_lockObject)
                {
                    try
                    {
                        string exportPath = GetFullPath(fileName, directoryPath);
                        string directory = Path.GetDirectoryName(exportPath);

                        if (!Directory.Exists(directory))
                            Directory.CreateDirectory(directory);

                        using (var writer = new StreamWriter(exportPath, false, Encoding.UTF8))
                        using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                        {
                            csv.WriteRecords(data);
                        }

                        return exportPath;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"导出CSV失败: {ex.Message}", ex);
                    }
                }
            });
        }

        /// <summary>
        /// 导出动态对象到CSV文件
        /// </summary>
        public async Task<string> ExportDynamicToCsvAsync(IEnumerable<dynamic> data, string fileName, string directoryPath = null)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (!IsValidFileName(fileName))
                throw new ArgumentException($"文件名无效: {fileName}");

            return await Task.Run(() =>
            {
                lock (_lockObject)
                {
                    try
                    {
                        string exportPath = GetFullPath(fileName, directoryPath);
                        string directory = Path.GetDirectoryName(exportPath);

                        if (!Directory.Exists(directory))
                            Directory.CreateDirectory(directory);

                        using (var writer = new StreamWriter(exportPath, false, Encoding.UTF8))
                        {
                            var firstItem = data.FirstOrDefault();
                            if (firstItem == null)
                                return exportPath;

                            // 获取所有属性名
                            var properties = ((IDictionary<string, object>)firstItem).Keys.ToList();

                            // 写入表头
                            writer.WriteLine(string.Join(",", properties));

                            // 写入数据
                            foreach (dynamic item in data)
                            {
                                var dict = (IDictionary<string, object>)item;
                                var values = properties.Select(p =>
                                {
                                    var value = dict.ContainsKey(p) ? dict[p] : null;
                                    return FormatCsvValue(value);
                                });
                                writer.WriteLine(string.Join(",", values));
                            }
                        }

                        return exportPath;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"导出动态对象到CSV失败: {ex.Message}", ex);
                    }
                }
            });
        }

        /// <summary>
        /// 导出数据到Excel文件（使用CSV格式，但扩展名为.xlsx）
        /// 注意：这只是一个简化版本，实际项目中建议使用EPPlus或ClosedXML
        /// </summary>
        public async Task<string> ExportToExcelAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null)
        {
            // 由于Excel导出需要额外库，这里使用CSV格式但改扩展名
            // 生产环境建议安装 EPPlus 或 ClosedXML 包
            string excelFileName = Path.ChangeExtension(fileName, ".xlsx");
            string csvPath = await ExportToCsvAsync(data, excelFileName, directoryPath);

            // 提示用户这是CSV格式
            MessageBox.Show($"注意：导出为CSV格式，扩展名为.xlsx。\n如需真实Excel格式，请安装EPPlus库。\n\n文件路径：{csvPath}",
                "导出提示", MessageBoxButton.OK, MessageBoxImage.Information);

            return csvPath;
        }

        /// <summary>
        /// 导出数据到JSON文件
        /// </summary>
        public async Task<string> ExportToJsonAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (!IsValidFileName(fileName))
                throw new ArgumentException($"文件名无效: {fileName}");

            return await Task.Run(() =>
            {
                lock (_lockObject)
                {
                    try
                    {
                        string jsonFileName = Path.ChangeExtension(fileName, ".json");
                        string exportPath = GetFullPath(jsonFileName, directoryPath);
                        string directory = Path.GetDirectoryName(exportPath);

                        if (!Directory.Exists(directory))
                            Directory.CreateDirectory(directory);

                        var settings = new JsonSerializerSettings
                        {
                            Formatting = Formatting.Indented,
                            NullValueHandling = NullValueHandling.Ignore,
                            DateFormatString = "yyyy-MM-dd HH:mm:ss"
                        };
                        string json = JsonConvert.SerializeObject(data, settings);
                        File.WriteAllText(exportPath, json, Encoding.UTF8);

                        return exportPath;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"导出JSON失败: {ex.Message}", ex);
                    }
                }
            });
        }

        /// <summary>
        /// 导出数据到Parquet文件
        /// 注意：此方法需要安装 Parquet.Net 包
        /// </summary>
        public async Task<string> ExportToParquetAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null)
        {
            // Parquet导出需要额外的库，这里提供框架
            // 生产环境建议安装 Parquet.Net 包
            return await Task.Run(() =>
            {
                string parquetFileName = Path.ChangeExtension(fileName, ".parquet");
                string exportPath = GetFullPath(parquetFileName, directoryPath);

                MessageBox.Show($"Parquet导出功能需要安装 Parquet.Net 包。\n\n文件路径：{exportPath}",
                    "功能提示", MessageBoxButton.OK, MessageBoxImage.Information);

                return exportPath;
            });
        }

        /// <summary>
        /// 批量导出多个数据集到同一个Excel文件的不同Sheet
        /// </summary>
        public async Task<string> ExportMultipleToExcelAsync(Dictionary<string, object> sheets, string fileName, string directoryPath = null)
        {
            if (sheets == null || sheets.Count == 0)
                throw new ArgumentNullException(nameof(sheets));

            return await Task.Run(() =>
            {
                string excelFileName = Path.ChangeExtension(fileName, ".xlsx");
                string exportPath = GetFullPath(excelFileName, directoryPath);

                // 这里提供一个简化实现，实际应该使用EPPlus或ClosedXML
                var summary = new StringBuilder();
                summary.AppendLine("批量导出摘要：");
                foreach (var sheet in sheets)
                {
                    summary.AppendLine($"- Sheet '{sheet.Key}': {GetObjectCount(sheet.Value)} 条记录");
                }

                string csvPath = Path.ChangeExtension(exportPath, ".csv");
                File.WriteAllText(csvPath, summary.ToString(), Encoding.UTF8);

                MessageBox.Show($"批量导出到Excel需要安装EPPlus或ClosedXML库。\n\n{summary}\n\n已保存摘要到：{csvPath}",
                    "功能提示", MessageBoxButton.OK, MessageBoxImage.Information);

                return csvPath;
            });
        }

        /// <summary>
        /// 获取导出目录路径
        /// </summary>
        public string GetExportDirectory()
        {
            return _defaultExportDirectory;
        }

        /// <summary>
        /// 打开文件所在文件夹并选中文件
        /// </summary>
        public void OpenFileLocation(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentNullException(nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"文件不存在: {filePath}");

            try
            {
                string argument = $"/select, \"{filePath}\"";
                Process.Start("explorer.exe", argument);
            }
            catch (Exception ex)
            {
                throw new Exception($"打开文件位置失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 验证文件名是否有效
        /// </summary>
        public bool IsValidFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            char[] invalidChars = Path.GetInvalidFileNameChars();
            return !fileName.Any(c => invalidChars.Contains(c));
        }

        /// <summary>
        /// 获取安全的文件名
        /// </summary>
        public string GetSafeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

            char[] invalidChars = Path.GetInvalidFileNameChars();
            foreach (char c in invalidChars)
            {
                fileName = fileName.Replace(c, '_');
            }

            return fileName;
        }

        #region 私有辅助方法

        /// <summary>
        /// 获取完整的文件路径
        /// </summary>
        private string GetFullPath(string fileName, string directoryPath)
        {
            string targetDirectory = string.IsNullOrEmpty(directoryPath) ? _defaultExportDirectory : directoryPath;

            // 确保文件名有正确的扩展名
            if (!fileName.Contains('.'))
            {
                fileName += ".csv";
            }

            // 处理文件名冲突
            string fullPath = Path.Combine(targetDirectory, fileName);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            string extension = Path.GetExtension(fileName);
            int counter = 1;

            while (File.Exists(fullPath))
            {
                string newFileName = $"{fileNameWithoutExt}_{counter}{extension}";
                fullPath = Path.Combine(targetDirectory, newFileName);
                counter++;
            }

            return fullPath;
        }

        /// <summary>
        /// 格式化CSV值
        /// </summary>
        private string FormatCsvValue(object value)
        {
            if (value == null)
                return string.Empty;

            string str = value.ToString();

            // 如果包含逗号、换行符或双引号，需要用双引号包围并转义
            if (str.Contains(",") || str.Contains("\"") || str.Contains("\n") || str.Contains("\r"))
            {
                str = str.Replace("\"", "\"\"");
                str = $"\"{str}\"";
            }

            return str;
        }

        /// <summary>
        /// 获取对象的数量
        /// </summary>
        private int GetObjectCount(object obj)
        {
            if (obj == null) return 0;

            var type = obj.GetType();
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            {
                var countProperty = type.GetProperty("Count");
                if (countProperty != null)
                {
                    return (int)countProperty.GetValue(obj);
                }
            }

            return -1;
        }

        #endregion
    }
}