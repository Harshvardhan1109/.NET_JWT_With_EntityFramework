using Newtonsoft.Json;

namespace EntityFramework_with_JWT.Models
{
    public class UpdateUserModel
    {
        [JsonProperty(Required = Required.Always)]
        public String EmailId { get; set; }
        public String? FirstName { get; set; } = null!;

        public String? LastName { get; set; } = null!;

        public String? Gender { get; set; }

        public DateTime? Dob { get; set; }
    }
}
