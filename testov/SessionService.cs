using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using testov.Data;

namespace testov
{
    public static class SessionService
    {
        public static User? CurrentUser { get; set; }
    }
}
