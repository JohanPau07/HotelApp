using HotelApp.Infrastructure.Data;
using HotelApp.Domain.Interfaces;
using HotelApp.Domain.Models.Result;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace HotelApp.Infrastructure.Repositories;

public abstract class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    private const string ReadErrorMessage = "No se pudo consultar la base de datos. Inténtalo de nuevo más tarde.";

    // Códigos de error de SQL Server
    private const int ForeignKeyViolation = 547;
    private const int DuplicateIndexKey = 2601;
    private const int UniqueConstraintViolation = 2627;

    protected readonly HotelDbContext _context;

    protected BaseRepository(HotelDbContext context)
    {
        _context = context;
    }

    public virtual async Task<OperationResult> GetAllAsync()
    {
        try
        {
            var records = await _context.Set<TEntity>().AsNoTracking().ToListAsync();
            return OperationResult.Ok("Registros obtenidos", records);
        }
        catch (Exception)
        {
            return OperationResult.Fail(ReadErrorMessage);
        }
    }

    public virtual async Task<OperationResult> GetByIdAsync(Guid id)
    {
        try
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);
            if (entity is null) return OperationResult.Fail("Registro no encontrado");

            return OperationResult.Ok("Registro obtenido", entity);
        }
        catch (Exception)
        {
            return OperationResult.Fail(ReadErrorMessage);
        }
    }

    public virtual async Task<OperationResult> RemoveAsync(Guid id)
    {
        TEntity? entity;
        try
        {
            entity = await _context.Set<TEntity>().FindAsync(id);
        }
        catch (Exception)
        {
            return OperationResult.Fail(ReadErrorMessage);
        }

        if (entity is null) return OperationResult.Fail("Registro no encontrado");

        _context.Set<TEntity>().Remove(entity);
        return await SaveAsync("Registro eliminado");
    }

    // Busca la entidad, aplica los cambios y guarda; si la base de datos falla devuelve un mensaje en vez de lanzar la excepción
    protected async Task<OperationResult> UpdateEntityAsync(
        Guid id,
        string notFoundMessage,
        string okMessage,
        Action<TEntity> applyChanges)
    {
        TEntity? entity;
        try
        {
            entity = await _context.Set<TEntity>().FindAsync(id);
        }
        catch (Exception)
        {
            return OperationResult.Fail(ReadErrorMessage);
        }

        if (entity is null) return OperationResult.Fail(notFoundMessage);

        applyChanges(entity);
        return await SaveAsync(okMessage, entity);
    }

    protected async Task<OperationResult> SaveAsync(string okMessage, object? data = null)
    {
        try
        {
            await _context.SaveChangesAsync();
            return OperationResult.Ok(okMessage, data);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql)
        {
            return OperationResult.Fail(GetSqlErrorMessage(sql));
        }
        catch (Exception ex)
        {
            return OperationResult.Fail(ex.InnerException?.Message ?? ex.Message);
        }
    }

    // Traduce el código de error de SQL Server a un mensaje entendible
    private static string GetSqlErrorMessage(SqlException sql)
    {
        if (sql.Number == ForeignKeyViolation)
        {
            return "No se puede eliminar porque este registro está en uso por otros registros. Elimina o cambia primero los que dependen de él.";
        }

        if (sql.Number == DuplicateIndexKey || sql.Number == UniqueConstraintViolation)
        {
            return "Ya existe un registro con esos datos. Revisa el nombre o número e inténtalo de nuevo.";
        }

        return sql.Message;
    }
}