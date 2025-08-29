using System.ComponentModel.DataAnnotations;

namespace MyFirstBlazorApp.Models;

public class CarForm
{
    [Required(ErrorMessage = "Vehicle Identification Number(VIN) is required")]
    public string? Vin { get; set; }

    [Required(ErrorMessage = "Car make is required")]
    public string? Make { get; set; }

    [Required(ErrorMessage = "Car model is required")]
    public string? Model { get; set; }

    [Required(ErrorMessage = "Car year is required")]
    [Range(1886, 2100, ErrorMessage = "Year must be between 1886 and 2100")]
    public int Year { get; set; }

    public string? Trim { get; set; }

    public string? Color { get; set; }

    public string? Mileage { get; set; }

    public string? Notes { get; set; }
}
