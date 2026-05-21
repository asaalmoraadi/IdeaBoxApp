# راهنمای پوشه Data

این پوشه تنظیمات دیتابیس و EF Core را نگه می‌دارد. برای توضیح کامل‌تر، فایل زیر را ببینید:

[راهنمای دیتابیس](../Docs/Database.md)

خلاصه:

- `AppDbContext`: DbSetها، رابطه‌ها، نام جدول‌ها، indexها، default valueها و delete behaviorها
- `AppDbContextFactory`: ساخت DbContext در زمان اجرای دستورهای EF Core مثل migration

پروژه از SQL Server و EF Core Code First استفاده می‌کند. کانکشن‌استرینگ از `appsettings.json` خوانده می‌شود.
