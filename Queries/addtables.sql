-- Create order: parents first, join tables last.

CREATE TABLE suppliers (
    id SERIAL PRIMARY KEY,
    supplierName VARCHAR(80) NOT NULL,
    contactPerson VARCHAR(60) NOT NULL,
    phone VARCHAR(15) NOT NULL,
    email VARCHAR(128) NOT NULL
);

CREATE TABLE addresses (
    id SERIAL PRIMARY KEY,
    addressLine VARCHAR(60) NOT NULL,
    postCode CHAR(5) NOT NULL,
    city VARCHAR(60) NOT NULL
);

CREATE TABLE addresstypes (
    id SERIAL PRIMARY KEY,
    addresstype VARCHAR(40) NOT NULL UNIQUE
);

CREATE TABLE supplieraddresses (
    address_id INTEGER NOT NULL REFERENCES addresses(id) ON DELETE CASCADE,
    supplier_id INTEGER NOT NULL REFERENCES suppliers(id) ON DELETE CASCADE,
    addresstype_id INTEGER NOT NULL REFERENCES addresstypes(id) ON DELETE RESTRICT,
    PRIMARY KEY (address_id, supplier_id, addresstype_id)
);

CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    itemNumber VARCHAR(15) NOT NULL UNIQUE,
    itemName VARCHAR(80) NOT NULL,
    pricePerKg DECIMAL NOT NULL,
    supplier_id INTEGER REFERENCES suppliers(id) ON DELETE SET NULL
);

CREATE TABLE inventory (
    id SERIAL PRIMARY KEY,
    product_id INTEGER NOT NULL REFERENCES products(id) ON DELETE CASCADE,
    quantity INT NOT NULL
);

CREATE TABLE recipes (
    id SERIAL PRIMARY KEY,
    recipeName VARCHAR(30) NOT NULL
);

CREATE TABLE recipeingredients (
    recipe_id INTEGER NOT NULL REFERENCES recipes(id) ON DELETE CASCADE,
    product_id INTEGER NOT NULL REFERENCES products(id) ON DELETE RESTRICT,
    PRIMARY KEY (recipe_id, product_id)
);
