using System.ComponentModel.DataAnnotations.Schema;

namespace TestAPInet9.Entity
{

    [Table("Company", Schema = "dbo")]
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public int AccountNo { get; set; }

        public ICollection<Traveller> Traveller { get; set; } = new List<Traveller>();
    }
}
