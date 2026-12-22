# Member C — Progress, Attendance & Payments (GymFlow)

Branches: `feature/progress`, `feature/payment`
Models owned: `ProgressLog`, `Payment`

## Files in this zip (your own files — copy as-is into the cloned repo)

```
GymFlow.DAL/Model/ProgressLog.cs
GymFlow.DAL/Model/Payment.cs
GymFlow.DAL/Repositories/IProgressLogRepository.cs
GymFlow.DAL/Repositories/ProgressLogRepository.cs
GymFlow.DAL/Repositories/IPaymentRepository.cs
GymFlow.DAL/Repositories/PaymentRepository.cs

GymFlow.BLL/DTOs/CreateProgressDto.cs
GymFlow.BLL/DTOs/ProgressDto.cs
GymFlow.BLL/DTOs/ProgressSummaryDto.cs
GymFlow.BLL/DTOs/PaymentDto.cs
GymFlow.BLL/Helpers/BmiCalculator.cs
GymFlow.BLL/Services/IProgressService.cs
GymFlow.BLL/Services/ProgressService.cs
GymFlow.BLL/Services/IPaymentService.cs
GymFlow.BLL/Services/PaymentService.cs

GymFlow/Controllers/ProgressController.cs
GymFlow/Controllers/PaymentController.cs

postman/GymFlow.postman_collection.json      <- full collection, your responsibility per the work division
postman/GymFlow.postman_environment.json
```

Drop these into the matching folders of the cloned solution. Nothing here needs editing on its own.

## Shared files — add ONLY your lines (these files are also edited by Member A and B)

### 1. `GymFlow.DAL/EF/AppDbContext.cs`
Add these two lines inside the `DbSet` properties at the top:
```csharp
public DbSet<ProgressLog> ProgressLogs { get; set; }
public DbSet<Payment> Payments { get; set; }
```
And add this inside `OnModelCreating`:
```csharp
modelBuilder.Entity<ProgressLog>()
    .HasOne(p => p.Member)
    .WithMany()
    .HasForeignKey(p => p.MemberId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Payment>()
    .HasOne(p => p.Membership)
    .WithMany()
    .HasForeignKey(p => p.MembershipId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Payment>()
    .HasOne(p => p.User)
    .WithMany()
    .HasForeignKey(p => p.UserId)
    .OnDelete(DeleteBehavior.Restrict);
```

### 2. `GymFlow.DAL/DependencyInjection.cs`
Add inside `AddDataAccess(...)`:
```csharp
services.AddScoped<IProgressLogRepository, ProgressLogRepository>();
services.AddScoped<IPaymentRepository, PaymentRepository>();
```

### 3. `GymFlow.BLL/DependencyInjection.cs`
Add inside `AddBusinessLogic(...)`:
```csharp
services.AddScoped<IProgressService, ProgressService>();
services.AddScoped<IPaymentService, PaymentService>();
```

### 4. `GymFlow.BLL/Mapper/MappingProfile.cs`
Add these static methods inside the `MappingProfile` class:
```csharp
public static ProgressDto ToDto(ProgressLog log)
{
    return new ProgressDto
    {
        id = log.id,
        log_date = log.log_date,
        weight_kg = log.weight_kg,
        height_cm = log.height_cm,
        bmi = log.bmi,
        bmi_category = log.bmi_category,
        notes = log.notes
    };
}

public static List<ProgressDto> ToDtoList(List<ProgressLog> logs)
{
    return logs.Select(ToDto).ToList();
}

public static PaymentDto ToDto(Payment payment)
{
    return new PaymentDto
    {
        id = payment.id,
        membership_id = payment.MembershipId,
        amount = payment.amount,
        status = payment.status,
        transaction_ref = payment.transaction_ref,
        paid_at = payment.paid_at
    };
}

public static List<PaymentDto> ToDtoList(List<Payment> payments)
{
    return payments.Select(ToDto).ToList();
}
```

## Contracts you depend on (written by other members)
- `IMembershipService.HasActiveMembership(Guid userId)` — not used directly by you, but `MembershipService.Purchase()`
  (Member A) calls **your** `IPaymentService.RecordPayment(...)` right after creating a membership.
- `IClassBookingRepository.CountPastAttended(Guid memberId)` — written by Member B, used inside your
  `ProgressService.GetSummary()` to count how many classes the member has attended.

## Contract you expose to others
- `IPaymentService.RecordPayment(Guid membershipId, Guid userId, decimal amount)` — internal only, called by
  Member A's `MembershipService.Purchase()`. There is **no public endpoint** that creates a payment directly.

## Endpoints you own
| Method | Route | Access |
|---|---|---|
| POST | /api/progress | Member |
| GET | /api/progress | Member |
| GET | /api/progress/summary | Member |
| GET | /api/payments/my | Member |

## Git
```
git checkout -b feature/progress
# copy files, commit
git push origin feature/progress

git checkout -b feature/payment
# copy files, commit
git push origin feature/payment
```
Open a Pull Request for review by Member A (per the team's review order: A reviews B, B reviews C, C reviews A).
