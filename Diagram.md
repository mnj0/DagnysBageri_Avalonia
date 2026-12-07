# File of The Entities Relationship Diagram
```mermaid
graph TD
  A[Start] --> B{Decision}
  B -->|Yes| C[Finish]
  B -->|No| D[Alternate]
```
```mermaid
---
title: Order example
---
erDiagram
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--|{ LINE-ITEM : contains
    CUSTOMER }|..|{ DELIVERY-ADDRESS : uses
```



## Source
I used this documentation for the [diagram](https://mermaid.js.org/syntax/entityRelationshipDiagram.html)
I also used [this](https://markdownlivepreview.com/) for a live previer of how it would look