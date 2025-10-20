using System.Collections.Generic;
using MyApp2.Models;
 
public interface IAuthorService
{
    Task<IEnumerable<Author>> GetAllAuthorsAsync();
    Task<Author?> AddAsync(CreateAuthorDto dto);
 
 
 
}