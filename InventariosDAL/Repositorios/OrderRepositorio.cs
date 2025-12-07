using InventariosDAL.Data;
using InventariosDAL.Entidades;
using Microsoft.EntityFrameworkCore;   
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventariosDAL.Repositorios
{
    public class OrderRepositorio : IOrderRepositorio
    {
        private readonly AppDbContext _db;

        public OrderRepositorio(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _db.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product) 
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _db.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Order> AddAsync(Order order)
        {
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            return order;
        }

        public async Task UpdateAsync(Order order)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}