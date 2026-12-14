using System;
using System.Collections.Generic;

namespace HEPTEKSTIL.Interfaces;

public interface IGenericRepository<T> where T : class // Farklı modeller için ortak veritabanı işlemlerini tanımlar. T bir model türüdür ve class olmalıdır.
{
    Task<IEnumerable<T>> GetAllAsync(); // Tüm kayıtları getirir
    Task<IEnumerable<T>> GetAllAsync(params string[] includes);
    Task<T?> GetByIdAsync(int id); //ID ile kayıt getirir
    Task<T?> GetByIdAsync(int id, params string[] includes);// ID değerine göre kayıt getirirken ilişkili bilgileri de yükler.
    Task AddAsync(T entity); // Yeni kayıt ekler
    Task Update(T entity); // Var olan kaydı günceller
    Task Delete(int id); // Kayıt siler
    Task SaveAsync(); // Değişiklikleri kaydeder

}
