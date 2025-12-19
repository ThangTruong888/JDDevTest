using AutoMapper;
using TestAPInet9.Entity;
using TestAPInet9.Models;

namespace TestAPInet9.Profiles
{
    public class TravellerProfile : Profile
    {
        public TravellerProfile()
        {
            CreateMap<Traveller, TravellerDto>();
            CreateMap<Company, CompanyDto>();
        }
    }
}
