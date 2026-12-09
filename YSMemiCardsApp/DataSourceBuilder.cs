using System.IO;

namespace YSMemiCardsApp
{
    internal class DataSourceBuilder
    {
        public static string BuildeDataSource(string assemblyName, string dbFilePrefix)
        {

            var folder = YSCommon.Utils.GetAssemblyFolderInLocalData(assemblyName);

#if DEBUG
            string fileName = Path.Combine(folder, "db", $"{dbFilePrefix}-debug.db");
#else
            string fileName = Path.Combine(folder, "db", $"{dbFilePrefix}.db");
#endif
            if (!Directory.Exists(Path.GetDirectoryName(fileName)!))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fileName)!);
            }

            return $"Data Source={fileName}";
        }
    }
}
