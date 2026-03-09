using System;
using System.Collections.Generic;
using System.Text;

namespace HR_management_project.Data
{
    public interface IDataStore
    {
        Task<TEntity> GetData<TEntity, TKey>(TKey key) where TEntity : IEntity<TKey>;
        Task<List<T>> GetList<T>();
        Task<T> Add<T>(T data);
        Task Delete<T>(T data);
        Task Update<TEntity, TKey>(TEntity data) where TEntity : IEntity<TKey>;
        public void PrintAllData();

    }
}
