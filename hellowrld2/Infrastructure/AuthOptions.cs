using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace hellowrld2.Infrastructure;

public class AuthOptions
{
    private const string KEY = "just-keep-your-nose-to-the-grindstone-they-say";

    public static SymmetricSecurityKey GetSymmetricSecurityKey()
    {
        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KEY));
    }
}