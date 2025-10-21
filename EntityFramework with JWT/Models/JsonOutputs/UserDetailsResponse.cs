namespace EntityFramework_with_JWT.Models.JsonOutputs
{
    public class UserDetailsResponse
    {
        public string Id { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public string EmailId { get; set; } = null!;

        public long MobileNo { get; set; }

        public string? Gender { get; set; }

        public DateTime? Dob { get; set; }

        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
    }
}
