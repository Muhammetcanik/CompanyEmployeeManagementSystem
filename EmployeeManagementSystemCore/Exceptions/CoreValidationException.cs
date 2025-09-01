using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockApp.Core2.Exceptions
{
    class CoreValidationException : CoreException1
    {
        public string Name { get; set; }
        public CoreValidationException(string message,string name) : base($"Name : [{name}] - {message} at {DateTime.Now}")
        {
            Name = name;
        }
    }
}
