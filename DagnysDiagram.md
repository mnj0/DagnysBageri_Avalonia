# Mormor Dagnys DB - Entity Relationship Diagram

```mermaid
---
title: Mormor Dagnys Database
---
erDiagram
    ADDRESSTYPE ||--o{ SUPPLIERADDRESSES : "classifies"
    ADDRESSES ||--o{ SUPPLIERADDRESSES : "used in"
    SUPPLIERS ||--o{ SUPPLIERADDRESSES : "has"
    SUPPLIERS |o--o{ PRODUCTS : "supplies"
    PRODUCTS ||--o| INVENTORY : "stocked as"
    INVENTORY ||--o{ RECIPEINGREDIENTS : "used in"
    RECIPES ||--o{ RECIPEINGREDIENTS : "contains"

    ADDRESSTYPE {
        int id PK
        varchar(40) addressType UK
    }

    ADDRESSES {
        int id PK
        varchar(60) addressLine
        char(5) postCode
        varchar(60) city
    }

    SUPPLIERADDRESSES {
        int address_id PK, FK
        int supplier_id PK, FK
        int address_type_id PK, FK
    }

    SUPPLIERS {
        int id PK
        varchar(80) supplierName
        varchar(60) contactPerson
        varchar(15) phone
        varchar(128) email
    }

    PRODUCTS {
        int id PK
        varchar(15) itemNumber UK
        varchar(80) itemName
        decimal pricePerKg
        int supplier_id FK "nullable, ON DELETE SET NULL"
    }

    INVENTORY {
        int id PK
        int product_id FK
        int quantity
    }

    RECIPES {
        int id PK
        varchar(30) recipeName
    }

    RECIPEINGREDIENTS {
        int recipe_id PK, FK
        int inventory_id PK, FK
    }
```

## Notes
* Deleting a supplier sets `products.supplier_id` to `NULL` .
* `supplieraddresses` is a join table with a composite primary key.
* `recipeingredients` links recipes to inventory (many-to-many).

## Source
[Mermaid ER diagram documentation](https://mermaid.js.org/syntax/entityRelationshipDiagram.html)
