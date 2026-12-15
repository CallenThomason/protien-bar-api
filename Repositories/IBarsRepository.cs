using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using protien_bar_api.Models;

namespace protien_bar_api.Repositories
{
    public interface IBarsRepository
    {
        Task<List<Bar>> GetAllAsync(); 
        Task<Bar?> GetByIdAsync(int id);
        Task<Bar> CreateAsync(Bar bar); 
        Task UpdateAsync(Bar bar); 
        Task DeleteAsync(Bar bar); 

    }
}