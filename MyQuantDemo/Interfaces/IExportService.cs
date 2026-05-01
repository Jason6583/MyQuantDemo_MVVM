namespace MyQuantDemo.Interfaces
{
    public interface IExportService
    {
        /// <summary>
        /// 导出数据到CSV文件
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">要导出的数据集合</param>
        /// <param name="fileName">文件名（不包含路径）</param>
        /// <param name="directoryPath">目录路径（默认为桌面）</param>
        /// <returns>返回导出的完整文件路径</returns>
        Task<string> ExportToCsvAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null);
        /// <summary>
        /// 导出动态对象到CSV文件
        /// </summary>
        /// <param name="data">动态对象集合</param>
        /// <param name="fileName">文件名</param>
        /// <param name="directoryPath">目录路径</param>
        /// <returns>文件路径</returns>
        Task<string> ExportDynamicToCsvAsync(IEnumerable<dynamic> data, string fileName, string directoryPath = null);

        /// <summary>
        /// 导出数据到Excel文件
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据集合</param>
        /// <param name="fileName">文件名</param>
        /// <param name="directoryPath">目录路径</param>
        /// <returns>文件路径</returns>
        Task<string> ExportToExcelAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null);

        /// <summary>
        /// 导出数据到JSON文件
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据集合</param>
        /// <param name="fileName">文件名</param>
        /// <param name="directoryPath">目录路径</param>
        /// <returns>文件路径</returns>
        Task<string> ExportToJsonAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null);

        /// <summary>
        /// 导出数据到Parquet文件（高性能列式存储）
        /// </summary>
        /// <typeparam name="T">数据类型</typeparam>
        /// <param name="data">数据集合</param>
        /// <param name="fileName">文件名</param>
        /// <param name="directoryPath">目录路径</param>
        /// <returns>文件路径</returns>
        Task<string> ExportToParquetAsync<T>(IEnumerable<T> data, string fileName, string directoryPath = null);

        /// <summary>
        /// 批量导出多个数据集到同一个Excel文件的不同Sheet
        /// </summary>
        /// <param name="sheets">Sheet名称和数据集合的字典</param>
        /// <param name="fileName">文件名</param>
        /// <param name="directoryPath">目录路径</param>
        /// <returns>文件路径</returns>
        Task<string> ExportMultipleToExcelAsync(Dictionary<string, object> sheets, string fileName, string directoryPath = null);

        /// <summary>
        /// 获取导出目录路径
        /// </summary>
        string GetExportDirectory();

        /// <summary>
        /// 打开文件所在文件夹并选中文件
        /// </summary>
        /// <param name="filePath">文件路径</param>
        void OpenFileLocation(string filePath);

        /// <summary>
        /// 验证文件名是否有效
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <returns>是否有效</returns>
        bool IsValidFileName(string fileName);

        /// <summary>
        /// 获取安全的文件名（去除非法字符）
        /// </summary>
        /// <param name="fileName">原始文件名</param>
        /// <returns>安全的文件名</returns>
        string GetSafeFileName(string fileName);
    }
}