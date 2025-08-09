using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrinterApp.Domain.Entities
{
    public class Message
    {
        public string Content { get; set; }

        public Message(string content)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
        }
    }
}
