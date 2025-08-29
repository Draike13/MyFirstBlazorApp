using MyFirstBlazorApp.Models;

namespace MyFirstBlazorApp.Services;

public class AddCarService
{
    private readonly CarsService _cars;

    public AddCarService(CarsService cars)
    {
        _cars = cars;
        Model = new CarForm();
    }

    // --- dialog + form state ---
    public bool IsOpen { get; private set; }
    public CarForm Model { get; private set; }
    public string? Error { get; private set; }

    // notify UI to re-render when state changes
    public event Action? Changed;

    // tell listeners when a car was created
    public event Action<Car>? Created;

    public void Open()
    {
        Model = new CarForm();   // fresh form each time
        Error = null;
        IsOpen = true;
        Changed?.Invoke();
    }

    public void Close()
    {
        IsOpen = false;
        Changed?.Invoke();
    }

    public async Task SaveAsync()
    {
        try
        {
            var entity = new Car
            {
                Vin     = Model.Vin,
                Make    = Model.Make!,
                Model   = Model.Model!,
                Year    = Model.Year,
                Trim    = Model.Trim ?? "",
                Color   = Model.Color ?? "",
                Mileage = Model.Mileage ?? "",
                Notes   = Model.Notes ?? ""
            };

            var created = await _cars.AddAsync(entity);

            Error = null;
            IsOpen = false;
            Created?.Invoke(created);
            Changed?.Invoke();
        }
        catch (Exception ex)
        {
            Error = ex.Message;
            Changed?.Invoke();
        }
    }
}
