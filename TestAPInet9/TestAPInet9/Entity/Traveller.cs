using System.ComponentModel.DataAnnotations.Schema;

namespace TestAPInet9.Entity
{

    [Table("Traveller", Schema = "dbo")]
    public class Traveller
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string? Gender { get; set; }
    }
}
