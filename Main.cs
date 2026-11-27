// See https://aka.ms/new-console-template for more information
using Spectre.Console;

// Day 1 Program
// class Program
// {
//     public static void Main(string[] args)
//     {
//         AnsiConsole.Write(
//             new FigletText("Calculator")
//             .Centered()
//             .Color(Color.Red)
//         );

//         var firstValueInput = AskValueServices.AskValue<int>("Input your first value: ");
//         var secondValueInput = AskValueServices.AskValue<int>("Input your second value:");

//         OperatorType choice = AnsiConsole.Prompt(
//             new SelectionPrompt<OperatorType>()
//                 .Title("[green]Choose your operation:[/]")
//                 .AddChoices(
//                    Enum.GetValues<OperatorType>()
//                 )
//         );

//         int result = choice switch
//         {
//             OperatorType.Addition => OperatorServices.Addition(firstValueInput, secondValueInput),
//             OperatorType.Subtraction => OperatorServices.Subtration(firstValueInput, secondValueInput),
//             OperatorType.Multiplication => OperatorServices.Multiplication(firstValueInput, secondValueInput),
//             OperatorType.Division => OperatorServices.Division(firstValueInput, secondValueInput),
//             _ => 0
//         };

//         AnsiConsole.Write(
//             new Rule($"[green]result: {result}[/]")
//         );
//     }
// }

// Day 2 Program
