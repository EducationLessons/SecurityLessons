# Authorization Approaches - Scope Validation

Bu projede scope-based authorization için **iki farkl? yakla??m** gösterilmektedir.

## ?? Approach 1: Custom Authorization Handler (Örnek)

**Dosya:** `Authorization/ScopeAuthorizationHandler.cs`

### Avantajlar
- ? Daha fazla kontrol ve özelle?tirme imkan?
- ? Karma??k i? mant??? için uygun
- ? Test edilebilir ve yeniden kullan?labilir
- ? Dependency injection ile di?er servislere eri?im
- ? Özel loglama ve error handling

### Kullan?m
```csharp
// Custom requirement tan?mla
public class ScopeRequirement : IAuthorizationRequirement
{
    public string Scope { get; }
    
    public ScopeRequirement(string scope)
    {
        Scope = scope;
    }
}

// Custom handler
public class ScopeAuthorizationHandler : AuthorizationHandler<ScopeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ScopeRequirement requirement)
    {
        var scopeClaims = context.User.FindAll("scope").Select(c => c.Value);

        if (scopeClaims.Contains(requirement.Scope))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

// Registration in Program.cs
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ProductsRead", policy =>
        policy.Requirements.Add(new ScopeRequirement("products.read")));
});

builder.Services.AddSingleton<IAuthorizationHandler, ScopeAuthorizationHandler>();
```

### Ne Zaman Kullan?l?r?
- Kompleks authorization logic gerekti?inde
- Database'den permission kontrolü yap?lacaksa
- Özel loglama/audit trail gerekti?inde
- Birden fazla ko?ul kontrolü yap?lacaksa

---

## ?? Approach 2: Policy-Based with RequireClaim (Kullan?mda)

**Dosya:** `Program.cs`

### Avantajlar
- ? Daha basit ve okunabilir
- ? Built-in ASP.NET Core özelli?i
- ? Minimum kod
- ? Performansl?
- ? Claim-based basit kontroller için ideal

### Kullan?m
```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ProductsRead", policy =>
        policy.RequireClaim("scope", "products.read"));

    options.AddPolicy("OrdersRead", policy =>
        policy.RequireClaim("scope", "orders.read"));
});
```

### Ne Zaman Kullan?l?r?
- Basit claim kontrolü yeterli oldu?unda
- H?zl? implementasyon gerekti?inde
- Sadece JWT claim'lerini kontrol edecekseniz
- Özel logic gerekmedi?inde

---

## ?? Kar??la?t?rma

| Özellik | Custom Handler | RequireClaim |
|---------|----------------|--------------|
| **Kod Karma??kl???** | Yüksek | Dü?ük |
| **Esneklik** | Çok yüksek | Orta |
| **Performans** | ?yi | Mükemmel |
| **Test Edilebilirlik** | Kolay | Orta |
| **DI Support** | ? Tam | ? Yok |
| **Custom Logic** | ? Destekler | ? Desteklemez |
| **Ö?renme E?risi** | Yüksek | Dü?ük |

---

## ?? Proje Karar?

**?u an kullan?mda:** **Approach 2 (RequireClaim)**

**Neden?**
- Bu projede sadece JWT token'daki scope claim'ini kontrol ediyoruz
- Ek i? mant??? yok
- Basit ve anla??l?r
- Performansl?

**Approach 1 ne zaman kullan?l?r?**
E?er gelecekte ?u ihtiyaçlar ç?karsa:
- Database'den runtime permission kontrolü
- User role + scope kombinasyonu
- Özel audit logging
- Karma??k authorization rules

---

## ?? Geçi? Yapma

### RequireClaim ? Custom Handler

1. `Program.cs`'de yorumlar? kald?r:
```csharp
// ?u sat?rlar? yorum sat?r?ndan ç?kar
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ProductsRead", policy =>
        policy.Requirements.Add(new ScopeRequirement("products.read")));
    
    options.AddPolicy("OrdersRead", policy =>
        policy.Requirements.Add(new ScopeRequirement("orders.read")));
});

builder.Services.AddSingleton<IAuthorizationHandler, ScopeAuthorizationHandler>();
```

2. Using ekle:
```csharp
using SecurityApp.API.Authorization;
```

3. Mevcut RequireClaim sat?rlar?n? sil veya yorum yap

### Custom Handler ? RequireClaim

?u anki haline dön (daha basit!)

---

## ?? Örnekler

### Örnek 1: Multiple Scopes (OR)
```csharp
// Custom Handler ile
protected override Task HandleRequirementAsync(...)
{
    var scopeClaims = context.User.FindAll("scope").Select(c => c.Value);
    
    if (scopeClaims.Contains("products.read") || 
        scopeClaims.Contains("products.write"))
    {
        context.Succeed(requirement);
    }
}

// RequireClaim ile
options.AddPolicy("ProductsAccess", policy =>
    policy.RequireAssertion(context =>
        context.User.HasClaim("scope", "products.read") ||
        context.User.HasClaim("scope", "products.write")));
```

### Örnek 2: Multiple Scopes (AND)
```csharp
// Custom Handler ile
protected override Task HandleRequirementAsync(...)
{
    var scopeClaims = context.User.FindAll("scope").Select(c => c.Value);
    
    if (scopeClaims.Contains("products.read") && 
        scopeClaims.Contains("admin"))
    {
        context.Succeed(requirement);
    }
}

// RequireClaim ile
options.AddPolicy("AdminProducts", policy =>
{
    policy.RequireClaim("scope", "products.read");
    policy.RequireClaim("scope", "admin");
});
```

### Örnek 3: Database Permission Check
```csharp
// Custom Handler gerekli (RequireClaim ile yap?lamaz)
public class DatabasePermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService _permissionService;

    public DatabasePermissionHandler(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(...)
    {
        var userId = context.User.FindFirst("sub")?.Value;
        var hasPermission = await _permissionService
            .CheckPermissionAsync(userId, requirement.Permission);

        if (hasPermission)
        {
            context.Succeed(requirement);
        }
    }
}
```

---

## ? Best Practices

1. **Basit senaryolar için:** `RequireClaim` kullan
2. **Kompleks senaryolar için:** Custom Handler kullan
3. **Her zaman test et:** Her iki yakla??m da test edilebilir
4. **Documentation:** Hangi yakla??m? kulland???n? belge
5. **Consistency:** Projede bir yakla??m seç ve tutarl? kal

---

## ?? Özet

- **Approach 1 (Custom Handler)**: Güçlü, esnek, karma??k
- **Approach 2 (RequireClaim)**: Basit, h?zl?, yeterli

**Bu projede:** Basit claim kontrolü yeterli oldu?u için **Approach 2** kullan?yoruz.  
**Dosyalarda:** Her iki yakla??m da örnek olarak mevcut.
