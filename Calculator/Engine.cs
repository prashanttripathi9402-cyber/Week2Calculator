using System.Globalization;

namespace Calculator;

internal sealed class Engine
{
    private static readonly CultureInfo Format = CultureInfo.InvariantCulture;
    private decimal left;
    private string pending = "";
    private bool fresh = true, error;
    public string Display { get; private set; } = "0";
    public string History => error ? "Press C or enter a number" :
        pending == "" ? "" : $"{left.ToString(Format)} {pending}";

    private void Reset(string? message = null)
    {
        left = 0;
        pending = "";
        fresh = true;
        error = message != null;
        Display = message ?? "0";
    }

    public void Press(string key)
    {
        if (key == "C") { Reset(); return; }
        if (key == "." || (key.Length == 1 && char.IsAsciiDigit(key[0])))
        {
            // Start a new operand after an operator, result or error.
            if (error) Reset();
            if (fresh) Display = "0";
            fresh = false;
            if (key == ".")
            {
                if (!Display.Contains('.')) Display += ".";
            }
            else if (Display.Count(char.IsAsciiDigit) < 16)
                Display = Display switch { "0" => key, "-0" => "-" + key, _ => Display + key };
            return;
        }
        if (error) return;
        if (key == "CE") { Display = "0"; fresh = false; return; }
        if (key == "⌫")
        {
            if (!fresh) Display = Display.TrimStart('-').Length <= 1 ? "0" : Display[..^1];
            return;
        }
        if (key == "±")
        {
            if (fresh && pending != "") Display = "0";
            Display = Display.StartsWith('-') ? Display[1..] : "-" + Display;
            fresh = false;
            return;
        }
        if (key is not ("+" or "−" or "×" or "÷" or "=")) return;
        // Consecutive operators replace the selection. Ignore incomplete equals.
        if (fresh && pending != "")
        {
            if (key != "=") pending = key;
            return;
        }
        decimal right = decimal.Parse(Display, Format);
        try
        {
            left = pending switch
            {
                "+" => left + right, "−" => left - right,
                "×" => left * right, "÷" => left / right,
                _ => right
            };
            Display = left.ToString("0.############################", Format);
            pending = key == "=" ? "" : key;
            fresh = true;
        }
        catch (DivideByZeroException) { Reset("Cannot divide by zero"); }
        catch (OverflowException) { Reset("Number too large"); }
    }
}
