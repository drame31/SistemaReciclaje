/*
    Programa Comunal de Reciclaje
    Script 3: datos de arranque

    Es el mismo contenido que carga la clase Datos/DatosIniciales.cs, para que
    la consola y la base muestren las mismas cifras al revisarlas.
    Las fechas son relativas al dia en que se corre el script.

    Los identificadores no se escriben a mano en ningun lado: se buscan por nombre
    y se guardan en variables. Asi el script sirve igual aunque el IDENTITY vaya
    por otro numero porque ya se corrio antes.
*/

USE ProgramaReciclaje;
GO

DELETE FROM Canjes;
DELETE FROM RegistrosReciclaje;
DELETE FROM Recompensas;
DELETE FROM CentrosAcopio;
DELETE FROM Materiales;
DELETE FROM CategoriasMaterial;
DELETE FROM Administradores;
DELETE FROM Usuarios;
DELETE FROM Personas;
DELETE FROM Distritos;
GO


INSERT INTO Distritos (Nombre, Canton) VALUES
    ('San Rafael',  'Montes de Oca'),
    ('Concepcion',  'Montes de Oca'),
    ('San Juan',    'Montes de Oca');
GO


INSERT INTO CategoriasMaterial (Nombre, Descripcion) VALUES
    ('Papel',       'Papel, carton y periodico limpios y secos.'),
    ('Plastico',    'PET y HDPE enjuagados.'),
    ('Vidrio',      'Envases de vidrio. No incluye espejos ni vidrio plano.'),
    ('Metal',       'Latas y chatarra. El aluminio se paga aparte.'),
    ('Electronico', 'Aparatos y componentes electronicos fuera de uso.');
GO


/* Las tarifas coinciden con las constantes de las clases del programa.
   El aluminio tiene tarifa propia porque reciclarlo evita la extraccion de bauxita,
   que es la parte que mas energia consume en toda la cadena. */
INSERT INTO Materiales (CategoriaID, Nombre, PuntosPorKilo, Co2EvitadoPorKilo, Preparacion)
SELECT c.CategoriaID, m.Nombre, m.PuntosPorKilo, m.Co2EvitadoPorKilo, m.Preparacion
FROM (VALUES
        ('Papel',       'Papel y carton',       5.00, 0.90, 'Seco, sin grasa y con las cajas desarmadas.'),
        ('Papel',       'Periodico',            5.00, 0.90, 'Seco y sin bolsas plasticas.'),
        ('Plastico',    'Plastico PET',         8.00, 1.50, 'Enjuagado, sin tapa y aplastado.'),
        ('Plastico',    'Plastico HDPE',        8.00, 1.50, 'Enjuagado y sin residuos de quimicos.'),
        ('Vidrio',      'Vidrio',               4.00, 0.30, 'Sin tapas ni residuos.'),
        ('Metal',       'Lata de aluminio',    18.00, 8.10, 'Enjuagada y aplastada.'),
        ('Metal',       'Chatarra ferrosa',    12.00, 1.80, 'Sin aceite ni pintura fresca.'),
        ('Electronico', 'Residuo electronico',  6.00, 1.40, 'Sin datos personales. Las baterias van aparte.')
     ) AS m (Categoria, Nombre, PuntosPorKilo, Co2EvitadoPorKilo, Preparacion)
    INNER JOIN CategoriasMaterial c ON c.Nombre = m.Categoria;
GO


INSERT INTO CentrosAcopio (Nombre, DistritoID, Horario)
SELECT ce.Nombre, d.DistritoID, ce.Horario
FROM (VALUES
        ('Centro de Acopio Municipal',  'San Rafael', 'L-V 8:00 a 16:00'),
        ('Escuela Republica de Panama', 'Concepcion', 'Sabados 8:00 a 12:00'),
        ('Plaza de deportes',           'San Juan',   'Ultimo domingo del mes')
     ) AS ce (Nombre, Distrito, Horario)
    INNER JOIN Distritos d ON d.Nombre = ce.Distrito;
GO


INSERT INTO Recompensas (Nombre, Patrocinador, CostoPuntos, Stock) VALUES
    ('Bolsa reutilizable',                             'Municipalidad',     300, 40),
    ('Descuento 10% en feria del agricultor',          'Feria local',       500, 25),
    ('Abono organico 5 kg',                            'Vivero municipal',  800, 15),
    ('Rebaja de 5000 colones en tributos municipales', 'Municipalidad',    2500, 10),
    ('Arbol frutal',                                   'Vivero municipal', 1200,  0);
GO


-- Personas: primero la tabla base y despues la especializacion que corresponda.
INSERT INTO Personas (Cedula, Nombre, Correo) VALUES
    ('112340567', 'Marcela Rojas', 'mrojas@muni.go.cr'),
    ('108970342', 'Ana Solis',     'ana.solis@correo.cr'),
    ('205670881', 'Luis Vargas',   'lvargas@correo.cr'),
    ('304450219', 'Karla Mendez',  'kmendez@correo.cr');
GO

INSERT INTO Administradores (PersonaID, Institucion)
SELECT PersonaID, 'Municipalidad' FROM Personas WHERE Cedula = '112340567';

INSERT INTO Usuarios (PersonaID, DistritoID)
SELECT p.PersonaID, d.DistritoID
FROM (VALUES
        ('108970342', 'San Rafael'),
        ('205670881', 'Concepcion'),
        ('304450219', 'San Juan')
     ) AS v (Cedula, Distrito)
    INNER JOIN Personas p ON p.Cedula = v.Cedula
    INNER JOIN Distritos d ON d.Nombre = v.Distrito;
GO


/* Historial de los ultimos dos meses.
   Se insertan con los puntos ya calculados, igual que hace el programa: la formula
   (bono del papel por volumen, fijo por entrega del electronico, tarifa del aluminio)
   corre en C# y la base solo guarda el resultado.
   Karla queda sin entregas a proposito, para ver la pantalla cuando no hay datos. */
DECLARE @Ana INT = (SELECT PersonaID FROM Personas WHERE Cedula = '108970342');
DECLARE @Luis INT = (SELECT PersonaID FROM Personas WHERE Cedula = '205670881');
DECLARE @Adm INT = (SELECT PersonaID FROM Personas WHERE Cedula = '112340567');

INSERT INTO RegistrosReciclaje
    (UsuarioID, MaterialID, CentroID, RegistradoPor, Kilos, PuntosGenerados, Co2Evitado, Fecha)
SELECT
    CASE r.Vecino WHEN 'Ana' THEN @Ana ELSE @Luis END,
    m.MaterialID,
    c.CentroID,
    @Adm,
    r.Kilos,
    r.Puntos,
    r.Co2,
    DATEADD(DAY, -r.DiasAtras, SYSDATETIME())
FROM (VALUES
        ('Ana',  'Vidrio',              'Centro de Acopio Municipal',  22.00,  88,  6.60, 62),
        ('Ana',  'Papel y carton',      'Centro de Acopio Municipal',  20.00, 110, 18.00, 45),
        ('Ana',  'Residuo electronico', 'Escuela Republica de Panama',  6.00,  96, 10.50, 40),
        ('Ana',  'Lata de aluminio',    'Centro de Acopio Municipal',   9.50, 171, 76.95, 34),
        ('Ana',  'Plastico PET',        'Centro de Acopio Municipal',  14.00, 112, 21.00, 28),
        ('Ana',  'Papel y carton',      'Centro de Acopio Municipal',  12.50,  69, 11.25, 21),
        ('Ana',  'Lata de aluminio',    'Centro de Acopio Municipal',   3.20,  58, 25.92, 14),
        ('Ana',  'Plastico PET',        'Escuela Republica de Panama',  5.00,  40,  7.50,  5),
        ('Luis', 'Chatarra ferrosa',    'Plaza de deportes',           20.00, 240, 36.00, 50),
        ('Luis', 'Periodico',           'Escuela Republica de Panama', 15.00,  83, 13.50, 33),
        ('Luis', 'Plastico HDPE',       'Escuela Republica de Panama',  6.00,  48,  9.00, 17),
        ('Luis', 'Vidrio',              'Escuela Republica de Panama', 18.00,  72,  5.40, 10),
        ('Luis', 'Residuo electronico', 'Centro de Acopio Municipal',   4.50,  87,  7.88,  3)
     ) AS r (Vecino, Material, Centro, Kilos, Puntos, Co2, DiasAtras)
    INNER JOIN Materiales m ON m.Nombre = r.Material
    INNER JOIN CentrosAcopio c ON c.Nombre = r.Centro;
GO


-- Se sincroniza el saldo con lo que suman las entregas insertadas arriba.
-- De aqui en adelante lo mantiene sp_RegistrarReciclaje.
UPDATE u
SET PuntosDisponibles = t.Total,
    PuntosHistoricos  = t.Total
FROM Usuarios u
    INNER JOIN (
        SELECT UsuarioID, SUM(PuntosGenerados) AS Total
        FROM RegistrosReciclaje
        GROUP BY UsuarioID
    ) t ON t.UsuarioID = u.PersonaID;
GO


/* Prueba de los procedimientos.
   Ana queda con 744 puntos y canjea el descuento de 500, igual que en la consola. */
DECLARE @Ana INT = (SELECT PersonaID FROM Personas WHERE Cedula = '108970342');
DECLARE @Recompensa INT = (SELECT RecompensaID FROM Recompensas WHERE Nombre = 'Descuento 10% en feria del agricultor');
DECLARE @CanjeID INT;

EXEC sp_CanjearRecompensa
    @UsuarioID    = @Ana,
    @RecompensaID = @Recompensa,
    @Codigo       = 'RC-AN-000001',
    @CanjeID      = @CanjeID OUTPUT;

PRINT CONCAT('Canje de prueba creado con ID ', @CanjeID);
GO


-- Verificacion
SELECT Nombre, Distrito, PuntosDisponibles, PuntosHistoricos, Nivel, KilosReciclados
FROM vw_RankingVecinos
ORDER BY PuntosHistoricos DESC;

SELECT Categoria, Entregas, Kilos, Puntos, Co2Evitado, Porcentaje
FROM vw_EstadisticasPorCategoria
ORDER BY Kilos DESC;
GO
