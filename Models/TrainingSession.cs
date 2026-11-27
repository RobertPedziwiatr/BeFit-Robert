using System.ComponentModel.DataAnnotations;

namespace BeFit.Models;
public class TrainingSession : IValidatableObject
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Podaj datę i godzinę rozpoczęcia.")]
    [Display(Name = "Rozpoczęcie treningu")]
    [DataType(DataType.DateTime)]
    public DateTime StartAt { get; set; }
    [Required(ErrorMessage = "Podaj datę i godzinę zakończenia.")]
    [Display(Name = "Zakończenie treningu")]
    [DataType(DataType.DateTime)]
    public DateTime EndAt { get; set; }
    [StringLength(300, ErrorMessage = "Notatka może mieć najwyżej 300 znaków.")]
    [Display(Name = "Notatka (opcjonalnie)")]
    public string? Notes { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ICollection<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartAt == default || EndAt == default) yield break;
        if (EndAt <= StartAt)
            yield return new ValidationResult("Koniec treningu musi być później niż początek.", new[] { nameof(EndAt) });
        if (EndAt - StartAt > TimeSpan.FromHours(24))
            yield return new ValidationResult("Trening nie może trwać dłużej niż 24 godziny.", new[] { nameof(EndAt) });
        if (StartAt > DateTime.Now.AddMinutes(5))
            yield return new ValidationResult("Trening nie może rozpoczynać się w przyszłości.", new[] { nameof(StartAt) });
    }
}
