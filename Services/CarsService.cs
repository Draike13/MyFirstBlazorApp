using Microsoft.EntityFrameworkCore;
using MyFirstBlazorApp.Data;
using MyFirstBlazorApp.Models;

namespace MyFirstBlazorApp.Services;

public class CarsService
{
    private readonly AppDbContext _db;

    public CarsService(AppDbContext db)
    {
        _db = db;
    }

    // READ all
    public async Task<List<Car>> GetAllAsync()
    {
        return await _db.Cars.AsNoTracking().ToListAsync();
    }

    // CREATE
    public async Task<Car> AddAsync(Car car)
    {
        _db.Cars.Add(car);
        await _db.SaveChangesAsync();
        return car;
    }

    // UPDATE
    public async Task<bool> UpdateAsync(Car car)
    {
        _db.Cars.Update(car);
        return await _db.SaveChangesAsync() > 0;
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var car = await _db.Cars.FindAsync(id);
        if (car == null) return false;

        _db.Cars.Remove(car);
        return await _db.SaveChangesAsync() > 0;
    }
}
