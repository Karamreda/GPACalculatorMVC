using Microsoft.AspNetCore.Mvc;
using GPACalculatorMVC.Services;

namespace GPACalculatorMVC.Controllers
{
    public class SystemInfoController : Controller
    {
        private readonly IGPACalculationService _gpaService;
        private readonly ILogger<SystemInfoController> _logger;

        public SystemInfoController(IGPACalculationService gpaService, ILogger<SystemInfoController> logger)
        {
            _gpaService = gpaService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var systemInfo = new
            {
                GradingSystem = "Grading system out of 100",
                GPASystem = "GPA system out of 5.0",
                ConversionFormula = "GPA = (Grade - 50) ÷ 10",
                ReverseFormula = "Grade = (GPA × 10) + 50",
                PointsFormula = "Points = GPA × Credit Hours",
                MinimumPassingGrade = 50,
                MaximumGrade = 100,
                MinimumGPA = 0.0,
                MaximumGPA = 5.0,
                GradingScale = new[]
                {
                    new { Grade = "90-100", GPA = "4.0-5.0", Status = "Excellent", Color = "success" },
                    new { Grade = "80-89", GPA = "3.0-3.9", Status = "Very Good", Color = "primary" },
                    new { Grade = "65-79", GPA = "1.5-2.9", Status = "Good", Color = "info" },
                    new { Grade = "50-64", GPA = "0.0-1.4", Status = "Pass", Color = "warning" },
                    new { Grade = "Below 50", GPA = "Not Counted", Status = "Fail", Color = "danger" }
                }
            };

            return View(systemInfo);
        }

        [HttpGet]
        public JsonResult ConvertGrade(double grade)
        {
            try
            {
                var gpa = _gpaService.ConvertGradeToGPA(grade);
                var points1Hour = gpa * 1;
                var points3Hours = gpa * 3;

                return Json(new
                {
                    success = true,
                    grade = grade,
                    gpa = Math.Round(gpa, 2),
                    points1Hour = Math.Round(points1Hour, 2),
                    points3Hours = Math.Round(points3Hours, 2)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while converting grade");
                return Json(new { success = false, message = "An error occurred during conversion" });
            }
        }

        [HttpGet]
        public JsonResult ConvertGPA(double gpa)
        {
            try
            {
                var grade = _gpaService.ConvertGPAToGrade(gpa);
                var points1Hour = gpa * 1;
                var points3Hours = gpa * 3;

                return Json(new
                {
                    success = true,
                    gpa = gpa,
                    grade = Math.Round(grade, 1),
                    points1Hour = Math.Round(points1Hour, 2),
                    points3Hours = Math.Round(points3Hours, 2)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while converting GPA");
                return Json(new { success = false, message = "An error occurred during conversion" });
            }
        }
    }
}
