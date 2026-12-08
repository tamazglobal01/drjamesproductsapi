# drjamesapi

.NET 10 Web API (converted from HealthtoneApi) for Dr James product-code verification, on PostgreSQL.

## Endpoints
- `POST /api/VerifyProduct` body `{ "code": "ABC123" }` -> 200 genuine, 404 invalid/blocked, 500 error
- `GET  /api/VerifyProduct/url/{urlCode}` -> `{ "status": "success" | "unverified" | "blocked" | "error" }`
- `POST /api/ContactUs` -> mails the contact request to `EmailSettings.toEmail`

## Verification rules (from verifyProduct.aspx.cs and p-verify.aspx.cs)
- Site name `Dr James`; code must be 1-8 characters (case-insensitive match)
- Code must exist in `prod_code_verify`, SiteName = 'Dr James' or NULL, Status not Deleted/Blocked
- Every genuine verification is saved in `drjames_products_verification` (code, IP, IST time, country, city)
- On the 10th verification the code is set to `Blocked` and the admin is mailed
  ("Dr James Code Exceed Limit Enquiry"). That 10th scan is still shown as genuine; later scans are rejected.

## Setup
1. Create DB, then `psql -d drjames -f drjamesapi/Database/schema.sql`
2. Set secrets (do not commit them):
   ```
   cd drjamesapi
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:ConProd" "Host=...;Database=...;Username=...;Password=..."
   dotnet user-secrets set "EmailSettings:userName" "..."
   dotnet user-secrets set "EmailSettings:password" "..."
   dotnet user-secrets set "anvJwtTokenConfig:secret" "<long random string>"
   ```
3. `dotnet run`

## Moving existing data from SQL Server
Export `Prod_Code_Verify` (Id, Product_Code, Status, Verified_On, Verified_Loc, Verified_IP, SiteName, NEW_CODE) to CSV and
`\copy prod_code_verify (id, product_code, status, verified_on, verified_loc, verified_ip, site_name, new_code) FROM 'file.csv' CSV HEADER`,
then reset the identity: `SELECT setval(pg_get_serial_sequence('prod_code_verify','id'), (SELECT max(id) FROM prod_code_verify));`
Do the same for the verification and url tables.

## Website (Next.js) integration
- The site calls `POST /api/VerifyProduct` from its server and sends the customer IP in `X-Client-IP`.
  The header is trusted only when `X-Website-Key` equals `Website:ApiKey` (= `PRODUCT_VERIFY_API_KEY` on the site).
- `appsettings.json` now holds the SMTP password and secret keys: do not commit or share it.
- The table names in `Database/schema.sql` differ from the mapping in `ApplicationDbContext`, which follows the existing database.
