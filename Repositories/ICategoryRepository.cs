using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp2.Models;
 
public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category> AddAsync(Category category);
    Task<bool> UpdateAsync(Category category);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Category>> SearchAsync(string keyword);
        Task<Category?> GetByNameAsync(string name);
 
}