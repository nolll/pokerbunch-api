using System.Text.Json.Serialization;
using Core.UseCases;

namespace Api.Models.PlayerModels;

public class PlayerModel
{
    [JsonPropertyName("id")]
    public string Id { get; }

    [JsonPropertyName("name")]
    public string Name { get; }

    [JsonPropertyName("userId")]
    public string? UserId { get; }

    [JsonPropertyName("userName")]
    public string? UserName { get; }

    [JsonPropertyName("avatarHash")]
    public string AvatarHash { get; }

    [JsonPropertyName("bunchId")]
    public string Slug { get; }

    [JsonPropertyName("color")]
    public string? Color { get; }

    public PlayerModel(GetPlayer.Result r)
    {
        Id = r.PlayerId;
        Name = r.DisplayName;
        Slug = r.Slug;
        UserId = r.UserId;
        UserName = r.UserName;
        AvatarHash = r.AvatarHash;
        Color = r.Color;
    }

    [JsonConstructor]
    public PlayerModel(string id, string name, string userId, string userName, string avatarHash, string slug, string color)
    {
        Id = id;
        Name = name;
        UserId = userId;
        UserName = userName;
        AvatarHash = avatarHash;
        Slug = slug;
        Color = color;
    }
}