using AutoMapper;
using HotelListing.Api.Core.Contracts;
using HotelListing.Api.Core.Exceptions;
using HotelListing.Api.Core.Models.Hotel;
using HotelListing.Api.Core.Services;
using HotelListing.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelListing.Api.Core.Repositories;

public class HotelService : GenericService<Hotel>, IHotelService
{
    private readonly HotelListingDbContext _context;

    public HotelService(HotelListingDbContext context, IMapper mapper) : base(context, mapper) =>
        _context = context;

    public async Task<HotelDto> CreateAsync(RequestHotelDto createHotelDto)
    {
        await CheckCountryExists(createHotelDto.CountryId.Value);

        // Forma simplificada de la expresión "base.CreateAsync<RequestHotelDto, HotelDto>(createHotelDto)".
        return await CreateAsync<RequestHotelDto, HotelDto>(createHotelDto);
    }

    public async Task UpdateAsync(int id, RequestHotelDto updateHotelDto)
    {
        await CheckCountryExists(updateHotelDto.CountryId.Value);
        
        // Forma simplificada de la expresión "base.UpdateAsync<RequestHotelDto>(id, updateHotelDto)".
        await base.UpdateAsync(id, updateHotelDto);
    }

    private async Task CheckCountryExists(int countryId)
    {
        // Si no es necesario obtener la entidad de la base de datos, la consulta SQL que genera el método "Any" o "AnyAsync" de EF
        // es la más adecuada ya que no realiza un "SELECT".
        if (!await _context.Set<Country>().AnyAsync(country => country.Id == countryId))
        {
            // Lanzamos esta excepción personalizada que será capturada por nuestro manejador global de excepciones
            // para dar una respuesta http determinada.
            throw new NotFoundException(typeof(Country).Name, countryId);
        }
    }
}