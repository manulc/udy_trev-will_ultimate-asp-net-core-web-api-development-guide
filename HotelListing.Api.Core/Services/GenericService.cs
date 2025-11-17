using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Core.Contracts;
using HotelListing.Api.Data;
using Microsoft.EntityFrameworkCore;
using HotelListing.Api.Core.Exceptions;
using HotelListing.Api.Core.Models.Common;

namespace HotelListing.Api.Core.Services;

/*
    Nota: En este caso, usamos directamente Entity Framework como patrón Repositorio en la capa de Servicio (EF implementa el patrón Repositorio).
    Otro enfoque sería crear un nuevo Repositorio que utilice Entity Framework y usar ese Repositorio en esta capa de Servicio. Este tipo de enfoque
    se suele usar más en Arquitecturas Limpias.
*/

public class GenericService<T> : IGenericService<T> where T : class
{
    private readonly HotelListingDbContext _context;
    private readonly IMapper _mapper;

    public GenericService(HotelListingDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<TResult> GetByIdAsync<TResult>(int id) => _mapper.Map<TResult>(await GetEntityById(id));

    public Task<List<TResult>> GetAllAsync<TResult>() =>
        _context.Set<T>()
            .ProjectTo<TResult>(_mapper.ConfigurationProvider)
            .ToListAsync();

    public async Task<PageResultDto<TResult>> GetAllAsync<TResult>(QueryParametersDto queryParametersDto)
    {
        int totalCount = await _context.Set<T>().CountAsync();

        List<TResult> items = await _context.Set<T>()
            .Skip(queryParametersDto.PageNumber * queryParametersDto.PageSize)
            .Take(queryParametersDto.PageSize)
            .ProjectTo<TResult>(_mapper.ConfigurationProvider)
            //.Select(entity => _mapper.Map<TResult>(entity)) // Otra forma equivalente de hacer el mapeo en vez de usar el método "ProjectTo".
            .ToListAsync();

        return new PageResultDto<TResult>()
        {
            TotalCount = totalCount,
            PageNumber = queryParametersDto.PageNumber,
            RecordsNumber = queryParametersDto.PageSize,
            Items = items,
        };
    }
        
    public async Task<TResult> CreateAsync<TSource, TResult>(TSource source)
    {
        T entity = _mapper.Map<T>(source);

        await _context.AddAsync(entity);
        await _context.SaveChangesAsync();

        return _mapper.Map<TResult>(entity);
    }

    public async Task UpdateAsync<TSource>(int id, TSource source)
    {
        T entity = await GetEntityById(id);

        // Mapea instancias en dirección source -> entity.
        _mapper.Map(source, entity);

        _context.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        T entity = await GetEntityById(id);

        _context.Remove(entity);
        await _context.SaveChangesAsync();
    }

    private async Task<T> GetEntityById(int id)
    {
        T entity = await _context.Set<T>().FindAsync(id);

        if (entity is null) // Equivalente a "entity != null"
        {
            // Lanzamos esta excepción personalizada que será capturada por nuestro manejador global de excepciones
            // para dar una respuesta http determinada.
            throw new NotFoundException(typeof(T).Name, id);
        }

        return entity;
    }
}