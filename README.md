## ReadMe

- Det går lista leverantörer, lägga till, ta bort
- Det går att lista råvaror med leverantörer, söka, lägga till, ändra o ta bort.
- updatera pris och leverantör på råvara.
- om leverantör tas bort finns råvaror kvar men `supplier_id` blir till Null

# kräver .NET 10

## själva databasen
1. har en lokaldatabas som heter `dagnysbageri`
2. kör all queries i projectet för att faktist see data eftersom jag har gjort den lokalt. `Queries/addtables.sql` och sedan `Queries/add-data.sql`
3. för att skapa en connection måste du ha `Client/appsettings.json` du kan kopiera exempel appsettings.

## Struktur

| Projekt | Ansvar |
|---|---|
| Client | Vyer, ViewModels och DTO:er |
| Core | Entiteter, interface och specifikationer |
| Infrastructure | DbContext, konfiguration och repository |

Databasdiagrammet finns i `DagnysDiagram.md`.
