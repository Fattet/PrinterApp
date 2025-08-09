using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrinterApp.Application.Services;

namespace PrinterApp.Infrastructure
{
    internal class TrimFormatter : IFormatter
    {
        public string Format(string input)
        {
            return input.Trim();
        }
    }
}
