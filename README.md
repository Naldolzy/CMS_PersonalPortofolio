# CMS Personal Portofolio

## Setup database

Before running the application, execute [`database/Upgrade_CMS_PersonalPortofolio.sql`](database/Upgrade_CMS_PersonalPortofolio.sql) in SQL Server Management Studio. The script creates the portfolio schema and upgrades the existing CMS tables without deleting existing rows. It is safe to run again.

The application connection string is configured in `CMS_PersonalPortofolio.WEB/appsettings.json`. The first account registered through the application is assigned the Admin role; subsequent registrations receive the Editor role.