# SecurityApp API - API Key Authentication

## API Key Kullan?m?

Bu projede API Key authentication middleware'i ile endpoint'ler korunmaktad?r.

### Yap?land?rma

API Key'ler `appsettings.json` dosyas?nda tan?mlanm??t?r:

```json
{
  "ApiKey": {
    "HeaderName": "X-API-Key",
    "ValidApiKeys": [
      "dev-key-123456789",
      "test-key-987654321"
    ]
  }
}
```

### Endpoint'leri Koruma

Endpoint'lerinizi `[RequireApiKey]` attribute'u ile koruyabilirsiniz:

```csharp
[HttpGet("protected")]
[RequireApiKey]
public IActionResult GetProtectedProducts()
{
    // Bu endpoint API Key gerektirir
}
```

### Test Örnekleri

#### 1. Public Endpoint (API Key gerektirmez)
```bash
curl -X GET https://localhost:5001/api/products/public
```

#### 2. Protected Endpoint (API Key ile)
```bash
curl -X GET https://localhost:5001/api/products/protected \
  -H "X-API-Key: dev-key-123456789"
```

#### 3. POST ?ste?i (API Key ile)
```bash
curl -X POST https://localhost:5001/api/products/protected \
  -H "X-API-Key: dev-key-123456789" \
  -H "Content-Type: application/json" \
  -d '{"name":"Yeni Ürün","price":150.50}'
```

#### 4. Geçersiz API Key
```bash
curl -X GET https://localhost:5001/api/products/protected \
  -H "X-API-Key: invalid-key"
```
Response: `401 Unauthorized - Invalid API Key`

#### 5. API Key olmadan
```bash
curl -X GET https://localhost:5001/api/products/protected
```
Response: `401 Unauthorized - API Key is missing`

### Mevcut Endpoint'ler

#### Controller-Based API
- **GET** `/api/products/public` - Herkese aç?k
- **GET** `/api/products/protected` - API Key gerekli
- **POST** `/api/products/protected` - API Key gerekli
- **GET** `/api/products/admin` - API Key gerekli

#### Minimal API
- **GET** `/api/minimal-products/public` - Herkese aç?k
- **GET** `/api/minimal-products/protected` - API Key gerekli
- **POST** `/api/minimal-products/protected` - API Key gerekli
- **GET** `/api/minimal-products/admin` - API Key gerekli
- **GET** `/api/minimal-secure/users` - API Key gerekli (Grup korumas?)
- **GET** `/api/minimal-secure/orders` - API Key gerekli (Grup korumas?)

### Docker ile Çal??t?rma

```bash
docker-compose up
```

API ?u adreste çal??acakt?r:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
