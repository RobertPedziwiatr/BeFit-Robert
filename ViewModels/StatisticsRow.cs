namespace BeFit.ViewModels;
public class StatisticsRow
{
    public string ExerciseName { get; init; } = "";
    public int TimesPerformed { get; init; }
    public int TotalRepetitions { get; init; }
    public decimal AverageWeight { get; init; }
    public decimal MaximumWeight { get; init; }
}
