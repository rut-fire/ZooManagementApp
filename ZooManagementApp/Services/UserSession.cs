using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooManagementApp.Services
{
    public static class UserSession
    {
        public static int UserId { get; set; }
        public static string Username { get; set; } = string.Empty;
        public static string FullName { get; set; } = string.Empty;
        public static string RoleName { get; set; } = string.Empty;

        public static bool IsAdmin => RoleName == "Администратор";
        public static bool IsVet => RoleName == "Ветеринар";
        public static bool IsKeeper => RoleName == "Кипер";

        public static void Logout()
        {
            UserId = 0;
            Username = string.Empty;
            FullName = string.Empty;
            RoleName = string.Empty;
        }
    }

}
