using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SoftwareDesignLab1.Pages;

public class Task4Model : PageModel
{
    public List<double> AllNumbers { get; set; } = new();
    public double Mean { get; set; }
    public double Variance { get; set; }
    public List<string> Labels { get; set; } = new();
    public List<int> Frequencies { get; set; } = new();

    public void OnPost()
    {
        Random rnd = new();

        // Генерация двух последовательностей по 40 вещественных чисел от 1 до 5
        var seq1 = Enumerable.Range(0, 40).Select(_ => 1 + rnd.NextDouble() * 4).ToList();
        var seq2 = Enumerable.Range(0, 40).Select(_ => 1 + rnd.NextDouble() * 4).ToList();

        AllNumbers = seq1.Concat(seq2).OrderBy(x => x).ToList();

        Mean = AllNumbers.Average();
        Variance = AllNumbers.Average(x => Math.Pow(x - Mean, 2));

        // Построение гистограммы на 10 равных интервалов
        int intervalCount = 10;
        double min = AllNumbers.Min();
        double max = AllNumbers.Max();
        double step = (max - min) / intervalCount;

        Labels = new();
        Frequencies = new();

        for (int i = 0; i < intervalCount; i++)
        {
            double start = min + i * step;
            double end = start + step;
            Labels.Add($"{start:N2} - {end:N2}");

            // Последний интервал включает max
            if (i == intervalCount - 1)
                Frequencies.Add(AllNumbers.Count(x => x >= start && x <= end));
            else
                Frequencies.Add(AllNumbers.Count(x => x >= start && x < end));
        }
    }
}