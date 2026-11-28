using models;
using Spectre.Console;

namespace util;

public class Util
{
    public static string InputWords
    (
        string InputText, 
        string defaultValue,
        int minimumLength = 0    
    )
    {
        return AnsiConsole.Prompt
        (
            new TextPrompt<string>($"[bold] {InputText} [/]")
                .DefaultValue(defaultValue)
                .Validate(input =>
                {
                    if (input.Length < minimumLength)
                    {
                        return ValidationResult.Error(
                            $"[red]The Value must be at least {minimumLength} characters long[/]"
                            );
                    }

                    return ValidationResult.Success();
                })
        );
    }

    public static T InputNumber<T>
    (
        string inputText,
        T defaultValue,
        T? minimumValue = null

    ) where T : struct, IComparable<T>
    {
        return AnsiConsole.Prompt(
            new TextPrompt<T>($"[bold] {inputText} [/]")
            .DefaultValue(defaultValue)
            .Validate(value =>
            {
                if (minimumValue.HasValue && value.CompareTo(minimumValue.Value) < 0)
                {
                     return ValidationResult.Error(
                            $"[red]The Value must be greater than or equal to {minimumValue}[/]"
                            );
                }

                return ValidationResult.Success();
            })
        );
    }
}