using CarApi.Models;

namespace CarApi.ViewModels
{
    public class CarPageViewModel
    {
        public List<Car> Cars { get; set; } = new List<Car>();
        public Car NewCar { get; set; } = new Car();
        public Car UpdateCar { get; set; } = new Car();
        public List<string> Errors { get; set; } = new List<string>();
    }
}