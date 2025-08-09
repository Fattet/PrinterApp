using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrinterApp.Domain.Entities;

namespace PrinterApp.Presentation
{
    internal static class Prompt
    {
        public static void Welcome()
        {
            Console.WriteLine("Welcome to the Printer App!");
            Console.WriteLine("This application allows you to format, log and print your messages.");
            Console.WriteLine("Please follow the prompts to get started.");
        }

        public static Message AskForMessage()
        {
            Console.WriteLine("\nPlease enter the message you would like to print: ");
            string? input = Console.ReadLine();

            // Ensure input is not null or empty to avoid CS8604
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Message content cannot be null or empty.");
            }

            return new Message(input);
        }
    }
}
