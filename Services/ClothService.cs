using Microsoft.EntityFrameworkCore;
using ClothingAPI.Data;
using ClothingAPI.Models;

namespace ClothingAPI.Services
{
    public class ClothService
    {
        private readonly ClothingDbContext _context;

        public ClothService(ClothingDbContext context)
        {
            _context = context;
        }

        // Create
        public async Task<Cloth> AddClothAsync(int userId, Cloth cloth)
        {
            cloth.UserId = userId;
            cloth.CreatedAt = DateTime.UtcNow;
            cloth.UpdatedAt = DateTime.UtcNow;

            _context.Clothes.Add(cloth);
            await _context.SaveChangesAsync();

            return cloth;
        }

        // Read
        public async Task<Cloth?> GetClothByIdAsync(int id, int userId)
        {
            return await _context.Clothes.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        }

        public async Task<List<Cloth>> GetUserClothesAsync(int userId)
        {
            return await _context.Clothes.Where(c => c.UserId == userId).ToListAsync();
        }

        public async Task<List<Cloth>> GetClothesByCategoryAsync(int userId, string category)
        {
            return await _context.Clothes
                .Where(c => c.UserId == userId && c.Category.ToLower() == category.ToLower())
                .ToListAsync();
        }

        public async Task<List<Cloth>> GetClothesByColorAsync(int userId, string color)
        {
            return await _context.Clothes
                .Where(c => c.UserId == userId && c.Color.ToLower() == color.ToLower())
                .ToListAsync();
        }

        public async Task<List<Cloth>> GetClothesBySeasonAsync(int userId, string season)
        {
            return await _context.Clothes
                .Where(c => c.UserId == userId && c.Season != null && c.Season.ToLower() == season.ToLower())
                .ToListAsync();
        }

        // Update
        public async Task<Cloth?> UpdateClothAsync(int id, int userId, Cloth updatedCloth)
        {
            var cloth = await GetClothByIdAsync(id, userId);
            if (cloth == null)
                return null;

            cloth.Name = updatedCloth.Name;
            cloth.Description = updatedCloth.Description;
            cloth.Category = updatedCloth.Category;
            cloth.Color = updatedCloth.Color;
            cloth.Brand = updatedCloth.Brand;
            cloth.Size = updatedCloth.Size;
            cloth.Material = updatedCloth.Material;
            cloth.Season = updatedCloth.Season;
            cloth.Price = updatedCloth.Price;
            cloth.Condition = updatedCloth.Condition;
            cloth.UpdatedAt = DateTime.UtcNow;

            // Only update image if a new one is provided
            if (!string.IsNullOrEmpty(updatedCloth.ImageUrl))
                cloth.ImageUrl = updatedCloth.ImageUrl;

            _context.Clothes.Update(cloth);
            await _context.SaveChangesAsync();

            return cloth;
        }

        // Delete
        public async Task<bool> DeleteClothAsync(int id, int userId)
        {
            var cloth = await GetClothByIdAsync(id, userId);
            if (cloth == null)
                return false;

            _context.Clothes.Remove(cloth);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> GetUserClothCountAsync(int userId)
        {
            return await _context.Clothes.CountAsync(c => c.UserId == userId);
        }
    }
}