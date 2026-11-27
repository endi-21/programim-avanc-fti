# Lab01 – Instalimi i ambientit të zhvillimit

**Studenti:** Endi Brahja

## Përshkrimi
Aplikacion konsol që shfaq versionin e runtime-it (`Environment.Version`) dhe numrin e rreshtave të tabelës `Studentet` (`ExecuteScalar`).

## Hapat për ekzekutim
1. SQL Server në Docker:
   `docker run --name sql -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=<fjalëkalimi>' -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest`
2. Ekzekuto `setup.sql` (krijon bazën `StudentDB` dhe tabelën `Studentet` me 3 rreshta).
3. Connection string ruhet me user secrets:
   `dotnet user-secrets set 'ConnectionStrings:StudentDB' 'Server=localhost,1433;Database=StudentDB;User Id=sa;Password=<fjalëkalimi>;TrustServerCertificate=True;'`
4. `dotnet run`

## Screenshots

**dotnet --list-sdks**

![](screenshots/1.png)

**Tabela Studentet**

![](screenshots/2.png)

**Rezultati i programit**

![](screenshots/3.png)

## Shënim
Punuar në macOS: JetBrains Rider në vend të Visual Studio, SQL Server 2022 në Docker, Rider Database në vend të SSMS.