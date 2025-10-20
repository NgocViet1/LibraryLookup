using System.Collections.Generic;
using System.Threading.Tasks;
using MyApp2.Models;
 
public interface IPublisherRepository
{
    Task<IEnumerable<Publisher>> GetAllAsync();
    Task<Publisher?> GetByIdAsync(int id);
    Task<Publisher> AddAsync(Publisher publisher);
    Task<bool> UpdateAsync(Publisher publisher);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Publisher>> SearchAsync(string keyword);
 
    Task<Publisher?> GetByNameAsync(string name);
}