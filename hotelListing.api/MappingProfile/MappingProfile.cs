using AutoMapper;
using hotelListing.api.Data;
using hotelListing.api.Data.DTO;
namespace hotelListing.api.MappingProfile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Request DTO -> Entity
            CreateMap<AddCountryDto, Country>()
                .ForMember(dest => dest.CountryId, opt => opt.Ignore());

            CreateMap<Country, CountryDto>();

            // Entity -> Response DTO
            CreateMap<Country, AddCountryDto>();

            CreateMap<Country, CountryDto>();
            CreateMap<Country, UpdateCountryDto>();

            CreateMap<Hotel, HotelDto>();
        }
    }
}