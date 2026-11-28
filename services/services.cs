using Microsoft.VisualBasic;
using models;
using Spectre.Console;
using util;

namespace services;

// Day 1 Program
// public class OperatorServices
// {
//     public static int Addition(int firstnum, int secondnum) => firstnum + secondnum;
//     public static int Subtration(int firstnum, int secondnum) => firstnum - secondnum;
//     public static int Multiplication(int firstnum, int secondnum) => firstnum * secondnum;
//     public static int Division(int firstnum, int secondnum) => firstnum / secondnum;
// }

// public class AskValueServices
// {
//     public static T AskValue<T>(string input) { 
//         Console.Write(input);  
//         string? value = Console.ReadLine();
//         return (T)Convert.ChangeType(value, typeof(T)); 
//     }
// }

// Day 2 Program
public class CatServices
{
    // Create a List<Cat> to store cat records
    List<Cat> cats = new List<Cat>
    {
        new Cat
        {
            catId = 123,
            catName = "Cooper",
            catBreed = "Persian",
            catAge = 2,
            catColor = "Orange",
            catWeigth = 20.2,
            catIsVaccinated = true,
            catOwnerName = "Eorico Gonzales"
        },
        new Cat
        {
            catId = 456,
            catName = "Stormy",
            catBreed = "British Short Hair",
            catAge = 2,
            catColor = "Orange",
            catWeigth = 20.2,
            catIsVaccinated = true,
            catOwnerName = "Eorico Gonzales"
        }
    };
    public void RegisterCat(Cat cat)
    {
        cats.Add(cat);
    }
    public void ViewCats()
    {
         // TODO: Display all cats using Spectre.Console Table.
        var table = new Table()
        .Border(TableBorder.Rounded)
        .BorderColor(Color.Aqua)
        .Title("View Cats")
        .AddColumn("Cat ID")
        .AddColumn("Cat Name")
        .AddColumn("Cat Breed")
        .AddColumn("Cat Age")
        .AddColumn("Cat Color")
        .AddColumn("Cat Weight")
        .AddColumn("Cat Vaccine Status")
        .AddColumn("Cat Owner");

        foreach (var cat in cats)
        {
           table.AddRow(
            cat.catId.ToString(),
            cat.catName,
            cat.catBreed,
            cat.catAge.ToString(),
            cat.catColor,
            cat.catWeigth.ToString("F1"),
            cat.catIsVaccinated ? "[green]Yes[/]" : "[red]No[/]",
            cat.catOwnerName
           ); 
        }
       
        AnsiConsole.Write(table);
    }

    public void SearchCat(int catId)
    {
        // TODO: Find a cat using its ID.
        foreach (var cat in cats)
        {
            if (cat.catId == catId)
            {
                AnsiConsole.Write(cat.catName);
                break;
            }
        }
    }

    public void UpdateCat(int catId)
    {
         // TODO: Find and update an existing cat.
        var cat = cats.FirstOrDefault(c => c.catId == catId);

        if (cat == null)
        {
            AnsiConsole.MarkupLine($"[red]cat with ID: {catId} was not found[/]");
            return;
        }

        AnsiConsole.MarkupLine($"[green] Updating record for {cat.catName} (ID:{cat.catId}) [/]");
        cat.catName = Util.InputWords("Enter new Name: ", cat.catName, minimumLength: 4);
        cat.catBreed = Util.InputWords("Enter new Breed: ", cat.catBreed);
        cat.catAge = Util.InputNumber("Enter new Age: ", cat.catAge, minimumValue: 0);
        cat.catColor = Util.InputWords("Enter new Color: ", cat.catName, minimumLength: 4);
        cat.catWeigth = Util.InputNumber("Enter new Weight: ", cat.catWeigth, minimumValue: 0.1);
        cat.catIsVaccinated = AnsiConsole.Confirm("Current Status of Vaccine?: ", cat.catIsVaccinated);
        cat.catOwnerName = Util.InputWords("Enter new Cat Owner Name: ", cat.catName, minimumLength: 4);

        AnsiConsole.MarkupLine($"[green]Cat with Id: {cat.catId} successfully updated!.[/]");
    }

    public void DeleteCat(int catId)
    {
        // TODO: Find and remove an existing cat
        var cat = cats.FirstOrDefault(c => c.catId == catId);
         if (cat == null)
        {
            AnsiConsole.MarkupLine($"[red]cat with ID: {catId} was not found[/]");
            return;
        }

        bool confirm = AnsiConsole.Confirm(
            $"Are you sure you want to delete [yellow]{cat.catName} | (ID: {catId})?",
            defaultValue: false);

        if (confirm)
        {
            cats.Remove(cat);
            AnsiConsole.MarkupLine($"[green]Cat {cat.catName} (ID: {catId}) was successfully deleted");
        } else
        {
            AnsiConsole.MarkupLine("[yellow]Deletion canceled.[/]");
        }     
    }
}