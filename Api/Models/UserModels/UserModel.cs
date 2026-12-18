using System.Text.Json.Serialization;
using Core.UseCases;

namespace Api.Models.UserModels;

[method: JsonConstructor]
public class UserModel(string userName, string displayName, string avatarHash)
{
    [JsonPropertyName("userName")]
    public string UserName { get; } = userName;

    [JsonPropertyName("displayName")]
    public string DisplayName { get; } = displayName;

    [JsonPropertyName("avatarHash")]
    public string AvatarHash { get; } = avatarHash;

    public UserModel(UserDetails.Result r)
        : this(r.UserName, r.DisplayName, r.AvatarHash)
    {
        UserName = r.UserName;
        DisplayName = r.DisplayName;
        AvatarHash = r.AvatarHash;
    }
}