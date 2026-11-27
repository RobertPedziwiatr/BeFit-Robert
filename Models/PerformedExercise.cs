using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models;
public class PerformedExercise
{
    public int Id { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz sesję treningową.")]
    [Display(Name = "Sesja treningowa")]
    public int TrainingSessionId { get; set; }
    public TrainingSession? TrainingSession { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz rodzaj ćwiczenia.")]
    [Display(Name = "Rodzaj ćwiczenia")]
    public int ExerciseTypeId { get; set; }
    public ExerciseType? ExerciseType { get; set; }
    [Range(typeof(decimal), "0", "1000", ErrorMessage = "Obciążenie musi mieścić się w zakresie od 0 do 1000 kg.")]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Obciążenie (kg)")]
    public decimal WeightKg { get; set; }
    [Range(1, 100, ErrorMessage = "Liczba serii musi wynosić od 1 do 100.")]
    [Display(Name = "Liczba serii")]
    public int Sets { get; set; } = 1;
    [Range(1, 1000, ErrorMessage = "Liczba powtórzeń musi wynosić od 1 do 1000.")]
    [Display(Name = "Powtórzenia w serii")]
    public int Repetitions { get; set; } = 1;
    [Required] public string UserId { get; set; } = "";
}
