using AutoMapper;
using AutoMapper.QueryableExtensions;
using HotelListing.Api.Core.Contracts;
using HotelListing.Api.Core.Exceptions;
using HotelListing.Api.Core.Models.Country;
using HotelListing.Api.Core.Services;
using HotelListing.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HotelListing.Api.Core.Repositories;

public class CountryService : GenericService<Country>, ICountryService
{
    private readonly HotelListingDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CountryService> _logger;

    public CountryService(HotelListingDbContext context,
        IMapper mapper,
        ILogger<CountryService> logger) : base(context, mapper)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CountryDetailsDto> GetDetailsById(int id)
    {
        // Nota: Por defecto, EF no incluye los datos de las relaciones de las entidades. Para que se incluyan,
        // tenemos que indicarlo a través de su método "Include".
        CountryDetailsDto countryDetailsDto = await _context.Countries.Include(c =>c.Hotels)
            .ProjectTo<CountryDetailsDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (countryDetailsDto is null)
        {
            _logger.LogWarning($"No country found in {nameof(GetDetailsById)} with Id: {id}.");

            // Lanzamos esta excepción personalizada que será capturada por nuestro manejador global de excepciones
            // para dar una respuesta http determinada.
            throw new NotFoundException(typeof(Country).Name, id);
        }

        return countryDetailsDto;
    }
}