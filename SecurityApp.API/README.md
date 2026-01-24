# OAuth 2.0 Client Credentials Flow - Örnek Uygulama

Bu proje, OAuth 2.0 Client Credentials ak???n? kullanarak JWT token tabanl? kimlik do?rulama örne?i içerir.

## Özellikler

- ? OAuth 2.0 Client Credentials Grant Type
- ? Symmetric Key (HMAC-SHA256) ile JWT Token olu?turma
- ? Configuration'dan Client Id ve Client Secret yönetimi
- ? JWT Bearer Authentication ile korunan endpointler
- ? .NET 10 ve minimal API kullan?m?

## Yap?land?rma

`appsettings.json` dosyas?nda iki ana konfigürasyon bulunur:

### JWT Ayarlar?
```json
"Jwt": {
  "SecretKey": "MyVerySecureSymmetricKey12345678901234567890",
  "Issuer": "https://localhost:7001",
  "Audience": "https://localhost:7001",
  "ExpirationMinutes": 60
}
```

### OAuth Client'lar
```json
"OAuth": {
  "Clients": [
    {
      "ClientId": "client_app_1",
      "ClientSecret": "secret_12345"
    },
    {
      "ClientId": "client_app_2",
      "ClientSecret": "secret_67890"
    }
  ]
}
```

## API Endpointleri

### 1. Token Alma (Authorization Server)
**POST** `/oauth/token`

**Request Body:**
```json
{
  "grant_type": "client_credentials",
  "client_id": "client_app_1",
  "client_secret": "secret_12345"
}
```

**Response:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 3600
}
```

### 2. Korunan Endpointler (Resource Server)

#### Ürünleri Listele
**GET** `/api/products`

**Headers:**
```
Authorization: Bearer {access_token}
```

**Response:**
```json
[
  { "id": 1, "name": "Laptop", "price": 1200.00 },
  { "id": 2, "name": "Mouse", "price": 25.50 },
  { "id": 3, "name": "Keyboard", "price": 75.00 }
]
```

#### Sipari?leri Listele
**GET** `/api/orders`

**Headers:**
```
Authorization: Bearer {access_token}
```

**Response:**
```json
{
  "clientId": "client_app_1",
  "orders": [
    { "id": 1, "clientId": "client_app_1", "product": "Laptop", "quantity": 2, "total": 2400.00 },
    { "id": 2, "clientId": "client_app_1", "product": "Mouse", "quantity": 5, "total": 127.50 }
  ]
}
```

## Kullan?m Örne?i (curl)

### 1. Token Al
```bash
curl -X POST https://localhost:7001/oauth/token \
  -H "Content-Type: application/json" \
  -d '{
    "grant_type": "client_credentials",
    "client_id": "client_app_1",
    "client_secret": "secret_12345"
  }'
```

### 2. Ürünleri Listele
```bash
curl -X GET https://localhost:7001/api/products \
  -H "Authorization: Bearer {access_token}"
```

### 3. Sipari?leri Listele
```bash
curl -X GET https://localhost:7001/api/orders \
  -H "Authorization: Bearer {access_token}"
```

## Kullan?m Örne?i (PowerShell)

### 1. Token Al
```powershell
$body = @{
    grant_type = "client_credentials"
    client_id = "client_app_1"
    client_secret = "secret_12345"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "https://localhost:7001/oauth/token" `
    -Method Post `
    -ContentType "application/json" `
    -Body $body

$token = $response.accessToken
Write-Host "Token al?nd?: $token"
```

### 2. Korunan Endpoint'e ?stek
```powershell
$headers = @{
    Authorization = "Bearer $token"
}

$products = Invoke-RestMethod -Uri "https://localhost:7001/api/products" `
    -Method Get `
    -Headers $headers

$products | ConvertTo-Json

$orders = Invoke-RestMethod -Uri "https://localhost:7001/api/orders" `
    -Method Get `
    -Headers $headers

$orders | ConvertTo-Json
```

## Güvenlik Notlar?

?? **Önemli:** Production ortam?nda:
- `SecretKey` de?erini güçlü ve karma??k bir anahtar ile de?i?tirin (en az 32 karakter)
- Client Secret'lar? asla source code'da tutmay?n
- Azure Key Vault, AWS Secrets Manager gibi secret management servislerini kullan?n
- HTTPS kullan?m? zorunludur
- Token'lar?n geçerlilik sürelerini ihtiyaca göre ayarlay?n

## Proje Yap?s?

```
SecurityApp.API/
??? Models/
?   ??? OAuthClient.cs        # OAuth client model
?   ??? TokenRequest.cs        # Token istek modeli
?   ??? TokenResponse.cs       # Token yan?t modeli
??? Options/
?   ??? JwtOptions.cs          # JWT yap?land?rma seçenekleri
?   ??? OAuthOptions.cs        # OAuth yap?land?rma seçenekleri
??? Services/
?   ??? TokenService.cs        # Token olu?turma ve do?rulama servisi
??? Program.cs                 # Ana uygulama ve endpoint tan?mlar?
??? appsettings.json          # Yap?land?rma dosyas?
```

## Teknolojiler

- .NET 10
- ASP.NET Core Minimal API
- JWT Bearer Authentication
- Microsoft.IdentityModel.Tokens
- System.IdentityModel.Tokens.Jwt

## Çal??t?rma

```bash
dotnet run --project SecurityApp.API
```

Uygulama `https://localhost:7001` adresinde çal??acakt?r.
