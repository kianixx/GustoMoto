using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GustoMotoApp
{
    public static class Session
    {
        // Stores the currently logged-in user's email
        public static string CurrentUserEmail { get; set; } = string.Empty;
        public static string CurrentUserRole { get; set; } = string.Empty;
        public static string CurrentUserName { get; set; } = string.Empty;
        public static int CurrentUserID { get; set; } = 0;

        public static void Clear()
        {
            CurrentUserEmail = string.Empty;
            CurrentUserRole = string.Empty;
            CurrentUserName = string.Empty;
            CurrentUserID = 0;
        }
    }
}
