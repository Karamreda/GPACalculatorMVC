using System.ComponentModel.DataAnnotations;

namespace GPACalculatorMVC.Models
{
    public class GPACalculationViewModel
    {
        [Required(ErrorMessage = "Current hours are required")]
        [Range(0, double.MaxValue, ErrorMessage = "Current hours must be greater than zero")]
        [Display(Name = "Current Earned Hours")]
        public double CurrentHours { get; set; }

        [Required(ErrorMessage = "Current GPA is required")]
        [Range(0, 5, ErrorMessage = "GPA must be between 0 and 5")]
        [Display(Name = "Current GPA")]
        public double CurrentGPA { get; set; }

        [Required(ErrorMessage = "New registered hours are required")]
        [Range(1, 30, ErrorMessage = "Registered hours must be between 1 and 30")]
        [Display(Name = "New Registered Hours (This Term)")]
        public double NewHours { get; set; }

        [Required(ErrorMessage = "Target GPA is required")]
        [Range(0, 5, ErrorMessage = "Target GPA must be between 0 and 5")]
        [Display(Name = "Target GPA")]
        public double TargetGPA { get; set; }

        public List<SubjectViewModel> Subjects { get; set; } = new List<SubjectViewModel>
        {
            new SubjectViewModel { Name = "Subject 1", Hours = 3 },
            new SubjectViewModel { Name = "Subject 2", Hours = 3 },
            new SubjectViewModel { Name = "Subject 3", Hours = 3 }
        };

        // Results
        public GPAResultViewModel? Result { get; set; }
        public bool HasResult => Result != null;
    }

    public class SubjectViewModel
    {
        [Required(ErrorMessage = "Subject name is required")]
        [StringLength(100, ErrorMessage = "Subject name must be less than 100 characters")]
        [Display(Name = "Subject Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject hours are required")]
        [Range(1, 4, ErrorMessage = "Subject hours must be between 1 and 4")]
        [Display(Name = "Subject Hours")]
        public int Hours { get; set; } = 3;
    }

    public class GPAResultViewModel
    {
        public double CurrentPoints { get; set; }
        public double RequiredTotalPoints { get; set; }
        public double RequiredNewPoints { get; set; }
        public double TotalHours { get; set; }
        public bool IsFeasible { get; set; }
        public List<SubjectResultViewModel> SubjectResults { get; set; } = new List<SubjectResultViewModel>();

        public string FeasibilityMessage => IsFeasible
            ? "The target is achievable"
            : "The target is difficult to achieve - you may need to reconsider your target GPA";
    }

    public class SubjectResultViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int Hours { get; set; }
        public double RequiredPoints { get; set; }
        public double RequiredGPA { get; set; }
        public double RequiredGrade { get; set; }

        public string GradeStatus => RequiredGrade switch
        {
            > 100 => "Impossible",
            < 50 => "Fail",
            >= 90 => "Excellent",
            >= 80 => "Very Good",
            >= 65 => "Good",
            >= 50 => "Pass",
            _ => "Fail"
        };

        public string GradeStatusClass => GradeStatus switch
        {
            "Excellent" => "badge-excellent",
            "Very Good" => "badge-very-good",
            "Good" => "badge-good",
            "Pass" => "badge-acceptable",
            "Fail" => "badge-fail",
            "Impossible" => "badge-impossible",
            _ => "badge-default"
        };
    }
}
