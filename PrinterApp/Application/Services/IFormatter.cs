using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrinterApp.Application.Services
{
    internal interface IFormatter
    {
        string Format(string input);
    }
}
