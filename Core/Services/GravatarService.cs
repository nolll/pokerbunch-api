namespace Core.Services;

public static class GravatarService
{
    public static string GetAvatarHash(string email) => EncryptionService.GetMd5Hash(email);
}