using CarApi.Models;
using CarApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarController : ControllerBase
    {
        private readonly CarService _carService;
        private readonly CarValidationService _validateService;

        public CarController(CarService carService, CarValidationService validationService)
        {
            _carService = carService;
            _validateService = validationService;
        }





        [HttpGet]
        public async Task<ActionResult<List<Car>>> GetAllCars()
        {
            return Ok(await _carService.GetAllCarsAsync());
        }





        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetCarById(int id)
        {
            Car? car = await _carService.GetCarByIdAsync(id);

            if (car == null)
            {
                return NotFound($"Car with ID {id} not found.");
            }

            return Ok(car);
        }




        [HttpGet("brand/{brand}")]
        public async Task<ActionResult<List<Car>>> GetCarsByBrand(string brand)
        {
            return Ok(await _carService.GetCarsByBrandAsync(brand));
        }




        [HttpPost]
        public async Task<ActionResult<Car>> AddCar(Car newCar)
        {
            List<string> validationErrors = _validateService.ValidateCar(newCar);

            if (validationErrors.Count > 0)
            {
                return BadRequest(validationErrors);
            }

            Car createdCar = await _carService.AddCarAsync(newCar);

            return CreatedAtAction(nameof(GetCarById), new { id = createdCar.Id }, createdCar);
        }




        [HttpPut("{id}")]
        public async Task<ActionResult<Car>> UpdateCar(int id, Car updatedCar)
        {
            List<string> validationErrors = _validateService.ValidateCar(updatedCar);

            if (validationErrors.Count > 0)
            {
                return BadRequest(validationErrors);
            }

            Car car = await _carService.UpdateCarAsync(id, updatedCar);

            if (car == null)
            {
                return NotFound($"Car with ID {id} not found.");
            }

            return Ok(car);
        }





        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCar(int id)
        {
            bool deleted = await _carService.DeleteCarAsync(id);

            if (!deleted)
            {
                return NotFound($"Car with ID {id} not found.");
            }

            return NoContent();
        }



        [HttpGet("search")]
        public async Task<ActionResult<List<Car>>> SearchCar(
            [FromQuery] string? brand,
            [FromQuery] int? minYear,
            [FromQuery] bool? available)
        {
            List<Car> cars = await _carService.SearchCarsAsync(brand, minYear, available);

            return Ok(cars);
        }
    }
}
