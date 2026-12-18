# GymFlow empty project skeleton builder
# Run from the GymFlow solution root in Visual Studio Developer PowerShell.
# Existing C# source files are backed up outside the project, then emptied.

$ErrorActionPreference = 'Stop'

$root = (Get-Location).Path
$requiredProjects = @(
    'GymFlow.API\GymFlow.API.csproj',
    'GymFlow.Business\GymFlow.Business.csproj',
    'GymFlow.Data\GymFlow.Data.csproj'
)

foreach ($project in $requiredProjects) {
    if (-not (Test-Path (Join-Path $root $project))) {
        throw "Run this script from the GymFlow solution root. Missing: $project"
    }
}

Write-Host "GymFlow root: $root" -ForegroundColor Cyan

# Back up existing handwritten C# files OUTSIDE the repository.
$timestamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$backupRoot = Join-Path (Split-Path $root -Parent) "GymFlow_Code_Backup_$timestamp"
$existingCsFiles = Get-ChildItem -Path $root -Filter '*.cs' -File -Recurse |
    Where-Object {
        $_.FullName -notmatch '[\\/](bin|obj|\.vs)[\\/]' -and
        $_.FullName -notlike "$backupRoot*"
    }

if ($existingCsFiles.Count -gt 0) {
    foreach ($file in $existingCsFiles) {
        $relative = $file.FullName.Substring($root.Length).TrimStart([char[]]@('\','/'))
        $backupPath = Join-Path $backupRoot $relative
        $backupDirectory = Split-Path $backupPath -Parent
        New-Item -ItemType Directory -Path $backupDirectory -Force | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $backupPath -Force
    }
    Write-Host "[BACKUP] Existing C# files copied to: $backupRoot" -ForegroundColor Yellow
}
else {
    Write-Host '[BACKUP] No existing handwritten C# files found.' -ForegroundColor Yellow
}

# Folder and file manifest based on the GymFlow team work-division structure.
$relativeCsFiles = @(
    # API - Controllers
    'GymFlow.API\Controllers\AuthController.cs',
    'GymFlow.API\Controllers\PlansController.cs',
    'GymFlow.API\Controllers\MembershipsController.cs',
    'GymFlow.API\Controllers\ClassesController.cs',
    'GymFlow.API\Controllers\BookingsController.cs',
    'GymFlow.API\Controllers\TrainerController.cs',
    'GymFlow.API\Controllers\ProgressController.cs',
    'GymFlow.API\Controllers\AttendanceController.cs',
    'GymFlow.API\Controllers\PaymentsController.cs',
    'GymFlow.API\Middleware\ExceptionHandlingMiddleware.cs',
    'GymFlow.API\Extensions\ServiceCollectionExtensions.cs',
    'GymFlow.API\Extensions\AuthExtensions.cs',
    'GymFlow.API\Program.cs',

    # Business - Common
    'GymFlow.Business\Common\ApiResponse.cs',
    'GymFlow.Business\Common\Roles.cs',
    'GymFlow.Business\Common\Policies.cs',

    # Business - Exceptions
    'GymFlow.Business\Exceptions\NotFoundException.cs',
    'GymFlow.Business\Exceptions\BadRequestException.cs',
    'GymFlow.Business\Exceptions\ConflictException.cs',
    'GymFlow.Business\Exceptions\ForbiddenException.cs',
    'GymFlow.Business\Exceptions\UnauthorizedException.cs',

    # Business - Helpers
    'GymFlow.Business\Helpers\JwtTokenGenerator.cs',
    'GymFlow.Business\Helpers\PasswordHasher.cs',
    'GymFlow.Business\Helpers\BmiCalculator.cs',

    # Business - DTOs / Auth
    'GymFlow.Business\DTOs\Auth\RegisterRequestDto.cs',
    'GymFlow.Business\DTOs\Auth\LoginRequestDto.cs',
    'GymFlow.Business\DTOs\Auth\AuthResponseDto.cs',
    'GymFlow.Business\DTOs\Auth\UserResponseDto.cs',

    # Business - DTOs / Plans
    'GymFlow.Business\DTOs\Plans\PlanCreateDto.cs',
    'GymFlow.Business\DTOs\Plans\PlanUpdateDto.cs',
    'GymFlow.Business\DTOs\Plans\PlanResponseDto.cs',

    # Business - DTOs / Memberships
    'GymFlow.Business\DTOs\Memberships\PurchaseMembershipDto.cs',
    'GymFlow.Business\DTOs\Memberships\MembershipResponseDto.cs',

    # Business - DTOs / Classes
    'GymFlow.Business\DTOs\Classes\ClassCreateDto.cs',
    'GymFlow.Business\DTOs\Classes\ClassUpdateDto.cs',
    'GymFlow.Business\DTOs\Classes\ClassResponseDto.cs',

    # Business - DTOs / Bookings
    'GymFlow.Business\DTOs\Bookings\BookingCreateDto.cs',
    'GymFlow.Business\DTOs\Bookings\BookingResponseDto.cs',
    'GymFlow.Business\DTOs\Bookings\TrainerDashboardItemDto.cs',

    # Business - DTOs / Progress
    'GymFlow.Business\DTOs\Progress\ProgressCreateDto.cs',
    'GymFlow.Business\DTOs\Progress\ProgressResponseDto.cs',
    'GymFlow.Business\DTOs\Progress\ProgressSummaryDto.cs',

    # Business - DTOs / Attendance
    'GymFlow.Business\DTOs\Attendance\AttendanceMarkDto.cs',
    'GymFlow.Business\DTOs\Attendance\AttendanceResponseDto.cs',

    # Business - DTOs / Payments
    'GymFlow.Business\DTOs\Payments\PaymentResponseDto.cs',
    'GymFlow.Business\DTOs\Payments\RevenueSummaryDto.cs',

    # Business - Interfaces
    'GymFlow.Business\Interfaces\IAuthService.cs',
    'GymFlow.Business\Interfaces\IPlanService.cs',
    'GymFlow.Business\Interfaces\IMembershipService.cs',
    'GymFlow.Business\Interfaces\IClassService.cs',
    'GymFlow.Business\Interfaces\IBookingService.cs',
    'GymFlow.Business\Interfaces\ITrainerService.cs',
    'GymFlow.Business\Interfaces\IProgressService.cs',
    'GymFlow.Business\Interfaces\IAttendanceService.cs',
    'GymFlow.Business\Interfaces\IPaymentService.cs',

    # Business - Services
    'GymFlow.Business\Services\AuthService.cs',
    'GymFlow.Business\Services\PlanService.cs',
    'GymFlow.Business\Services\MembershipService.cs',
    'GymFlow.Business\Services\ClassService.cs',
    'GymFlow.Business\Services\BookingService.cs',
    'GymFlow.Business\Services\TrainerService.cs',
    'GymFlow.Business\Services\ProgressService.cs',
    'GymFlow.Business\Services\AttendanceService.cs',
    'GymFlow.Business\Services\PaymentService.cs',

    # Business - AutoMapper profiles
    'GymFlow.Business\Mappings\AuthProfile.cs',
    'GymFlow.Business\Mappings\PlanProfile.cs',
    'GymFlow.Business\Mappings\MembershipProfile.cs',
    'GymFlow.Business\Mappings\ClassProfile.cs',
    'GymFlow.Business\Mappings\BookingProfile.cs',
    'GymFlow.Business\Mappings\ProgressProfile.cs',
    'GymFlow.Business\Mappings\AttendanceProfile.cs',
    'GymFlow.Business\Mappings\PaymentProfile.cs',

    # Data - Context and read models
    'GymFlow.Data\Context\GymFlowDbContext.cs',
    'GymFlow.Data\ReadModels\TrainerDashboardRow.cs',

    # Data - Entities
    'GymFlow.Data\Entities\User.cs',
    'GymFlow.Data\Entities\MembershipPlan.cs',
    'GymFlow.Data\Entities\Membership.cs',
    'GymFlow.Data\Entities\WorkoutClass.cs',
    'GymFlow.Data\Entities\ClassBooking.cs',
    'GymFlow.Data\Entities\ProgressLog.cs',
    'GymFlow.Data\Entities\Attendance.cs',
    'GymFlow.Data\Entities\Payment.cs',

    # Data - Enums
    'GymFlow.Data\Enums\UserRole.cs',
    'GymFlow.Data\Enums\MembershipStatus.cs',
    'GymFlow.Data\Enums\BookingStatus.cs',
    'GymFlow.Data\Enums\BmiCategory.cs',
    'GymFlow.Data\Enums\AttendanceStatus.cs',
    'GymFlow.Data\Enums\PaymentMethod.cs',
    'GymFlow.Data\Enums\PaymentStatus.cs',

    # Data - Fluent configurations
    'GymFlow.Data\Configurations\UserConfiguration.cs',
    'GymFlow.Data\Configurations\MembershipPlanConfiguration.cs',
    'GymFlow.Data\Configurations\MembershipConfiguration.cs',
    'GymFlow.Data\Configurations\WorkoutClassConfiguration.cs',
    'GymFlow.Data\Configurations\ClassBookingConfiguration.cs',
    'GymFlow.Data\Configurations\ProgressLogConfiguration.cs',
    'GymFlow.Data\Configurations\AttendanceConfiguration.cs',
    'GymFlow.Data\Configurations\PaymentConfiguration.cs',

    # Data - Repository interfaces
    'GymFlow.Data\Repositories\Interfaces\IGenericRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IUserRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IPlanRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IMembershipRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IClassRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IBookingRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IProgressRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IAttendanceRepository.cs',
    'GymFlow.Data\Repositories\Interfaces\IPaymentRepository.cs',

    # Data - Repository implementations
    'GymFlow.Data\Repositories\Implementations\GenericRepository.cs',
    'GymFlow.Data\Repositories\Implementations\UserRepository.cs',
    'GymFlow.Data\Repositories\Implementations\PlanRepository.cs',
    'GymFlow.Data\Repositories\Implementations\MembershipRepository.cs',
    'GymFlow.Data\Repositories\Implementations\ClassRepository.cs',
    'GymFlow.Data\Repositories\Implementations\BookingRepository.cs',
    'GymFlow.Data\Repositories\Implementations\ProgressRepository.cs',
    'GymFlow.Data\Repositories\Implementations\AttendanceRepository.cs',
    'GymFlow.Data\Repositories\Implementations\PaymentRepository.cs',

    # Data - Seed and dependency registration
    'GymFlow.Data\Seed\DbSeeder.cs',
    'GymFlow.Data\DependencyInjection.cs'
)

$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
$createdCount = 0
$emptiedCount = 0

foreach ($relativePath in $relativeCsFiles) {
    $fullPath = Join-Path $root $relativePath
    $directory = Split-Path $fullPath -Parent
    New-Item -ItemType Directory -Path $directory -Force | Out-Null

    if (Test-Path $fullPath) {
        [System.IO.File]::WriteAllText($fullPath, '', $utf8NoBom)
        $emptiedCount++
    }
    else {
        [System.IO.File]::WriteAllText($fullPath, '', $utf8NoBom)
        $createdCount++
    }
}

# Ensure Migrations folder is visible in Git even before EF migrations exist.
$migrationsPath = Join-Path $root 'GymFlow.Data\Migrations'
New-Item -ItemType Directory -Path $migrationsPath -Force | Out-Null
$gitkeep = Join-Path $migrationsPath '.gitkeep'
if (-not (Test-Path $gitkeep)) {
    Set-Content -LiteralPath $gitkeep -Value '' -NoNewline
}

# Create Postman placeholders only when missing; preserve existing content.
$postmanPath = Join-Path $root 'postman'
New-Item -ItemType Directory -Path $postmanPath -Force | Out-Null

$collectionPath = Join-Path $postmanPath 'GymFlow.postman_collection.json'
if (-not (Test-Path $collectionPath)) {
    @'
{
  "info": {
    "name": "GymFlow API",
    "description": "Team API collection placeholder. Add requests as endpoints are implemented.",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "item": []
}
'@ | Set-Content -LiteralPath $collectionPath -Encoding UTF8
}

$environmentPath = Join-Path $postmanPath 'GymFlow.postman_environment.json'
if (-not (Test-Path $environmentPath)) {
    @'
{
  "id": "gymflow-local-environment",
  "name": "GymFlow Local",
  "values": [
    {
      "key": "baseUrl",
      "value": "https://localhost:7001",
      "type": "default",
      "enabled": true
    },
    {
      "key": "token",
      "value": "",
      "type": "secret",
      "enabled": true
    }
  ],
  "_postman_variable_scope": "environment",
  "_postman_exported_at": "2026-12-19T00:00:00.000Z",
  "_postman_exported_using": "GymFlow Skeleton"
}
'@ | Set-Content -LiteralPath $environmentPath -Encoding UTF8
}

# Add a README only if one does not already exist.
$readmePath = Join-Path $root 'README.md'
if (-not (Test-Path $readmePath)) {
    @'
# GymFlow

Gym management system project scaffold.

## Solution structure

- `GymFlow.API` – Presentation layer and API endpoints.
- `GymFlow.Business` – DTOs, interfaces, services, and business rules.
- `GymFlow.Data` – Entities, EF Core configurations, and repositories.
- `postman` – Postman collection and local environment placeholders.

## Team workflow

Each team member should implement the files assigned to them in the project work-division document. Coordinate shared DTOs, interfaces, routes, and Git branches before merging.

> This repository currently contains the project skeleton. Implementation code and database configuration are to be added by the team.
'@ | Set-Content -LiteralPath $readmePath -Encoding UTF8
}

# Add a .gitignore only if missing.
$gitignorePath = Join-Path $root '.gitignore'
if (-not (Test-Path $gitignorePath)) {
    @'
.vs/
**/bin/
**/obj/
*.user
*.suo
*.userosscache
*.sln.docstates
.env
'@ | Set-Content -LiteralPath $gitignorePath -Encoding UTF8
}

Write-Host ''
Write-Host '============================================' -ForegroundColor Green
Write-Host 'GYMFLOW EMPTY SKELETON CREATED SUCCESSFULLY' -ForegroundColor Green
Write-Host '============================================' -ForegroundColor Green
Write-Host "Existing .cs files emptied: $emptiedCount" -ForegroundColor Cyan
Write-Host "Missing .cs files created:  $createdCount" -ForegroundColor Cyan
if ($existingCsFiles.Count -gt 0) {
    Write-Host "Backup folder: $backupRoot" -ForegroundColor Yellow
}
Write-Host 'Project files, solution files, appsettings, and existing Postman files were preserved.' -ForegroundColor Cyan
Write-Host 'Note: The skeleton is intentionally not expected to build until team members implement the files.' -ForegroundColor Yellow
