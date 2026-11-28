// See https://aka.ms/new-console-template for more information
using enums;
using models;
using services;
using Spectre.Console;
using util;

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
class Program
{
    static void Main(string[] args)
    {
        AnsiConsole.Write(
            new FigletText("Cooper CMS")
            .Centered()
            .Color(Color.Orange1)
        );

        // TODO: Continue displaying the menu
        // until the user chooses Exit.

        bool systemRun = true;
        CatServices catServices = new CatServices();
        Cat cat = new Cat();

        while (systemRun)
        {
            MenuType choice = AnsiConsole.Prompt(
                new SelectionPrompt<MenuType>()
                .Title("[yellow]Select an operation:[/]")
                .UseConverter(option => option switch
                {
                    MenuType.CatRegistration => "Register New Cat",
                    MenuType.ViewCats => "View All Cats",
                    MenuType.SearchOrFindCat => "Search Cats",
                    MenuType.UpdateCat => "Update Cat",
                    MenuType.DeleteCat => "Delete Cat",
                    MenuType.ExitProgram => "Exit",
                    _ => option.ToString()
                })
                .AddChoices(Enum.GetValues<MenuType>())
            );

            // TODO: Use switch to handle each operation.

            switch(choice)
            {
                case MenuType.CatRegistration:
                    var newCat = CatDetails();
                    catServices.RegisterCat(newCat);
                    break;
                case MenuType.ViewCats:
                    catServices.ViewCats();
                    break;
                case MenuType.SearchOrFindCat:
                    int updateId = Util.InputNumber<int>("Enter cat Id to update:", 0);
                    catServices.SearchCat(updateId);
                    break;
                case MenuType.DeleteCat:
                    int deleteId = Util.InputNumber<int>("Enter cat id to delete:", 0);
                    catServices.DeleteCat(deleteId);
                    break;
                case MenuType.ExitProgram:
                    systemRun = false;
                    AnsiConsole.MarkupLine($"[bold red]Exiting the program...[/]");
                    continue;
            }

            AnsiConsole.WriteLine();
            AnsiConsole.MarkupLine("[grey]Press any key to continue.[/]");
            Console.ReadKey(intercept: true);
            AnsiConsole.Clear();

        }
    }

    private static Cat CatDetails()
    {
        return new Cat
        {
           catId = Util.InputNumber<int>("Enter Cat ID", 0, minimumValue: 1),
            catName = Util.InputWords("Enter Cat Name", "Unknown", minimumLength: 4),
            catBreed = Util.InputWords("Enter Cat Breed", "Unknown"),
            catAge = Util.InputNumber<int>("Enter Cat Age", 0, minimumValue: 0),
            catColor = Util.InputWords("Enter Cat Color", "Unknown"),
            catWeigth = Util.InputNumber<double>("Enter Cat Weight", 0.0, minimumValue: 0.1),
            catIsVaccinated = AnsiConsole.Confirm("Is the cat vaccinated?", defaultValue: false),
            catOwnerName = Util.InputWords("Enter Owner Name", "Unknown", minimumLength: 4)
        };
    }
}