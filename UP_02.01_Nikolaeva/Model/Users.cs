using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP_02._01_Nikolaeva
{
    public partial class User
    {
        public string FIO => $"{LastName} {FirstName} {MiddleName}"; 

    }
}
