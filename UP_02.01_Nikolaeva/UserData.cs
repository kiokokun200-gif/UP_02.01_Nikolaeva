using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_02._01_Nikolaeva
{
    public static class UserData
    {
        public static User currentUser { get; set; } 
        public static bool isAdmin => currentUser?.RoleId == 1 ;
        
        public static bool isMen => currentUser?.RoleId == 2 ;
        
        public static bool isClient => currentUser == null || currentUser.RoleId == 3 ? true : false;

        
    }
}
