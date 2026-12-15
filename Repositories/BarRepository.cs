using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using protien_bar_api.Data;
using protien_bar_api.Models;

namespace protien_bar_api.Repositories
{
    public class BarRepository : IBarsRepository
    {
        private readonly AppDbContext _db; 
        public BarRepository(AppDbContext db)
        {
            _db = db; 
        }
        public async Task<Bar> CreateAsync(Bar bar)
        {
           _db.Bars.Add(bar); 
           await _db.SaveChangesAsync(); 
           return bar; 
        }

        public async Task DeleteAsync(Bar bar)
        {
            _db.Bars.Remove(bar); 
            await _db.SaveChangesAsync(); 
        }

        public async Task<List<Bar>> GetAllAsync()
        {
           return await _db.Bars.ToListAsync(); 
        }

        public async Task<Bar?> GetByIdAsync(int id)
        {
           return await _db.Bars.FindAsync(id); 
        }

        public async Task UpdateAsync(Bar bar)
        {
            _db.Bars.Update(bar); 
            await _db.SaveChangesAsync(); 
        }
    }
}