using Microsoft.AspNetCore.Mvc;
using GPACalculatorMVC.Models;
using GPACalculatorMVC.Services;

namespace GPACalculatorMVC.Controllers
{
    public class GPAController : Controller
    {
        private readonly IGPACalculationService _gpaService;
        private readonly ILogger<GPAController> _logger;

        public GPAController(IGPACalculationService gpaService, ILogger<GPAController> logger)
        {
            _gpaService = gpaService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new GPACalculationViewModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult Calculate(GPACalculationViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Index", model);
                }

                var (isSuccess, errorMessage, result) = _gpaService.CalculateGrades(model);

                if (!isSuccess)
                {
                    ModelState.AddModelError("", errorMessage);
                    return View("Index", model);
                }

                model.Result = result;
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calculating GPA");
                ModelState.AddModelError("", "An unexpected error occurred");
                return View("Index", model);
            }
        }

        [HttpPost]
        public IActionResult AddSubject(GPACalculationViewModel model)
        {
            model.Subjects.Add(new SubjectViewModel
            {
                Name = $"Subject {model.Subjects.Count + 1}",
                Hours = 3
            });

            ModelState.Clear();
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult RemoveSubject(GPACalculationViewModel model, int index)
        {
            if (index >= 0 && index < model.Subjects.Count && model.Subjects.Count > 1)
            {
                model.Subjects.RemoveAt(index);
            }

            ModelState.Clear();
            return View("Index", model);
        }

        [HttpGet]
        public IActionResult Reset()
        {
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult ConvertGradeToGPA(double grade)
        {
            var gpa = _gpaService.ConvertGradeToGPA(grade);
            return Json(new { gpa });
        }

        [HttpGet]
        public JsonResult ConvertGPAToGrade(double gpa)
        {
            var grade = _gpaService.ConvertGPAToGrade(gpa);
            return Json(new { grade });
        }

        [HttpGet]
        public IActionResult SystemInfo()
        {
            var info = new
            {
                GradingSystem = "Grading system: 0 - 100 scale",
                GPASystem = "GPA system: 0.0 - 5.0",
                ConversionFormula = "GPA = (Grade - 50) ÷ 10",
                PointsFormula = "Points = GPA × Credit Hours",
                MinimumPassingGrade = 50,
                MaximumGrade = 100,
                MinimumGPA = 0.0,
                MaximumGPA = 5.0
            };

            return Json(info);
        }
    }
}
