using CarApi.Models;
using CarApi.Services;
using CarApi.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CarApi.Controllers
{
    public class CarMvcController : Controller
    {
        private readonly CarService _carService;
        private readonly CarValidationService _validationService;

        public CarMvcController(CarService carService, CarValidationService validationService)
        {
            _carService = carService;
            _validationService = validationService;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            CarPageViewModel viewModel = new CarPageViewModel
            {
                Cars = await _carService.GetAllCarsAsync()
            };

            return View(viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> Create(Car newCar)
        {
            List<string> validationErrors = _validationService.ValidateCar(newCar);

            if (validationErrors.Count > 0)
            {
                TempData["Errors"] = string.Join(" | ", validationErrors);
                return RedirectToAction("Index");
            }

            await _carService.AddCarAsync(newCar);

            return RedirectToAction("Index");
        }



        [HttpPost]
        public async Task<IActionResult> Update(int id, Car updatedCar)
        {
            List<string> validationErrors = _validationService.ValidateCar(updatedCar);

            if (validationErrors.Count > 0)
            {
                TempData["Errors"] = string.Join(" | ", validationErrors);
                return RedirectToAction("Index");
            }

            Car? car = await _carService.UpdateCarAsync(id, updatedCar);

            if (car == null)
            {
                TempData["Errors"] = $"Car with ID {id} not found.";
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }





        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _carService.DeleteCarAsync(id);

            return RedirectToAction("Index");
        }
    }
}