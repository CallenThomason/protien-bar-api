using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using protien_bar_api.Dtos;

namespace protien_bar_api.Services
{
    public interface IBarServices
    {
        Task<List<ResponseBarDto>> GetAllAsync(); 
        Task<ResponseBarDto?> GetByIdAsync(int id); 
        Task<ResponseBarDto> CreateAsync(CreateBarDto dto); 
        Task<ResponseBarDto?> UpdateAsync(int id, UpdateBarDto dto);
        Task<bool> DeleteAsync(int id); 
    }
}