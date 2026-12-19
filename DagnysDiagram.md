# Mormor Dagnys DB - Entity Relationship Diagram

```mermaid
---
title: Mormor Dagnys Bageri
---
erDiagram
    ADDRESSTYPES ||--o{ SUPPLIERADDRESSES : "classifies"
    ADDRESSES ||--o{ SUPPLIERADDRESSES : "used in"
    SUPPLIERS ||--o{ SUPPLIERADDRESSES : "has"
    SUPPLIERS |o--o{ PRODUCTS : "supplies"
    PRODUCTS ||--o{ INVENTORY : "stocked as"
    PRODUCTS ||--o{ RECIPEINGREDIENTS : "used in"
    RECIPES ||--o{ RECIPEINGREDIENTS : "contains"

    SUPPLIERS {
        serial id PK
        varchar(80) supplierName
        varchar(60) contactPerson
        varchar(15) phone
        varchar(128) email
    }

    ADDRESSES {
        serial id PK
        varchar(60) addressLine
        char(5) postCode
        varchar(60) city
    }

    ADDRESSTYPES {
        serial id PK
        varchar(40) addresstype UK
    }

    SUPPLIERADDRESSES {
        int address_id PK, FK "ON DELETE CASCADE"
        int supplier_id PK, FK "ON DELETE CASCADE"
        int addresstype_id PK, FK "ON DELETE RESTRICT"
    }

    PRODUCTS {
        serial id PK
        varchar(15) itemNumber UK
        varchar(80) itemName
        decimal pricePerKg
        int supplier_id FK "nullable, ON DELETE SET NULL"
    }

    INVENTORY {
        serial id PK
        int product_id FK "ON DELETE CASCADE"
        int quantity
    }

    RECIPES {
        serial id PK
        varchar(30) recipeName
    }

    RECIPEINGREDIENTS {
        int recipe_id PK, FK "ON DELETE CASCADE"
        int product_id PK, FK "ON DELETE RESTRICT"
    }
```

## Notes
* Based on the SQL scripts (`addtables.sql` + `altertables.sql`), with two changes to match `whatIneedtodo.md`:
  * `products.supplier_id` is nullable with `ON DELETE SET NULL`.
  * `recipeingredients` has a composite primary key `(recipe_id, product_id)`.
* PNG says `recipeingredients.inventory_id`; the SQL uses `product_id`.

## Source
[Mermaid ER diagram documentation](https://mermaid.js.org/syntax/entityRelationshipDiagram.html)
