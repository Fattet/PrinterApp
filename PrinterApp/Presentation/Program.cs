using PrinterApp.Application.UseCases;
using PrinterApp.Infrastructure;
using PrinterApp.Presentation;

Prompt.Welcome();
// Compose dependencies
var logger = new ConsoleLogger();
var upperCaseFormatter = new UpperCaseFormatter();
var trimFormatter = new TrimFormatter();
var useCase = new PrintFormattedMessageUseCase(upperCaseFormatter, trimFormatter, logger);

// Execute app flow
var message = Prompt.AskForMessage();
useCase.Execute(message);
    

