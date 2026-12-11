using System.Globalization;
using System.Text;
using Org.BouncyCastle.Math.EC.Rfc8032;

namespace SecAuth;

internal static class DesktopSignature
{
    private static readonly byte[] PublicKey =
        Convert.FromBase64String("GO7Ie1cEQnBrvDLbPT4aR5+6mwpmJVK0B2WgYkHUK4I=");

    internal static void Verify(HttpResponseMessage response, byte[] body, string endpoint,
        string nonce, DateTimeOffset now)
    {
        static HttpRequestException Invalid() => new("Assinatura da resposta ausente, inválida ou expirada.");
        string Header(string name)
        {
            if (!response.Headers.TryGetValues(name, out var values)) throw Invalid();
            var entries = values.ToArray();
            return entries.Length == 1 ? entries[0] : throw Invalid();
        }

        var timestamp = Header("X-SecAuth-Time");
        var signature = Header("X-SecAuth-Signature");
        var seconds = now.ToUnixTimeSeconds();
        var bytes = new byte[Ed25519.SignatureSize];
        if (!long.TryParse(timestamp, NumberStyles.None, CultureInfo.InvariantCulture, out var issued)
            || issued < seconds - 60 || issued > seconds + 60
            || signature.Length != 88 || !Convert.TryFromBase64String(signature, bytes, out var count)
            || count != bytes.Length) throw Invalid();

        var prefix = Encoding.UTF8.GetBytes(FormattableString.Invariant(
            $"SecAuth/desktop/v2\nPOST\n{endpoint}\n{(int)response.StatusCode}\n{nonce}\n{timestamp}\n"));
        byte[] message = [.. prefix, .. body];
        if (!Ed25519.Verify(bytes, 0, PublicKey, 0, message, 0, message.Length)) throw Invalid();
    }
}
