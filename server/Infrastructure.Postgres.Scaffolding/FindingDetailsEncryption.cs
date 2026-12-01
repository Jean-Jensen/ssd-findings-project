using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Postgres.Scaffolding;

public sealed class FindingDetailsEncryption
{
    private const string Prefix = "v1:";
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int HeaderSize = NonceSize + TagSize;
    private static readonly Encoding Utf8 = new UTF8Encoding(false, true);

    private readonly byte[] _key = new byte[32];

    public FindingDetailsEncryption(string? encodedKey)
    {
        if (!Convert.TryFromBase64String(encodedKey ?? "", _key, out var bytesWritten) ||
            bytesWritten != _key.Length)
        {
            throw new InvalidOperationException("FindingEncryption:Key must be a Base64-encoded 32-byte key.");
        }
    }

    internal string Encrypt(string details)
    {
        var plaintext = Utf8.GetBytes(details);
        var payload = new byte[HeaderSize + plaintext.Length];
        var nonce = payload.AsSpan(0, NonceSize);
        var tag = payload.AsSpan(NonceSize, TagSize);

        RandomNumberGenerator.Fill(nonce);
        using var aes = new AesGcm(_key, TagSize);
        aes.Encrypt(nonce, plaintext, payload.AsSpan(HeaderSize), tag);

        return Prefix + Convert.ToBase64String(payload);
    }

    internal string Decrypt(string value)
    {
        if (value.StartsWith(Prefix, StringComparison.Ordinal))
        {
            try
            {
                var payload = Convert.FromBase64String(value[Prefix.Length..]);
                if (payload.Length >= HeaderSize)
                {
                    var plaintext = new byte[payload.Length - HeaderSize];
                    using var aes = new AesGcm(_key, TagSize);
                    aes.Decrypt(payload.AsSpan(0, NonceSize), payload.AsSpan(HeaderSize),
                        payload.AsSpan(NonceSize, TagSize), plaintext);
                    return Utf8.GetString(plaintext);
                }
            }
            catch (Exception exception) when (exception is FormatException or CryptographicException or DecoderFallbackException)
            {
                // Report malformed data and failed authentication with the same message.
            }
        }

        throw new CryptographicException("Finding details could not be decrypted.");
    }
}
