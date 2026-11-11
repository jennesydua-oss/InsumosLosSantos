/*
    Datos de demostración para AgroSantos (opcional).

    Ejecutar DESPUÉS de aplicar la migración (Update-Database), porque las tablas
    las crea Entity Framework. Los catálogos Estado, Rol, Categorias y Descuento ya vienen
    cargados desde la migración (HasData), por eso aquí solo se agregan
    Productos y Clientes para poder probar los filtros y la paginación.

    El script se puede ejecutar varias veces: solo inserta si la tabla está vacía.
*/

USE TiendaMVC_DB;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Productos)
BEGIN
    INSERT INTO dbo.Productos (Nombre, Codigo, Categoria_Id, Unidad, Precio, Impuesto, Stock, Stock_Minimo, Ubicacion, Imagen, Estado_Id)
    VALUES
        (N'Fertilizante cafetalero 18-5-15', N'FE-1850', 1, N'Saco de 46 kg',  27900.00,  1.00,   6, 40, N'A-3', NULL, 1),
        (N'Abono orgánico de broza',         N'AB-0210', 1, N'Saco de 40 kg',   6800.00,  1.00,  58, 20, N'A-5', NULL, 1),
        (N'Cal dolomita',                    N'CA-0046', 1, N'Saco de 46 kg',   5900.00,  1.00, 120, 40, N'A-6', NULL, 1),
        (N'Fungicida para roya',             N'FU-3301', 2, N'Botella de 1 L', 18500.00,  1.00,   9, 15, N'B-2', NULL, 1),
        (N'Fungicida cúprico',               N'FU-3302', 2, N'Bolsa de 1 kg',  14200.00,  1.00,  22, 10, N'B-2', NULL, 1),
        (N'Fungicida sistémico',             N'FU-3303', 2, N'Botella de 1 L', 21800.00,  1.00,  14,  8, N'B-2', NULL, 1),
        (N'Cajuela de madera',               N'CJ-0001', 3, N'Por unidad',      3200.00, 13.00,  44, 30, N'D-2', NULL, 1),
        (N'Canasto de recolección',          N'CN-0002', 3, N'Con faja',        4500.00, 13.00,  36, 20, N'D-2', NULL, 1),
        (N'Bomba de espalda 20 L',           N'HE-2020', 4, N'Por unidad',     38900.00, 13.00,  11,  5, N'D-3', NULL, 1),
        (N'Serrucho y tijera de poda',       N'HE-1104', 4, N'Juego',          12900.00, 13.00,   0,  6, N'D-1', NULL, 1),
        (N'Concentrado para ganado',         N'AN-0701', 5, N'Saco de 40 kg',  17500.00,  1.00,  25, 10, N'C-1', NULL, 1),
        (N'Desparasitante bovino',           N'VE-0410', 6, N'Frasco de 500 ml',9800.00,  1.00,  18,  8, N'C-3', NULL, 2);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Cliente)
BEGIN
    INSERT INTO dbo.Cliente (Nombre, Cedula, Zona, Direccion, Telefono, Contacto, Correo, Limite_Credito, Dias_Credito, Descuento_Id, Estado_Id)
    VALUES
        (N'Finca El Llano',           N'3-101-778412', N'Dota',        N'Santa María de Dota',       N'8834-2210', N'don Álvaro Mora', NULL, 500000.00, 30, 1, 1),
        (N'Finca Las Nubes',          N'3-101-552310', N'Tarrazú',     N'San Lorenzo de Tarrazú',    N'8811-4502', NULL,               NULL, 500000.00, 30, 1, 1),
        (N'Hacienda Copey',           N'3-101-410077', N'Dota',        N'Copey de Dota',             N'8723-9014', NULL,               NULL, 800000.00, 30, 2, 1),
        (N'Rodrigo Ureña Solís',      N'1-0932-0418',  N'León Cortés', N'San Pablo de León Cortés',  N'8650-1177', NULL,               NULL,      0.00,  0, NULL, 1),
        (N'Microbeneficio La Cumbre', N'3-102-668901', N'Tarrazú',     N'San Marcos de Tarrazú',     N'8902-3345', NULL,               NULL, 300000.00, 15, NULL, 1),
        (N'Cooperativa El Alto',      N'3-004-231145', N'León Cortés', N'Santa Cruz de León Cortés', N'2546-7788', NULL,               NULL,1000000.00, 30, 2, 1),
        (N'Marta Navarro Blanco',     N'1-1103-0567',  N'Tarrazú',     N'San Lorenzo de Tarrazú',    N'8477-5521', NULL,               NULL,      0.00,  0, NULL, 1),
        (N'Finca La Esperanza',       N'3-101-330981', N'Dota',        N'Santa María de Dota',       N'8590-6620', NULL,               NULL, 250000.00, 30, 1, 1),
        (N'Beneficio San Cayetano',   N'3-101-447320', N'Tarrazú', N'San Carlos de Tarrazú',    N'8345-1290', NULL,               NULL, 600000.00, 30, NULL, 1),
        (N'Jorge Fallas Mora',        N'1-0745-0391',  N'León Cortés', N'San Andrés de León Cortés', N'8266-0043', NULL,               NULL,      0.00,  0, NULL, 2);
END
GO

SELECT 'Productos' AS Tabla, COUNT(*) AS Total FROM dbo.Productos
UNION ALL
SELECT 'Cliente', COUNT(*) FROM dbo.Cliente
UNION ALL
SELECT 'Categorias', COUNT(*) FROM dbo.Categorias
UNION ALL
SELECT 'Descuento', COUNT(*) FROM dbo.Descuento
UNION ALL
SELECT 'Estado', COUNT(*) FROM dbo.Estado
UNION ALL
SELECT 'Rol', COUNT(*) FROM dbo.Rol;
GO
