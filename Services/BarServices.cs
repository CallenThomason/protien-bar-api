using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using protien_bar_api.Dtos;
using protien_bar_api.Models;
using protien_bar_api.Repositories;

namespace protien_bar_api.Services
{
    public class BarServices : IBarServices
    {
        private readonly IBarsRepository _repo; 
        public BarServices(IBarsRepository repo)
        {
            _repo = repo; 
        }
        public async Task<ResponseBarDto> CreateAsync(CreateBarDto dto)
        {
            Bar bar = new Bar(); 
            bar.Name = dto.Name; 
            bar.Brand = dto.Brand; 
            bar.Calories = dto.Calories; 
            bar.Protein = dto.Protein; 
            bar.HasTried = dto.HasTried; 
            bar.Review = dto.Review; 
            bar.Rating = dto.Rating; 

            Bar saved = await _repo.CreateAsync(bar); 
            return ToDto(saved); 
        }

        public async Task<List<ResponseBarDto>> GetAllAsync()
        {
            List<Bar> bars = await _repo.GetAllAsync(); 
            return bars.Select(ToDto).ToList(); 
        }

        public async Task<ResponseBarDto?> GetByIdAsync(int id)
        {
           Bar? bar = await _repo.GetByIdAsync(id); 
           if(bar is null)
            {
                return null; 
            }
           
            return ToDto(bar); 
        }

        private static ResponseBarDto ToDto(Bar bar)
        {
            return new ResponseBarDto
            {
                Id = bar.Id, 
                Name = bar.Name, 
                Brand = bar.Brand,
                Protein = bar.Protein, 
                Calories = bar.Calories,
                HasTried = bar.HasTried, 
                Review = bar.Review, 
                Rating = bar.Rating
            }; 
        }

        public async Task<ResponseBarDto?> UpdateAsync(int id, UpdateBarDto dto)
        {
            Bar? bar = await _repo.GetByIdAsync(id); 
            if(bar is null)
            {
                return null; 
            }
             bar.Name = dto.Name; 
            bar.Brand = dto.Brand; 
            bar.Calories = dto.Calories; 
            bar.Protein = dto.Protein; 
            bar.HasTried = dto.HasTried; 
            bar.Review = dto.Review; 
            bar.Rating = dto.Rating; 

            await _repo.UpdateAsync(bar); 
            return ToDto(bar); 
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Bar? bar = await _repo.GetByIdAsync(id); 
            if(bar is null)
            {
                return false;
            }
            await _repo.DeleteAsync(bar); 
            return true; 
        }
    }
}