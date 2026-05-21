# راهنمای پوشه Migrations

این پوشه migrationهای EF Core Code First را نگه می‌دارد. migrationها ساختار دیتابیس SQL Server را از روی مدل‌ها تولید می‌کنند.

برای ساخت migration جدید:

```powershell
dotnet ef migrations add NameOfMigration
```

برای اعمال migration روی دیتابیس:

```powershell
dotnet ef database update
```

فایل `AppDbContextModelSnapshot.cs` وضعیت آخرین مدل دیتابیس را برای EF Core نگه می‌دارد. این فایل را دستی تغییر ندهید مگر اینکه دقیقا بدانید چه اثری دارد.
