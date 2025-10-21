using Newtonsoft.Json;

namespace EntityFramework_with_JWT.Models
{
    public class LoginModel
    {
        [JsonProperty(Required = Required.Always)]
        public String EmailId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public String Password { get; set; }

        //[JsonProperty(Required = Required.AllowNull)]
        //public Int64? MobileNumber { get; set; }

    }
}
