using GPACalculatorMVC.Models;

namespace GPACalculatorMVC.Services
{
    public interface IGPACalculationService
    {
        (bool IsSuccess, string ErrorMessage, GPAResultViewModel? Result) CalculateGrades(GPACalculationViewModel model);
        double ConvertGradeToGPA(double grade);
        double ConvertGPAToGrade(double gpa);
        double CalculatePoints(double grade, int hours);
        bool ValidateSubjects(List<SubjectViewModel> subjects, double newHours, out string errorMessage);
    }
}