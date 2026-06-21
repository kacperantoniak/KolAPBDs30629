namespace Kol.DTOs
{
    public class VisitDTO
    {
        public DateTime Date {  get; set; }
        public ClientInfoDTO Client { get; set; } = null!;
        public MechanicInfoDTO Mechanic { get; set; } = null!;
        public ICollection<VisitServiceDTO> VisitServices { get; set; } = null!;
    }

    public class ClientInfoDTO
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
    }
    public class MechanicInfoDTO
    {
        public int Id { get; set; }
        public string LicenceNumber { get; set; } = null!;
    }
    public class VisitServiceDTO
    {
        public string Name { get; set; } = null!;
        public decimal ServiceFee { get; set; }
    }
}
