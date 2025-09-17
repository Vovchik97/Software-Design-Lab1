using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;

namespace SoftwareDesignLab1.Pages;

public class Task2Model : PageModel
{
    [BindProperty] 
    public string NumbersInput { get; set; } = string.Empty;
    
    public List<int> Result { get; set; } = new();
    public List<int> OriginalNumbers { get; set; } = new();

    public void OnPost()
    {
        if (string.IsNullOrWhiteSpace(NumbersInput))
        {
            return;
        }

        // Парсим числа с обработкой некорректных значений
        var numbers = new List<int>();
        var numberStrings = NumbersInput.Split(',', StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var numStr in numberStrings)
        {
            if (int.TryParse(numStr.Trim(), out int number))
            {
                numbers.Add(number);
            }
        }

        OriginalNumbers = numbers;
        
        // Находим элементы, встречающиеся ровно дважды
        Result = numbers
            .GroupBy(x => x)
            .Where(g => g.Count() == 2)
            .Select(g => g.Key)
            .ToList();
    }
}