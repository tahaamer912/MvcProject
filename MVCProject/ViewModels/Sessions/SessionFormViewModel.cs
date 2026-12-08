using System.ComponentModel.DataAnnotations;

namespace MVCProject.ViewModels.Sessions
{
    /// <summary>
    /// Shared form fields and date-range validation for creating and updating sessions.
    /// </summary>
    public abstract class SessionFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 500 characters.")]
        [Display(Name = "Description")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Trainer is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid trainer.")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate <= DateTime.Now)
            {
                yield return new ValidationResult(
                    "Start date must be in the future.",
                    [nameof(StartDate)]);
            }

            if (EndDate <= StartDate)
            {
                yield return new ValidationResult(
                    "End date must be after start date.",
                    [nameof(EndDate)]);
            }
        }
    }
}
