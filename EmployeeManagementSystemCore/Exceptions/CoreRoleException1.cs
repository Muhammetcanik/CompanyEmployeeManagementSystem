using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core2.Exceptions
{
    public class CoreRoleException1 : CoreException1
    {
        public CoreRoleException1(string message,string ruleName) : base($" Rule Name :[{ruleName}] - {message} at {DateTime.Now}")
        {
        }
    }
}
