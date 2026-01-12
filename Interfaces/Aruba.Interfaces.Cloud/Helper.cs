using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Cloud
{
    public static class Helper
    {
        /// <summary>
        /// Return Cloud userID by username (eg. ARU-1001 returns 1).
        /// </summary>
        /// <param name="username"></param>
        /// <returns>Return NULL if username doesn't match the correct pattern</returns>
        public static int? GetCloudUserIDByUsername(string username)
        {
            if (string.IsNullOrEmpty(username))
                return null;

            var arr = username.Split('-');

            if (arr.Length != 2)
                return null;

            int? userId = arr[1].ToIntNull();

            if (!userId.HasValue)
                return null;

            userId -= 1000;

            return userId;
        }
    }
}
