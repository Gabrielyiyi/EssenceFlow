-- El [dbo] (schema) hace la consulta más explícita y segura.
DELETE FROM Perfumes;
GO

-- 3. Reiniciar el contador de ID
DBCC CHECKIDENT ('Perfumes', RESEED, 0);
GO

-- 4. Insertar los nuevos perfumes
INSERT INTO Perfumes
    (NombreFragancia, Marca, FamiliaOlfativa, NotaPrincipal, StockMuestrasMl, StockBotellas)
VALUES 
-- Familia: Cítrica (5)
('Sauvage', 'Dior', 'Cítrica', 'Bergotama', 1000, 20),
('Acqua di Giò', 'Armani', 'Cítrica', 'Lima', 1200, 25),
('CK One', 'Calvin Klein', 'Cítrica', 'Té Verde', 800, 30),
('Dior Homme Cologne', 'Dior', 'Cítrica', 'Pomelo', 600, 15),
('L''Eau d''Issey', 'Issey Miyake', 'Cítrica', 'Yuzu', 700, 25),

-- Familia: Amaderada (5)
('Bleu de Chanel', 'Chanel', 'Amaderada', 'Sándalo', 800, 15),
('Terre d''Hermès', 'Hermès', 'Amaderada', 'Vetiver', 700, 12),
('Santal 33', 'Le Labo', 'Amaderada', 'Sándalo', 300, 5),
('Oud Wood', 'Tom Ford', 'Amaderada', 'Madera de Oud', 400, 10),
('Explorer', 'Montblanc', 'Amaderada', 'Vetiver', 900, 30),

-- Familia: Oriental (5)
('Black Orchid', 'Tom Ford', 'Oriental', 'Trufa', 500, 10),
('Tobacco Vanille', 'Tom Ford', 'Oriental', 'Vainilla', 450, 8),
('Spicebomb', 'Viktor&Rolf', 'Oriental', 'Canela', 500, 15),
('Shalimar', 'Guerlain', 'Oriental', 'Vainilla', 350, 10),
('Le Male', 'Jean Paul Gaultier', 'Oriental', 'Lavanda', 800, 25),

-- Familia: Floral (5)
('Light Blue', 'Dolce & Gabbana', 'Floral', 'Jazín', 900, 30),
('J''adore', 'Dior', 'Floral', 'Jazín', 700, 20),
('Flowerbomb', 'Viktor&Rolf', 'Floral', 'Orquídea', 600, 15),
('Gucci Bloom', 'Gucci', 'Floral', 'Nardos', 650, 18),
('Daisy', 'Marc Jacobs', 'Floral', 'Violeta', 750, 25),

-- Familia: Fresca (5)
('Versace Eros', 'Versace', 'Fresca', 'Menta', 1100, 22),
('Cool Water', 'Davidoff', 'Fresca', 'Menta', 1000, 30),
('Aqva Pour Homme', 'Bvlgari', 'Fresca', 'Notas Acuáticas', 850, 20),
('Polo Blue', 'Ralph Lauren', 'Fresca', 'Melón', 800, 25),
('Nautica Voyage', 'Nautica', 'Fresca', 'Manzana Verde', 1200, 40),

-- Familia: Gourmand (5)
('La Vie Est Belle', 'Lancôme', 'Gourmand', 'Praliné', 600, 18),
('Black Opium', 'Yves Saint Laurent', 'Gourmand', 'Café', 500, 15),
('Angel', 'Mugler', 'Gourmand', 'Pachulí', 400, 10),
('Scandal', 'Jean Paul Gaultier', 'Gourmand', 'Miel', 550, 12),
('Good Girl', 'Carolina Herrera', 'Gourmand', 'Haba Tonka', 600, 20),

-- Familia: Frutal (5)
('Aventus', 'Creed', 'Frutal', 'Piña', 300, 5),
('Blackberry & Bay', 'Jo Malone', 'Frutal', 'Zarzamora', 300, 10),
('Lost Cherry', 'Tom Ford', 'Frutal', 'Cereza', 200, 5),
('L''Impératrice', 'Dolce & Gabbana', 'Frutal', 'Sandía', 700, 20),
('Mon Paris', 'Yves Saint Laurent', 'Frutal', 'Fresa', 600, 15);
GO

PRINT '¡ÉXITO! Se han insertado los perfumes en la base de datos correcta.';
GO