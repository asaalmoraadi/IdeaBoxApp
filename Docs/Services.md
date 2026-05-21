# راهنمای سرویس‌ها

سرویس‌ها در پوشه `Services` قرار دارند و منطق‌هایی را نگه می‌دارند که بهتر است داخل کنترلر شلوغ نشوند.

## IdeaVoteService

فایل‌ها:

- `Services/IIdeaVoteService.cs`
- `Services/IdeaVoteService.cs`

متد اصلی:

```csharp
Task VoteAsync(int ideaId, int userId, bool isAgree)
```

مراحل کار:

1. بررسی می‌کند ایده وجود داشته باشد.
2. بررسی می‌کند کاربر وجود داشته باشد.
3. رأی قبلی همین کاربر برای همین ایده را جستجو می‌کند.
4. اگر رأی وجود نداشته باشد، یک `IdeaVote` جدید می‌سازد.
5. اگر رأی وجود داشته باشد، همان رکورد را به‌روزرسانی می‌کند.
6. در حالت به‌روزرسانی، `UpdatedAt` برابر زمان فعلی UTC می‌شود.

این سرویس باعث می‌شود قانون «هر کاربر فقط یک رأی برای هر ایده» هم در کد رعایت شود و هم در دیتابیس با unique index محافظت شود.

## IdeaReviewService

فایل‌ها:

- `Services/IIdeaReviewService.cs`
- `Services/IdeaReviewService.cs`

متدهای اصلی:

```csharp
Task ApproveIdeaAsync(int ideaId, int reviewerUserId)
Task RejectIdeaAsync(int ideaId, int reviewerUserId)
```

در تأیید ایده:

- `ApprovalStatus` برابر `Approved` می‌شود.
- `ApprovedAt` برابر زمان فعلی UTC می‌شود.
- `RejectedAt` پاک می‌شود.
- `ReviewedByUserId` برابر شناسه بازبین می‌شود.

در رد ایده:

- `ApprovalStatus` برابر `Rejected` می‌شود.
- `RejectedAt` برابر زمان فعلی UTC می‌شود.
- `ApprovedAt` پاک می‌شود.
- `ReviewedByUserId` برابر شناسه بازبین می‌شود.

## ثبت سرویس‌ها

سرویس‌ها در `Program.cs` با DI ثبت شده‌اند:

```csharp
builder.Services.AddScoped<IIdeaVoteService, IdeaVoteService>();
builder.Services.AddScoped<IIdeaReviewService, IdeaReviewService>();
```

بنابراین کنترلرها فقط interface را دریافت می‌کنند و مستقیم با پیاده‌سازی درگیر نیستند.
