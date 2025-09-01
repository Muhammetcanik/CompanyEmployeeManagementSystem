using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core2.Exceptions
{
    public abstract class CoreException1 : Exception
    {
        protected CoreException1(string message) : base(message)
        {
        }
    }
}
