# Migration Plan: TiendaMVC (AgroSantos)
## From Local SQL Server to Supabase PostgreSQL on Render with Enhanced Authentication

**Project:** TiendaMVC (AgroSantos e-commerce platform)  
**Current Stack:** ASP.NET Core MVC 10, EF Core 10, Local SQL Server, ASP.NET Identity  
**Target Stack:** ASP.NET Core MVC 10, EF Core 10, Supabase PostgreSQL, Render hosting, enhanced authentication & password recovery  
**Timeline:** 5 phases, ~2–3 weeks  
**Risk Level:** Medium (database migration + auth hardening)

---

## Phase 1: Pre-migration Audit & Planning (Days 1–2)

### Objectives
- Document current database schema and dependencies
- Identify authentication gaps and security vulnerabilities
- Create rollback strategy
- Provision cloud infrastructure

### Step-by-step tasks

#### 1.1 Document current state
- Export SQL Server schema: `sqlcmd -S localhost -E -Q "sp_tables" > schema_backup.sql`
- List all stored procedures, triggers, computed columns, constraints
- Document all T-SQL-specific features (e.g., `IDENTITY`, `DEFAULT`, `CHECK` constraints)
- Export sample data for testing (non-sensitive)
- Record all connection strings and environment variables in `appsettings.json` and `appsettings.Development.json`

#### 1.2 Audit authentication & security
- Review `ApplicationUser` model: check for missing fields (phone, 2FA secret, password reset token expiry)
- Inspect `AccountController`: identify missing password recovery flow, rate limiting, account lockout configuration
- Check `Program.cs`: verify identity options (password policy, session timeout, token lifespan)
- Document any hardcoded secrets or missing encryption
- Test current login/logout flow, password reset flow
- Identify GDPR/compliance gaps (data retention, user deletion, audit logs)

#### 1.3 Set up cloud infrastructure
- Create Supabase project (or Neon): note project URL, public key, database password
- Create PostgreSQL database user with least-privilege permissions
- Enable connection pooling (PgBouncer on Supabase)
- Create Supabase bucket for image storage (if migrating from local disk)
- Create Render account and link GitHub repository
- Generate Render API token for CI/CD (if needed)

#### 1.4 Create migration rollback plan
- Full SQL Server backup before any migration step
- Document connection string rollback procedure
- Plan for database failover within first 48 hours if critical issues arise

**Personalized Prompt for Phase 1:**
> You are a database migration specialist. Analyze the ASP.NET Core MVC application structure in the provided codebase. Identify and document: (1) all database tables, relationships, indexes, and constraints; (2) all T-SQL-specific features and their PostgreSQL equivalents; (3) authentication & authorization implementation details; (4) security vulnerabilities in the current auth system (missing password recovery, no 2FA, no rate limiting); (5) all environment-specific configuration. Output: a JSON file listing all findings with risk ratings and migration notes for each table.

---

## Phase 2: EF Core Provider Migration & Schema Translation (Days 3–5)

### Objectives
- Update EF Core to use Npgsql (PostgreSQL provider)
- Translate SQL Server schema to PostgreSQL-compatible schema
- Create and test EF Core migrations
- Verify data type mappings

### Step-by-step tasks

#### 2.1 Update dependencies
- Remove `Microsoft.EntityFrameworkCore.SqlServer` NuGet package
- Add `Npgsql.EntityFrameworkCore.PostgreSQL` (latest stable)
- Update `Program.cs`: replace `UseSqlServer()` with `UseNpgsql()`
- Test: `dotnet build` and `dotnet ef migrations list` should run without errors

#### 2.2 Translate schema to PostgreSQL
- Review all column types: SQL Server `nvarchar(max)` → PostgreSQL `text`, `int` → `integer`, `bigint` → `bigint`, `uniqueidentifier` → `uuid`
- Handle computed columns: replace with database views or EF Core value objects
- Remove T-SQL specific constraints; use PostgreSQL equivalents
- Update `OnModelCreating` in `ApplicationDbContext`:
  - Replace `HasDefaultValue()` with PostgreSQL-compatible syntax
  - Update string lengths: `.HasMaxLength(255)` becomes explicit
  - Configure JSON columns if needed: `.HasColumnType("jsonb")`
  - Ensure all `Identity` columns are mapped correctly

#### 2.3 Create new migrations
- Create new migration: `dotnet ef migrations add InitialPostgreSQLSchema`
- Review generated migration SQL: `dotnet ef migrations script`
- Verify no T-SQL syntax remains (e.g., `CONSTRAINT`, `IDENTITY` should be PostgreSQL equivalents)
- Test locally (optional: use Docker PostgreSQL container for local testing)

#### 2.4 Update connection string
- In `appsettings.json`:
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SUPABASE_HOST;Port=5432;Database=YOUR_DB;User Id=postgres;Password=YOUR_PASSWORD;SSL Mode=Require;"
  }
  ```
- Store sensitive values in Render environment variables (not in code)

#### 2.5 Test migrations locally
- Create local PostgreSQL test database (Docker or local install)
- Run: `dotnet ef database update`
- Verify all tables, relationships, and indexes are created
- Spot-check data types and constraints

**Personalized Prompt for Phase 2:**
> You are an EF Core migration expert specializing in SQL Server to PostgreSQL migrations. Given the current ASP.NET Core DbContext and SQL Server schema, generate: (1) updated `OnModelCreating()` configuration for PostgreSQL; (2) a new EF Core migration file that converts all SQL Server-specific types and constraints to PostgreSQL equivalents; (3) a SQL migration script showing the exact DDL changes; (4) a test suite validating schema integrity post-migration. Use Npgsql.EntityFrameworkCore.PostgreSQL conventions.

---

## Phase 3: Data Migration & Validation (Days 6–8)

### Objectives
- Migrate production data from SQL Server to PostgreSQL
- Validate data integrity
- Test application against migrated data
- Create data rollback procedure

### Step-by-step tasks

#### 3.1 Prepare data export
- From SQL Server, export all tables to CSV or SQL insert scripts
- Exclude audit/log tables (optional: truncate old logs)
- Anonymize PII if exporting to development environment
- Create backup: `BACKUP DATABASE [YourDB] TO DISK = 'C:\backup.bak'`

#### 3.2 Data transfer approach
- **Option A (small dataset <100MB):** Use SSMS Export/Import or CSV files → PostgreSQL import via `COPY` command
- **Option B (large dataset >100MB):** Use Supabase's native import or AWS DMS
- **Option C (live sync):** Use Talend or Stitch Data (SaaS ETL, 1–2 hours setup)
- For identity/authentication users: ensure password hashes are preserved exactly (EF Core Identity uses PBKDF2 by default)

#### 3.3 Migrate identity data
- Export `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` from SQL Server
- Verify all user passwords remain encrypted (do not decrypt/re-encrypt)
- Ensure role IDs and relationships are preserved
- Test: attempt login with migrated user credentials

#### 3.4 Validate data integrity
- Row count checks: `SELECT COUNT(*) FROM [table]` on both databases, ensure match
- Referential integrity checks: test foreign keys, no orphaned records
- Data type validation: spot-check columns (dates, decimals, text length)
- Business logic validation: test application features (search, filtering, ordering)

#### 3.5 Test application against migrated data
- Update connection string to PostgreSQL (Supabase staging URL)
- Run full integration tests: login, CRUD operations, complex queries
- Test image uploads (verify they work with Supabase Storage)
- Performance test: measure query response times, identify slow queries
- Load test: simulate 10+ concurrent users, monitor resource usage

**Personalized Prompt for Phase 3:**
> You are a data migration specialist. Create a comprehensive data migration plan for moving production data from SQL Server to PostgreSQL via Supabase, including: (1) a step-by-step CSV export and import procedure; (2) data type conversion mapping; (3) identity/authentication user migration with password hash preservation; (4) referential integrity validation scripts; (5) rollback procedures; (6) data reconciliation checklist. Output as a Markdown file with SQL examples and scripts ready to execute.

---

## Phase 4: Authentication Hardening & Password Recovery (Days 9–11)

### Objectives
- Implement secure password recovery workflow
- Add rate limiting and account lockout
- Implement optional 2FA (TOTP)
- Add security headers and CSRF protection
- Audit logging for auth events

### Step-by-step tasks

#### 4.1 Implement password recovery flow
- **Requirement:** User requests password reset via email
- In `AccountController`, add `ForgotPassword()` action:
  ```csharp
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
  {
      if (ModelState.IsValid)
      {
          var user = await _userManager.FindByEmailAsync(model.Email);
          if (user != null)
          {
              var token = await _userManager.GeneratePasswordResetTokenAsync(user);
              var callbackUrl = Url.Action("ResetPassword", "Account",
                  new { userId = user.Id, code = token }, protocol: HttpContext.Request.Scheme);
              
              // Send email with link (use SendGrid, Mailgun, or AWS SES)
              await _emailService.SendPasswordResetEmailAsync(user.Email, callbackUrl);
          }
          return RedirectToAction("ForgotPasswordConfirmation");
      }
      return View(model);
  }
  ```
- Add `ResetPassword()` action to validate token and update password
- Configure token expiry: `options.Tokens.PasswordResetTokenProvider = new DataProtectorTokenProvider<ApplicationUser>();`
- Set token expiry to 24 hours (default)

#### 4.2 Add rate limiting
- Use `AspNetCoreRateLimit` NuGet package
- Configure in `Program.cs`:
  ```csharp
  services.AddMemoryCache();
  services.Configure<IpRateLimitOptions>(Configuration.GetSection("IpRateLimiting"));
  services.AddInMemoryRateLimiting();
  services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
  app.UseIpRateLimiting();
  ```
- Apply rate limiting to login endpoint: max 5 failed attempts per 15 minutes per IP
- Configure in `appsettings.json`:
  ```json
  "IpRateLimiting": {
    "EnableEndpointRateLimiting": true,
    "StackBlockedRequests": false,
    "RealIpHeader": "X-Real-IP",
    "ClientIdHeader": "X-ClientId",
    "HttpStatusCode": 429,
    "GeneralRules": [
      {
        "Endpoint": "POST:/Account/Login",
        "Period": "15m",
        "Limit": 5
      }
    ]
  }
  ```

#### 4.3 Implement account lockout
- In `Program.cs`, configure identity options:
  ```csharp
  services.Configure<IdentityOptions>(options =>
  {
      options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
      options.Lockout.MaxFailedAccessAttempts = 5;
      options.Lockout.AllowedForNewUsers = true;
      
      options.Password.RequireDigit = true;
      options.Password.RequireLowercase = true;
      options.Password.RequireNonAlphanumeric = true;
      options.Password.RequireUppercase = true;
      options.Password.RequiredLength = 8;
      options.SignIn.RequireConfirmedEmail = true;
  });
  ```
- Update login logic to check for lockout status before attempting sign-in

#### 4.4 Add optional 2FA (TOTP)
- Add `TwoFactorEnabled` and `TwoFactorAuthenticatorKey` fields to `ApplicationUser` model
- Implement TOTP provider using `Speakeasy` or `OtpNet` NuGet package
- Add `Enable2FA()` action in `AccountController`:
  ```csharp
  public async Task<IActionResult> Enable2FA()
  {
      var user = await _userManager.GetUserAsync(User);
      var key = KeyGeneration.GenerateRandomKey(20);
      var encodedKey = Base32Encoding.ToString(key);
      
      // Generate QR code for authenticator app
      var qrCode = GenerateQrCode(user.Email, encodedKey);
      
      var model = new Enable2FAViewModel { SharedKey = encodedKey, QrCodeUrl = qrCode };
      return View(model);
  }
  ```
- Add verification step during login if 2FA is enabled

#### 4.5 Add security headers & CSRF protection
- In `Program.cs`, add middleware:
  ```csharp
  app.Use(async (context, next) =>
  {
      context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
      context.Response.Headers.Add("X-Frame-Options", "DENY");
      context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
      context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
      await next();
  });
  ```
- Ensure all forms include `@Html.AntiForgeryToken()`
- Configure CORS strictly: allow only Render domain(s)

#### 4.6 Implement auth event logging
- Create `AuthAuditLog` table with fields: `UserId`, `Action`, `Timestamp`, `IpAddress`, `UserAgent`, `Status`
- Log events: login attempt (success/fail), password reset request, 2FA enable, logout
- In `AccountController`:
  ```csharp
  await _auditLogger.LogAsync(user.Id, "LoginSuccess", HttpContext.Connection.RemoteIpAddress.ToString());
  ```
- Retain logs for 90 days (configurable), delete older logs via scheduled task

**Personalized Prompt for Phase 4:**
> You are an ASP.NET Core security expert. For the given AccountController and IdentityOptions configuration, generate: (1) a complete password recovery workflow with email token validation and 24-hour expiry; (2) rate limiting configuration for login endpoint (5 attempts per 15 minutes); (3) account lockout policy (5 failed attempts = 5-minute lockout); (4) optional TOTP-based 2FA implementation with QR code generation; (5) security headers middleware; (6) authentication audit logging with IP tracking and event types. Output as production-ready C# code and configuration JSON.

---

## Phase 5: Deployment to Render & Testing (Days 12–14)

### Objectives
- Deploy application to Render production environment
- Configure environment variables
- Set up automated database migrations on deploy
- Implement CI/CD pipeline
- Monitor and validate production deployment
- Final cutover from SQL Server to PostgreSQL

### Step-by-step tasks

#### 5.1 Prepare Render deployment
- Create `Procfile` in project root:
  ```
  web: dotnet TiendaMVC.dll
  ```
- Create `render.yaml` (Infrastructure as Code):
  ```yaml
  services:
    - type: web
      name: tiendamvc-app
      env: dotnet
      buildCommand: dotnet publish -c Release -o out
      startCommand: dotnet out/TiendaMVC.dll
      envVars:
        - key: ASPNETCORE_ENVIRONMENT
          value: Production
        - key: ASPNETCORE_URLS
          value: http://+:10000
        - key: ConnectionStrings__DefaultConnection
          fromDatabase:
            name: tiendamvc-db
  
  databases:
    - name: tiendamvc-db
      databaseName: tiendamvc
      user: postgres
      region: oregon
  ```
- Link GitHub repository to Render: Settings → Connect Repository
- Configure auto-deploy on push to `main` branch

#### 5.2 Configure environment variables in Render
- In Render dashboard, set all sensitive values:
  ```
  ConnectionStrings__DefaultConnection = postgresql://user:pass@host:5432/tiendamvc
  ASPNETCORE_ENVIRONMENT = Production
  ASPNETCORE_URLS = http://+:10000
  Supabase__Url = https://your-project.supabase.co
  Supabase__Key = your-public-key
  Supabase__Secret = your-secret-key (if applicable)
  Jwt__SecretKey = generate-a-new-strong-secret
  EmailService__ApiKey = sendgrid-api-key-here
  Logging__LogLevel__Default = Information
  ```
- Do NOT commit secrets to GitHub; always use Render secrets

#### 5.3 Set up automated database migrations
- Create a migration initialization script: `run-migrations.sh`
  ```bash
  #!/bin/bash
  set -e
  
  export ASPNETCORE_ENVIRONMENT=Production
  dotnet ef database update --no-build
  
  if [ $? -eq 0 ]; then
      echo "Migrations successful"
  else
      echo "Migration failed; rolling back deployment"
      exit 1
  fi
  ```
- In `Program.cs`, add automatic migration on startup (production):
  ```csharp
  using (var scope = app.Services.CreateScope())
  {
      var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
      if (app.Environment.IsProduction())
      {
          await db.Database.MigrateAsync();
      }
  }
  ```

#### 5.4 Configure CI/CD pipeline (GitHub Actions)
- Create `.github/workflows/deploy.yml`:
  ```yaml
  name: Deploy to Render
  
  on:
    push:
      branches: [main]
  
  jobs:
    build-and-deploy:
      runs-on: ubuntu-latest
      steps:
        - uses: actions/checkout@v3
        
        - name: Setup .NET
          uses: actions/setup-dotnet@v3
          with:
            dotnet-version: '10.0.x'
        
        - name: Restore dependencies
          run: dotnet restore
        
        - name: Build
          run: dotnet build --configuration Release --no-restore
        
        - name: Run tests
          run: dotnet test --no-build --verbosity normal
        
        - name: Publish
          run: dotnet publish -c Release -o ./out
        
        - name: Deploy to Render
          env:
            RENDER_API_KEY: ${{ secrets.RENDER_API_KEY }}
          run: |
            curl -X POST https://api.render.com/v1/services/${{ secrets.RENDER_SERVICE_ID }}/deploys \
              -H "Authorization: Bearer $RENDER_API_KEY"
  ```
- Add secrets to GitHub: `Settings → Secrets and variables → Actions`

#### 5.5 Pre-production testing
- Deploy to Render staging environment first
- Run smoke tests: login, password recovery, image upload, database query
- Load test: `Apache JMeter` or `k6` with 50 concurrent users
- Security scan: `OWASP ZAP` or `Snyk` for vulnerabilities
- Monitor logs: check for errors, warnings, slow queries
- Test rollback: verify database backup and failover procedure

#### 5.6 Cutover procedure (production)
- **Day 1 (Friday 2 PM):** Deploy to Render staging, run final validation
- **Day 2 (Monday):** Schedule maintenance window (1–2 hours)
- **During maintenance:**
  1. Stop SQL Server writes (read-only mode or close old application)
  2. Final full backup of SQL Server database
  3. Run final data sync to PostgreSQL (all new records since Phase 3)
  4. Update DNS to point to Render app (or gradual traffic shift)
  5. Update all API consumers with new endpoint (if applicable)
  6. Monitor error logs closely
- **Post-cutover:** Keep SQL Server online for 7 days (read-only backup)
- **Week 2:** Run full regression tests, verify all features work

#### 5.7 Monitoring & alerting
- Set up Render monitoring: CPU, memory, disk, database connections
- Configure email alerts:
  - App crash or high error rate (>1% of requests)
  - Database connection failures
  - Slow query detection (>5s)
  - SSL certificate expiry warning (60 days before)
- Implement application-level logging:
  - Use `Serilog` to send logs to Supabase or external service (DataDog, CloudWatch)
  - Track auth events, errors, performance metrics
- Create on-call rotation for first week post-deployment

#### 5.8 Documentation & handover
- Document all Render configuration in `README.md`
- Create runbook: "How to roll back to SQL Server" (step-by-step)
- Document troubleshooting guide:
  - Database connection failures: test connection string, check firewall rules
  - Migration failures: manual rollback procedure
  - Slow queries: query profiling guide
  - 2FA issues: recovery codes and troubleshooting
- Train support team on new environment and common issues

**Personalized Prompt for Phase 5:**
> You are a DevOps engineer specializing in ASP.NET Core deployments to Render. Create a comprehensive deployment guide including: (1) a render.yaml Infrastructure as Code file for a PostgreSQL-backed ASP.NET Core MVC app; (2) GitHub Actions CI/CD pipeline with build, test, and deploy stages; (3) environment variable configuration for Production; (4) automated EF Core database migration on startup; (5) health check endpoint for monitoring; (6) rollback procedure to SQL Server if critical issues arise; (7) monitoring and alerting setup. Output as production-ready YAML and markdown documentation.

---

## Rollback Plan (If critical issues arise)

### Scenario 1: PostgreSQL connection failure
- **Detection:** App logs show `Npgsql.NpgsqlException: could not connect to server`
- **Immediate action:** Switch Render environment variable back to SQL Server connection string
- **Restart:** Redeploy to Render (auto-redeploy on env var change)
- **Timeline:** <5 minutes

### Scenario 2: Data corruption post-migration
- **Detection:** Data mismatch or missing records in app UI
- **Immediate action:** Render rollback to previous deployment (Render keeps last 5 deployments)
- **Restore:** Restore SQL Server database from backup taken in Phase 1
- **Validation:** Re-run data integrity tests from Phase 3
- **Timeline:** 15–30 minutes

### Scenario 3: Critical performance issue
- **Detection:** Page load times >10s, database queries timeout
- **Immediate action:** Analyze slow query logs, check for missing indexes
- **Fix:** Add indexes to PostgreSQL, optimize query in EF Core
- **If unfixable:** Rollback to SQL Server connection string and restart
- **Timeline:** 30–60 minutes (or immediate rollback if necessary)

---

## Post-Migration Checklist

- [ ] All users can log in with original credentials
- [ ] Password recovery email sends successfully and allows reset
- [ ] Rate limiting prevents brute force attacks
- [ ] Account lockout works after 5 failed attempts
- [ ] 2FA (if enabled) works with authenticator app
- [ ] All database queries execute faster than or equal to SQL Server baseline
- [ ] Image uploads stored in Supabase Storage and persist across redeployments
- [ ] All automated tests pass (unit, integration, E2E)
- [ ] Security headers present in HTTP responses
- [ ] CORS configured correctly (no cross-origin errors)
- [ ] Audit logs capture all authentication events
- [ ] Backups run on schedule and can be restored
- [ ] Monitoring alerts configured and tested
- [ ] Runbooks and documentation complete and reviewed by team

---

## Support & Escalation

| Issue | Contact | SLA |
|-------|---------|-----|
| Database performance | DBA + DevOps | 2 hours |
| Authentication failures | Security team | 1 hour |
| Deployment failures | DevOps | 30 minutes |
| Data loss | Incident commander | Immediate |

---

**End of Migration Plan**
