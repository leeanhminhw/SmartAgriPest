using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAgriPest.Helpers
{
    public static class UserSession
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; }

        public static void Clear()
        {
            UserID = 0;
            Username = null;
            Role = null;
        }
    }
}
