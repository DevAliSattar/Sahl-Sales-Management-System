namespace Data_Access_Layer
{
    public  static class clsDataAccessSetting
    {
        public static string Connection
        {
            get
            {
                return ConnectionManager.GetConnectionString();
            }
        }
    }
}
