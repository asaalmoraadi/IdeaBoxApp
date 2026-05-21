# راهنمای دیتابیس و EF Core

تنظیمات دیتابیس در پوشه `Data` قرار دارد. پروژه از EF Core Code First و SQL Server استفاده می‌کند.

## فایل‌های اصلی

- `Data/AppDbContext.cs`: تعریف DbSetها، نام جدول‌ها، رابطه‌ها، delete behaviorها، default valueها و indexها
- `Data/AppDbContextFactory.cs`: ساخت DbContext در زمان اجرای دستورهای EF مثل migration
- `Migrations`: migrationهای ساخته‌شده از مدل‌ها

## کانکشن‌استرینگ

کانکشن‌استرینگ در C# hard-code نشده و از `appsettings.json` خوانده می‌شود:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=DailyTaskManagerDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=true;MultipleActiveResultSets=true"
}
```

قبل از اجرای پروژه، مقدار `YOUR_PASSWORD` را فقط در محیط local خودتان با رمز SQL Server جایگزین کنید. رمز واقعی را داخل GitHub push نکنید.

در `Program.cs` این مقدار با کد زیر استفاده می‌شود:

```csharp
builder.Configuration.GetConnectionString("DefaultConnection")
```

## جدول‌ها

جدول‌های اصلی:

- `Users`
- `Projects`
- `Ideas`
- `IdeaVotes`
- `IdeaBenefits`
- `IdeaChallenges`

## رابطه‌ها

رابطه‌های مهم:

- هر `User` می‌تواند چند `Project` بسازد.
- هر `Project` چند `Idea` دارد.
- هر `Idea` متعلق به یک `Project` و یک سازنده است.
- هر `Idea` می‌تواند یک بازبین داشته باشد.
- هر `Idea` چند رأی، مزیت و چالش دارد.
- هر `IdeaVote` متعلق به یک `Idea` و یک `User` است.

چون بین `User` و `Idea` چند رابطه وجود دارد، delete behaviorها با دقت تنظیم شده‌اند تا cascade conflict در SQL Server ایجاد نشود.

## Delete Behavior

رفتارهای حذف مهم:

- `User -> Project`: Restrict
- `User -> Idea.CreatedByUser`: Restrict
- `User -> Idea.ReviewedByUser`: Restrict
- `User -> IdeaVote`: Restrict
- `User -> IdeaBenefit`: Restrict
- `User -> IdeaChallenge`: Restrict
- `Project -> Idea`: Restrict
- `Idea -> IdeaVote`: Cascade
- `Idea -> IdeaBenefit`: Cascade
- `Idea -> IdeaChallenge`: Cascade

یعنی حذف کاربر یا پروژه به صورت خودکار داده‌های وابسته را حذف نمی‌کند، اما حذف یک ایده رأی‌ها، مزیت‌ها و چالش‌های همان ایده را حذف می‌کند.

## قانون رأی یکتا

در `AppDbContext` این index تعریف شده است:

```csharp
entity.HasIndex(v => new { v.IdeaId, v.UserId }).IsUnique();
```

بنابراین یک کاربر نمی‌تواند برای یک ایده چند رکورد رأی داشته باشد. اگر دوباره رأی بدهد، رکورد قبلی به‌روزرسانی می‌شود.

## Migration

برای ساخت migration جدید:

```powershell
dotnet ef migrations add NameOfMigration
```

برای اعمال migration روی دیتابیس:

```powershell
dotnet ef database update
```

اگر با خطای NuGet signature یا SSL مواجه شدید، اول restore را با این دستور اجرا کنید:

```powershell
dotnet restore --ignore-failed-sources
```
