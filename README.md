# DOSConsult (dosCRM)

Administrationssystem til en enkeltkonsulent: kunder, opgaver og aftaler, kalender, tidsregistrering, timerrapport og fakturagrundlag. Eksamensprojekt, 1. studieår, Datamatiker (Gruppe 12).

## Det skal du bruge

- Windows (programmet er en WPF-applikation)
- .NET 10 SDK
- SQL Server (fx Express eller Developer) kørende lokalt, og SQL Server Management Studio (SSMS)
- Visual Studio 2026 (første version med understøttelse af .NET 10), eller kun .NET 10 SDK, hvis du bruger kommandolinjen

## 1. Opret databasen

1. Åbn SSMS og forbind til din lokale SQL Server.
2. Åbn filen `SQL/DOSConsult_OpbygV3.sql`.
3. Kør hele scriptet (Ctrl+A, derefter Execute). Scriptet opretter databasen `DOSConsult`, tabellerne, de lagrede procedurer og alle danske postnumre.

Findes databasen `DOSConsult` allerede, skal den slettes først, se kommentaren øverst i scriptet. Mappen `SQL/ældre versioner sql` er gamle versioner og bruges ikke.

## 2. Start programmet

Med Visual Studio: Åbn `dosCRM.slnx`, vælg `dosCRM.UI` som startprojekt og tryk F5.

Med kommandolinjen:

```
dotnet run --project dosCRM.UI
```

Programmet forbinder som standard til `Server=localhost;Database=DOSConsult` med Windows-login. Vil du bruge en anden server eller database, så sæt miljøvariablen `DOSCRM_CONN` til en forbindelsesstreng, før programmet startes, fx:

```
Server=MINSERVER;Database=DOSConsult;Trusted_Connection=True;TrustServerCertificate=True;
```

## 3. Kør testene

Enhedstestene (MSTest) kører uden database.

I Visual Studio: Test > Kør alle tests (Ctrl+R, A).

Eller fra kommandolinjen:

```
dotnet test
```

## Opbygning

| Projekt | Indhold |
|---|---|
| `dosCRM` | Modelklasser, repository-interfaces og repositories |
| `dosCRM.UI` | WPF-applikationen: Views, ViewModels og kommandoer (MVVM) |
| `dosCRM.Tests` | Enhedstests i MSTest |
| `SQL` | Script til opbygning af databasen |
