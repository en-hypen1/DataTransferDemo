using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferDemo
{
    public static class UserSession
    {
        public static User CurrentUser { get; set; }
        public static List<User> AllUsers { get; set; } = new List<User>();
        public static Action<User> UserAdded;
        public static Action<User> UserUpdated;
        public static Action<User> UserDeleted;

        public static void NotifyUserAdded(User user)
        {
            UserAdded?.Invoke(user);
        }

        public static void NotifyUserUpdated(User user)
        {
            UserUpdated?.Invoke(user);
        }

        public static void NotifyUserDeleted(User user)
        {
            UserDeleted?.Invoke(user);
        }



    }
}
