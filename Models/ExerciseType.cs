using System.ComponentModel.DataAnnotations;

namespace BeFit.Models;
public class ExerciseType
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Podaj nazwę ćwiczenia.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa musi mieć od 2 do 100 znaków.")]
    [Display(Name = "Nazwa ćwiczenia")]
    public string Name { get; set; } = "";
    [StringLength(300, ErrorMessage = "Opis może mieć maksymalnie 300 znaków.")]
    [Display(Name = "Opis (opcjonalnie)")]
    public string? Description { get; set; }
    public ICollection<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();
}
