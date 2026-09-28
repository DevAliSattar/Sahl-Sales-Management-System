using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Data_Access_Layer;
namespace Business_Logic_Layer
{
    public class clsUsers
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;
        public string UserName { set; get; }
        public string Password { set; get; }
        public string StoreName { set; get; }
        public int UserID { set; get; }

        public clsUsers()
        {
            this.UserID = -1;
            this.UserName = "";
            this.Password = "";
            this.StoreName = "";
            Mode = enMode.AddNew;
        }

        private clsUsers(int UserID, int PersonID, string Username, string Password,
            bool IsActive, string StoreName)

        {
            this.UserID = UserID;
            this.UserName = Username;
            this.Password = Password;
            this.StoreName = StoreName;
            Mode = enMode.Update;
        }

        public static string HASHING(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();

            }
        }
        public static clsUsers FindByUsernameAndPassword(string UserName, string Password)
        {
            string passwordHash = HASHING(Password);

            int userID = -1;
            int personID = -1;
            string storeName = "";
            bool isActive = false;

            bool isFound = clsUsersData.GetUserInfoByUsernameAndPassword(
                UserName,
                passwordHash,
                ref userID,
                ref personID,
                ref isActive,
                ref storeName
            );

            if (isFound)
            {
                // ❌ لا ترجع Password Plain
                return new clsUsers(userID, personID, UserName, null, isActive, storeName);
            }

            return null;
        }
    }
}
