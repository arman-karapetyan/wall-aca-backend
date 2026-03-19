using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using wall_aca_backend.Utilities;

namespace wall_aca_backend.Dtos.Users;

public class SetUserRoleRequestDto
{
    [Required]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public RoleFlags Role { get; set; }
}