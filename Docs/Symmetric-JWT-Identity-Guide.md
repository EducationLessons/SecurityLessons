# Symmetric JWT Authentication (HMAC-SHA256) ile Identity Sistemi

## ? Kurulum Tamamland?!

Bu projede **ASP.NET Core Identity** ile **Symmetric JWT (HMAC-SHA256)** authentication sistemi ba?ar?yla kuruldu.

## ?? Özellikler

? **Symmetric Key JWT** (HMAC-SHA256) kullanarak token üretimi  
? **Access Token** ve **Refresh Token** deste?i  
? **Identity** ile kullan?c? yönetimi (Register, Login)  
? **Token Revoke** (iptal) özelli?i  
? **Account Lockout** (hesap kilitleme)  
? **Password Policy** (?ifre politikalar?)  
? **EF Core** ile SQL Server veritaban?  

---

## ?? API Endpoints

### 1. Register (Kay?t)
```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Test123!@#",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "base64-encoded-refresh-token",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

### 2. Login (Giri?)
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Test123!@#"
}
```

**Response:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "base64-encoded-refresh-token",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

### 3. Refresh Token (Token Yenileme)
```http
POST /api/auth/refresh
Content-Type: application/json

{
  "accessToken": "expired-access-token",
  "refreshToken": "your-refresh-token"
}
```

**Response:**
```json
{
  "accessToken": "new-access-token",
  "refreshToken": "new-refresh-token",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

### 4. Revoke Token (Token ?ptali)
```http
POST /api/auth/revoke
Authorization: Bearer {your-access-token}
Content-Type: application/json

{
  "accessToken": "your-access-token",
  "refreshToken": "your-refresh-token"
}
```

### 5. Test Authentication (Kimlik Do?rulama Testi)
```http
GET /api/test-auth
Authorization: Bearer {your-access-token}
```

**Response:**
```
You are authenticated!
```

---

## ?? Konfigürasyon

### appsettings.json
```json
{
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!@#$%",
    "Issuer": "SecurityApp.API",
    "Audience": "SecurityApp.Client",
    "ExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

?? **ÖNEML?**: Production ortam?nda `SecretKey` de?erini **Azure Key Vault** veya **User Secrets** ile saklay?n!

### Secret Key Olu?turma
```bash
# PowerShell
$bytes = [byte[]]::new(32)
[System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
[Convert]::ToBase64String($bytes)
```

---

## ?? Güvenlik Ayarlar?

### Password Policy
- Minimum uzunluk: 8 karakter
- En az 1 büyük harf
- En az 1 küçük harf
- En az 1 rakam
- En az 1 özel karakter

### Account Lockout
- Maksimum ba?ar?s?z deneme: 5
- Kilitleme süresi: 5 dakika

---

## ?? Veritaban? Tablolar?

Migration ile olu?turulan tablolar:

- **Users** (ApplicationUser - AspNetUsers)
- **AspNetRoles**
- **AspNetUserRoles**
- **AspNetUserClaims**
- **AspNetUserLogins**
- **AspNetUserTokens**
- **AspNetRoleClaims**
- **RefreshTokens** (Custom - JWT refresh tokens)

---

## ?? Test Etme (cURL ile)

### 1. Kullan?c? Kayd?
```bash
curl -X POST https://localhost:7092/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!@#",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

### 2. Login
```bash
curl -X POST https://localhost:7092/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!@#"
  }'
```

### 3. Token ile Eri?im
```bash
curl -X GET https://localhost:7092/api/test-auth \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

---

## ??? Proje Yap?s?

```
SecurityApp.API/
??? Data/
?   ??? ApplicationDbContext.cs          # EF Core DbContext
??? DTOs/
?   ??? AuthDtos.cs                       # Request/Response models
??? Endpoints/
?   ??? AuthEndpoints.cs                  # Authentication endpoints
??? Models/
?   ??? ApplicationUser.cs                # Identity User
?   ??? RefreshToken.cs                   # Refresh token model
??? Options/
?   ??? JwtOptions.cs                     # JWT configuration
??? Services/
?   ??? JwtTokenService.cs                # JWT token generation/validation
??? Program.cs                            # Application startup
??? appsettings.json                      # Configuration
```

---

## ?? JWT Token Yap?s?

### Algorithm: HS256 (HMAC-SHA256)
- **Symmetric Key**: Ayn? secret key ile imzalama ve do?rulama
- **Avantajlar?**:
  - H?zl? performans
  - Basit implementasyon
  - Dü?ük kaynak kullan?m?
- **Kullan?m Senaryosu**: Internal sistemler, mikroservisler

### Token Claims
```json
{
  "sub": "user-id",
  "email": "user@example.com",
  "nameid": "user-id",
  "given_name": "John",
  "family_name": "Doe",
  "role": ["User", "Admin"],
  "jti": "unique-token-id",
  "iss": "SecurityApp.API",
  "aud": "SecurityApp.Client",
  "exp": 1234567890,
  "iat": 1234567890
}
```

---

## ?? Güvenlik Best Practices

1. ? **HTTPS Kullan?n**: Production'da mutlaka HTTPS kullan?n
2. ? **Secret Key**: Minimum 256-bit (32 byte) güçlü secret key
3. ? **Token Expiration**: Access token'? k?sa tutun (15-60 dk)
4. ? **Refresh Token**: Uzun süreli (7-30 gün) ama revoke edilebilir
5. ? **CORS**: Production'da sadece bilinen origin'lere izin verin
6. ? **Rate Limiting**: Brute-force sald?r?lar?na kar?? koruma
7. ? **Logging**: Ba?ar?s?z login denemelerini logla
8. ? **Token Storage**: Client-side'da güvenli ?ekilde sakla (HttpOnly cookie önerilen)

---

## ?? Hata Çözümü

### "Invalid token" hatas?
- Token süresinin dolmad???n? kontrol edin
- Secret key'in do?ru oldu?undan emin olun
- Token format'?n?n "Bearer {token}" ?eklinde oldu?unu kontrol edin

### "Account is locked out" hatas?
- 5 ba?ar?s?z denemeden sonra hesap 5 dakika kilitlenir
- Bekleyin veya veritaban?nda `AspNetUsers.LockoutEnd` de?erini NULL yap?n

### Migration hatalar?
```bash
# Migrations'? s?f?rlama
dotnet ef database drop --force
dotnet ef migrations remove
dotnet ef migrations add Initial
dotnet ef database update
```

---

## ?? Production'a Geçi?

### 1. Secret Key'i Güvenli Sakla
```bash
# User Secrets (Development)
dotnet user-secrets init
dotnet user-secrets set "Jwt:SecretKey" "your-secret-key"

# Azure Key Vault (Production)
# Azure Portal'dan Key Vault olu?tur ve secret ekle
```

### 2. Connection String'i Güvenli Sakla
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"
```

### 3. HTTPS Zorunlu
```csharp
app.UseHttpsRedirection();
app.UseHsts();
```

### 4. CORS Yap?land?rmas?
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

---

## ?? Referanslar

- [ASP.NET Core Identity](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [JWT Introduction](https://jwt.io/introduction)
- [HMAC-SHA256](https://en.wikipedia.org/wiki/HMAC)
- [EF Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)

---

## ?? Sonuç

Symmetric JWT (HMAC-SHA256) authentication sistemi ba?ar?yla kuruldu! 

? Identity ile kullan?c? yönetimi  
? JWT token üretimi ve do?rulama  
? Refresh token deste?i  
? Güvenli authentication yap?s?  

Projeyi çal??t?r?n ve `/scalar` endpoint'inden API dökümantasyonunu görüntüleyin!
