using System.Text;

namespace KeyProvider
{
  public static class KeyProvider
  {
    private const string IDENTITY_PROVIDER_INTERNAL_KEY_ENVIRONMENT_VARIABLE = "IDP_INTERNAL_KEY";
    private const string IDENTITY_PROVIDER_KEY_ENVIRONMENT_VARIABLE = "IDP_KEY";
    //private const string DUMMY_KEY = "ůalkdjsfůaosjdfoůaisjdfůklasjdůfklajsdůlkfjasůlkdjfaůlksdjfůlaksdjfůlaksjdfůlkasjdfůlkajsůdlfkjasůlkdfjaůlskdfjaůlksdjfůalkdjsfůalkdjfsůlkfajsůldfkjaůsldkfjaůlskfdj";

    public static string IdentityProviderInternalKey => GetKeyFromEnvironment(IDENTITY_PROVIDER_INTERNAL_KEY_ENVIRONMENT_VARIABLE);
    public static string IdentityProviderKey => GetKeyFromEnvironment(IDENTITY_PROVIDER_KEY_ENVIRONMENT_VARIABLE);
    public static string IdentityProviderIssuer => ".NET DEMO Microservices IdentityIssuer";
    public static byte[] JwtKey => Encoding.UTF8.GetBytes(IdentityProviderKey);
    public static byte[] JwtIdentityKey => Encoding.UTF8.GetBytes(IdentityProviderInternalKey);
    public static string GetKeyFromEnvironment(string keyName)
    {
      string? key = Environment.GetEnvironmentVariable(keyName);
      if (string.IsNullOrEmpty(key))
      {
        throw new InvalidOperationException($"Environment variable '{keyName}' is not set.");
      }
      return key;
    }
  }
}
