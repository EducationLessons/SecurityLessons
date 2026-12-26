using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace KeyRotation.Auth;

// 1- All keys that the login server publishes. One of them signs new tokens.
public class KeyRing
{
    private readonly Lock _lock = new();
    private readonly List<ECDsaSecurityKey> _keys = [NewKey()];

    private int _current;

    public ECDsaSecurityKey Current
    {
        get { lock (_lock) return _keys[_current]; }
    }

    public ECDsaSecurityKey[] All
    {
        get { lock (_lock) return [.. _keys]; }
    }

    // 2- Rotation, phase 1: publish a new key, but do not sign with it yet. The APIs need time to download it.
    public void AddKey()
    {
        lock (_lock) _keys.Add(NewKey());
    }

    // Phase 2, about a day later: sign with the new key. The old one stays, because its tokens are still out there.
    public void UseNewKey()
    {
        lock (_lock) _current = _keys.Count - 1;
    }

    // Phase 3, when the last old token has expired: remove the old keys.
    public void RemoveOldKeys()
    {
        lock (_lock)
        {
            _keys.RemoveRange(0, _current);
            _current = 0;
        }
    }

    // 3- The kid (key id) tells the API which key belongs to a token.
    private static ECDsaSecurityKey NewKey() =>
        new(ECDsa.Create(ECCurve.NamedCurves.nistP256)) { KeyId = Guid.NewGuid().ToString("N")[..8] };
}
