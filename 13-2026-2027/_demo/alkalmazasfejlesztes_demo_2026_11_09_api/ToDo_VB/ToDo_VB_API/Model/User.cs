using System.Security.Cryptography;
using System.Text;

namespace ToDo_VB_API.Model;

public class User
{
    private static readonly byte[] Salt = Encoding.UTF8.GetBytes("0123456789012345");
    private const int IterationCount = 10_000;
    private const int HashSize = 32;
    
    public string UserName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public byte[] Password { get; private set; } = Array.Empty<byte>();
    public string PasswordText
    {
        set => Password = new
            Rfc2898DeriveBytes(value, Salt, IterationCount)
            .GetBytes(HashSize);
    }

    public bool Matches(string password)
    {
        byte[] bytes = new Rfc2898DeriveBytes(password, Salt, IterationCount).GetBytes(HashSize);
        return bytes.Length == Password.Length
            && Enumerable.Range(0, bytes.Length).All(i => bytes[i] == Password[i]);
    }
}
