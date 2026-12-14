using System;
using HEPTEKSTIL.Data;
using HEPTEKSTIL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HEPTEKSTIL.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    public async Task<IEnumerable<T>> GetAllAsync(params string[] includes)
    {
        IQueryable<T> query = _dbSet;

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.ToListAsync();
    }
    // Veritabanı bağlantısını tutar
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    // Tüm kayıtları asenkron olarak listeler.
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    // ID değerine göre kaydı ve istenen ilişkili bilgileri getirir.
    public async Task<T?> GetByIdAsync(int id, params string[] includes)
    {
        IQueryable<T> query = _dbSet;

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }
    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    // Yeni kayıt ekler ve veritabanına kaydeder
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task Update(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    // ID değerine göre kaydı bulur ve siler
    public async Task Delete(int id)
    {
        var entity = await _dbSet.FindAsync(id);

        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    // Yapılan değişiklikleri veritabanına kaydeder
    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }


}
