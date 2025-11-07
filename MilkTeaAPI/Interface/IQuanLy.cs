using System;
using System.Collections.Generic;

namespace MilkTea_API.Interfaces
{
    public interface IQuanLy<T> where T : class
    {
        // CRUD cơ bản
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(string id);
        Task<T> CreateAsync(T entity);
        Task<T> UpdateAsync(string id, T entity);
        Task<bool> DeleteAsync(string id);

        // Tìm kiếm
        Task<IEnumerable<T>> SearchAsync(string keyword);
    }
}