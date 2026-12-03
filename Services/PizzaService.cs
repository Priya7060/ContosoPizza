using ContosoPizza.Data;
using ContosoPizza.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoPizza.Services;

public class PizzaService
{
    private readonly PizzaContext _context;

    public PizzaService(PizzaContext context)
    {
        _context = context;
    }

    public List<Pizza> GetAll() =>
        _context.Pizzas.AsNoTracking().ToList();

    public Pizza? Get(int id) =>
        _context.Pizzas.AsNoTracking().FirstOrDefault(p => p.Id == id);

    public void Add(Pizza pizza)
    {
        pizza.Id = 0;
        _context.Pizzas.Add(pizza);
        _context.SaveChanges();
    }

    public void Update(Pizza pizza)
    {
        var existing = _context.Pizzas.Find(pizza.Id);
        if (existing is null) return;

        existing.Name = pizza.Name;
        existing.IsGlutenFree = pizza.IsGlutenFree;
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var pizza = _context.Pizzas.Find(id);
        if (pizza is null) return;

        _context.Pizzas.Remove(pizza);
        _context.SaveChanges();
    }
}