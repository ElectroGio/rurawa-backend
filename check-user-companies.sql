-- Script to check users and their companies
-- Run this to diagnose companyId issues

-- Check all users and their companies
SELECT 
    u."Id" as "UserId",
    u."FirstName",
    u."LastName", 
    u."CompanyId",
    c."Name" as "CompanyName",
    c."TaxId" as "CompanyTaxId"
FROM "Users" u
LEFT JOIN "Companies" c ON u."CompanyId" = c."Id"
ORDER BY u."Created" DESC;

-- Check for users with invalid companyId (NULL or non-existent)
SELECT 
    u."Id" as "UserId",
    u."FirstName",
    u."LastName",
    u."Email",
    u."CompanyId"
FROM "Users" u
LEFT JOIN "Companies" c ON u."CompanyId" = c."Id"
WHERE c."Id" IS NULL;

-- Check AspNetUsers and their domain users
SELECT 
    au."Id" as "AspNetUserId",
    au."Email",
    au."DomainUserId",
    u."FirstName",
    u."LastName",
    u."CompanyId",
    c."Name" as "CompanyName"
FROM "AspNetUsers" au
LEFT JOIN "Users" u ON au."DomainUserId" = u."Id"
LEFT JOIN "Companies" c ON u."CompanyId" = c."Id"
ORDER BY au."Id" DESC;

-- Count companies
SELECT COUNT(*) as "TotalCompanies" FROM "Companies";

-- List all companies
SELECT 
    "Id",
    "Name",
    "TaxId",
    "Created"
FROM "Companies"
ORDER BY "Created" DESC;
