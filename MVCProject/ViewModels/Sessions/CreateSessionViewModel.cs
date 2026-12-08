using System.ComponentModel.DataAnnotations;

namespace MVCProject.ViewModels.Sessions
{
    public class CreateSessionViewModel : SessionFormViewModel
    {
        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25.")]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }
    }
}
