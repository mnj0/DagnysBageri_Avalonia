-- Run after addtables.sql. Ids come from SERIAL (1, 2, 3 ...) in insert order.

INSERT INTO suppliers (supplierName, contactPerson, phone, email) VALUES
('Arla', 'Stefan Görgren', '031-60768434', 'arlasupport@hotmail.com'),
('St Green', 'Hanna Blom', '031-57654765', 'hannablom@hotmail.com'),
('Garden', 'Johanna Nyman', '031-67999214', 'gardenco@hotmail.com'),
('Skånemejerier', 'Anette Gregow', '0703 52 98 97', 'press@skanemejerier.se');

INSERT INTO addresses (addressLine, postCode, city) VALUES
('Arlagatan 1', '34565', 'Arla Staden'),
('Grönavägen 7', '41120', 'Göteborg'),
('Trädgårdsgatan 9', '41108', 'Göteborg'),
('Mejerigatan 4', '21115', 'Malmö');

INSERT INTO addresstypes (addresstype) VALUES
('Billing'),
('Delivery'),
('Visiting');

-- (address_id, supplier_id, addresstype_id): every supplier gets a Billing address
INSERT INTO supplieraddresses (address_id, supplier_id, addresstype_id) VALUES
(1, 1, 1),
(2, 2, 1),
(3, 3, 1),
(4, 4, 1);

INSERT INTO products (itemNumber, itemName, pricePerKg, supplier_id) VALUES
('ARL-1001', 'Butter', 89.00, 1),
('ARL-1002', 'Milk', 14.50, 1),
('ARL-1003', 'Cream', 42.00, 1),
('STG-2001', 'Wheat flour', 12.90, 2),
('STG-2002', 'Rye flour', 15.50, 2),
('STG-2003', 'Oats', 18.00, 2),
('GAR-3001', 'Sugar', 16.00, 3),
('GAR-3002', 'Cinnamon', 210.00, 3),
('GAR-3003', 'Cardamom', 450.00, 3),
('SKM-4001', 'Eggs', 38.00, 4),
('SKM-4002', 'Yeast', 65.00, 4),
('SKM-4003', 'Cream cheese', 78.00, 4);

-- (product_id, quantity): one row per product
INSERT INTO inventory (product_id, quantity) VALUES
(1, 40), (2, 120), (3, 35), (4, 200), (5, 90), (6, 60),
(7, 150), (8, 10), (9, 5), (10, 80), (11, 25), (12, 30);

INSERT INTO recipes (recipeName) VALUES
('Cinnamon bun'),
('Cardamom bun'),
('Wheat bread'),
('Rye bread'),
('Oat cookie'),
('Sponge cake'),
('Cream cheese pastry');

-- (recipe_id, product_id)
INSERT INTO recipeingredients (recipe_id, product_id) VALUES
(1, 4), (1, 1), (1, 2), (1, 7), (1, 8), (1, 11),
(2, 4), (2, 1), (2, 2), (2, 7), (2, 9), (2, 11),
(3, 4), (3, 2), (3, 11),
(4, 5), (4, 4), (4, 2), (4, 11),
(5, 6), (5, 1), (5, 7), (5, 10),
(6, 4), (6, 7), (6, 10), (6, 1),
(7, 4), (7, 1), (7, 12), (7, 7), (7, 10);
