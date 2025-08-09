using PrinterApp.Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrinterApp.Domain.Entities;

namespace PrinterApp.Application.UseCases
{
    internal class PrintFormattedMessageUseCase
    {
        private readonly IFormatter _upperCaseFormatter;
        private readonly IFormatter _trimFormatter;
        private readonly ILogger _logger;

        public PrintFormattedMessageUseCase(IFormatter upperCaseFormatter, IFormatter trimFormatter, ILogger logger)
        {
            _upperCaseFormatter = upperCaseFormatter;
            _trimFormatter = trimFormatter;
            _logger = logger;
        }

        public void Execute(Message message)
        {
            var formated = _upperCaseFormatter.Format(message.Content);
            _trimFormatter.Format(formated);
            _logger.Log(formated);
        }
    }
}
