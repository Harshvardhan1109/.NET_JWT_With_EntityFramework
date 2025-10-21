using Newtonsoft.Json;

namespace EntityFramework_with_JWT.Models
{
    public class AddUserModel
    {
        [JsonProperty(Required = Required.Always)]
        public String FirstName { get; set; } = null!;

        [JsonProperty(Required = Required.Always)]
        public String LastName { get; set; } = null!;

        [JsonProperty(Required = Required.Always)]
        public String EmailId { get; set; } = null!;

        [JsonProperty(Required = Required.Always)]
        public String Password { get; set; } = null!;

        [JsonProperty(Required = Required.Always)]
        public long MobileNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public String Gender { get; set; }

        public DateTime? Dob { get; set; }

    }
}
