using CarApi.Data;
using CarApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CarApi.Services
{
    public class CarService
    {
        private readonly CarDbContext _context;

        public CarService(CarDbContext context)
        {
            _context = context;
        }




        public async Task<List<Car>> GetAllCarsAsync()
        {
            return await _context.Cars.ToListAsync();
        }





        public async Task<Car?> GetCarByIdAsync(int id)
        {
            return await _context.Cars.FirstOrDefaultAsync(car => car.Id == id);
        }





        public async Task<List<Car>> GetCarsByBrandAsync(string brand)
        {
            return await _context.Cars
                .Where(car => car.Brand != null && car.Brand.ToLower() == brand.ToLower())
                .ToListAsync();
        }





        public async Task<Car> AddCarAsync(Car newCar)
        {
            await _context.Cars.AddAsync(newCar);
            await _context.SaveChangesAsync();

            return newCar;
        }





        public async Task<Car?> UpdateCarAsync(int id, Car updatedCar)
        {
            Car? car = await GetCarByIdAsync(id);

            if (car == null)
            {
                return null;
            }

            car.Brand = updatedCar.Brand;
            car.Model = updatedCar.Model;
            car.Year = updatedCar.Year;
            car.Color = updatedCar.Color;
            car.Mileage = updatedCar.Mileage;
            car.HorsePower = updatedCar.HorsePower;
            car.IsAvailable = updatedCar.IsAvailable;

            await _context.SaveChangesAsync();

            return car;
        }





        public async Task<bool> DeleteCarAsync(int id)
        {
            Car? car = await GetCarByIdAsync(id);

            if (car == null)
            {
                return false;
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();

            return true;
        }




        public async Task<List<Car>> SearchCarsAsync(string? brand, int? minYear, bool? available)
        {
            IQueryable<Car> query = _context.Cars;

            if (!string.IsNullOrWhiteSpace(brand))
            {
                query = query.Where(car => car.Brand != null && car.Brand.ToLower() == brand.ToLower());
            }

            if (minYear.HasValue)
            {
                query = query.Where(car => car.Year >= minYear.Value);
            }

            if (available.HasValue)
            {
                query = query.Where(car => car.IsAvailable == available.Value);
            }

            return await query.ToListAsync();
        }



    }
}
