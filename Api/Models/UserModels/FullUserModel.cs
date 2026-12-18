using System.Text.Json.Serialization;
using Core.UseCases;

namespace Api.Models.UserModels;

[method: JsonConstructor]
public class FullUserModel(
    string userName,
    string displayName,
    string avatarHash,
    string role,
    string realName,
    string email)
    : UserModel(userName, displayName, avatarHash)
{
    [JsonPropertyName("role")]
    public string Role { get; } = role;

    [JsonPropertyName("realName")]
    public string RealName { get; } = realName;

    [JsonPropertyName("email")]
    public string Email { get; } = email;

    public FullUserModel(UserDetails.Result r)
        : this(r.UserName, r.DisplayName, r.AvatarHash, r.Role.ToString().ToLowerInvariant(), r.RealName, r.Email)
    {
    }
}