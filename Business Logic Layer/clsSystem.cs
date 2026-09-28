using System;
using Data_Access_Layer;

namespace Business_Logic_Layer
{
    public class clsSystem
    {
        public static bool BackupDatabase(string path)
        {
            return clsSystemData.BackupDatabase(path);
        }
    }
}
