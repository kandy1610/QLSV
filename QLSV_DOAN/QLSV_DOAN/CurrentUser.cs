using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLSV_DOAN
{
    public enum UserType
    {
        Admin = 1,
        Teacher = 2
    }

    public static class CurrentUser
    {
        public static string UserId { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static UserType UserType { get; set; }
        public static bool IsAdmin => UserType == UserType.Admin;
        public static bool IsTeacher => UserType == UserType.Teacher;

        public static void Clear()
        {
            UserId = string.Empty;
            Username = string.Empty;
            FullName = string.Empty;
            UserType = UserType.Teacher;
        }
    }
}
