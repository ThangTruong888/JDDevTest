using TestAPInet9.Entity;

namespace TestAPInet9.Models
{
    public class CompanyDto
    { 
        public string Name { get; set; } = string.Empty; 
        public int AccountNo { get; set; }

        public ICollection<TravellerDto> Traveller { get; set; } = new List<TravellerDto>();
    }
}
