using GPACalculatorMVC.Models;
using GPACalculatorMVC.Services;

namespace GPACalculatorMVC.Services
{
    public class GPACalculationService : IGPACalculationService
    {
        public (bool IsSuccess, string ErrorMessage, GPAResultViewModel? Result) CalculateGrades(GPACalculationViewModel model)
        {
            try
            {
                if (!ValidateSubjects(model.Subjects, model.NewHours, out string errorMessage))
                {
                    return (false, errorMessage, null);
                }

                // Calculate current points
                double currentPoints = model.CurrentHours * model.CurrentGPA;

                // Calculate total hours after registration
                double totalHours = model.CurrentHours + model.NewHours;

                // Calculate required total points
                double requiredTotalPoints = totalHours * model.TargetGPA;

                // Calculate required new points for this semester
                double requiredNewPoints = requiredTotalPoints - currentPoints;

                // Check if target is achievable
                double maxPossiblePoints = model.NewHours * 5.0;
                bool isFeasible = requiredNewPoints <= maxPossiblePoints && requiredNewPoints >= 0;

                // Calculate total subject hours
                int totalSubjectHours = model.Subjects.Sum(s => s.Hours);

                // Calculate results for each subject
                var subjectResults = new List<SubjectResultViewModel>();

                foreach (var subject in model.Subjects)
                {
                    // Subject's ratio of total hours
                    double subjectRatio = (double)subject.Hours / totalSubjectHours;

                    //  points for this subject
                    double requiredPoints = requiredNewPoints * subjectRatio;

                    //  GPA for this subject
                    double requiredGPA = requiredPoints / subject.Hours;

                    //  grade (GPA * 10 + 50)
                    double requiredGrade = Math.Max(0, Math.Min(100, (requiredGPA * 10) + 50));

                    subjectResults.Add(new SubjectResultViewModel
                    {
                        Name = subject.Name,
                        Hours = subject.Hours,
                        RequiredPoints = Math.Round(requiredPoints, 2),
                        RequiredGPA = Math.Round(requiredGPA, 2),
                        RequiredGrade = Math.Round(requiredGrade, 1)
                    });
                }

                var result = new GPAResultViewModel
                {
                    CurrentPoints = Math.Round(currentPoints, 2),
                    RequiredTotalPoints = Math.Round(requiredTotalPoints, 2),
                    RequiredNewPoints = Math.Round(requiredNewPoints, 2),
                    TotalHours = totalHours,
                    IsFeasible = isFeasible,
                    SubjectResults = subjectResults
                };

                return (true, string.Empty, result);
            }
            catch (Exception ex)
            {
                return (false, $"An error occurred during calculation: {ex.Message}", null);
            }
        }

        public bool ValidateSubjects(List<SubjectViewModel> subjects, double newHours, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (subjects == null || !subjects.Any())
            {
                errorMessage = "At least one subject must be added";
                return false;
            }

            // Check total hours
            int totalSubjectHours = subjects.Sum(s => s.Hours);
            if (totalSubjectHours != newHours)
            {
                errorMessage = $"Total subject hours ({totalSubjectHours}) must equal the registered hours ({newHours})";
                return false;
            }

            // Check duplicate subjects
            var duplicateSubjects = subjects
                .GroupBy(s => s.Name?.Trim().ToLower())
                .Where(g => g.Count() > 1 && !string.IsNullOrWhiteSpace(g.Key))
                .Select(g => g.Key);

            if (duplicateSubjects.Any())
            {
                errorMessage = $"Duplicate subjects found: {string.Join(", ", duplicateSubjects)}";
                return false;
            }

            return true;
        }

        public double ConvertGradeToGPA(double grade)
        {
            return Math.Max(0, Math.Min(5, (grade - 50) / 10.0));
        }

        public double ConvertGPAToGrade(double gpa)
        {
            return Math.Max(0, Math.Min(100, (gpa * 10) + 50));
        }

        public double CalculatePoints(double grade, int hours)
        {
            var gpa = ConvertGradeToGPA(grade);
            return gpa * hours;
        }
    }
}
