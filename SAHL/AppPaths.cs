using System;
using System.IO;

namespace SAHL
{
    public static class AppPaths
    {
        public static string GetDataFile()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "SAHL");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            return Path.Combine(folder, "data.txt");
        }
    }
}