/*
    Programa Comunal de Reciclaje
    Script 2: vistas y procedimientos almacenados

    Nota sobre el calculo de puntos:
    la formula de cada material vive en las clases de C# (Papel, Plastico, Metal,
    Electronico...), no aqui. El procedimiento recibe los puntos ya calculados y se
    encarga de lo que si le toca a la base: insertar y actualizar el saldo dentro
    de una misma transaccion. Duplicar la formula en los dos lados es la forma mas
    facil de terminar con dos resultados distintos para la misma entrega.
*/

USE ProgramaReciclaje;
GO


IF OBJECT_ID('sp_RegistrarReciclaje', 'P') IS NOT NULL DROP PROCEDURE sp_RegistrarReciclaje;
IF OBJECT_ID('sp_CanjearRecompensa', 'P') IS NOT NULL DROP PROCEDURE sp_CanjearRecompensa;
IF OBJECT_ID('sp_EstadoCuentaUsuario', 'P') IS NOT NULL DROP PROCEDURE sp_EstadoCuentaUsuario;
IF OBJECT_ID('vw_EstadisticasPorCategoria', 'V') IS NOT NULL DROP VIEW vw_EstadisticasPorCategoria;
IF OBJECT_ID('vw_RankingVecinos', 'V') IS NOT NULL DROP VIEW vw_RankingVecinos;
GO


-- Resumen que alimenta la pantalla de estadisticas y la grafica de la pagina web.
CREATE VIEW vw_EstadisticasPorCategoria
AS
SELECT
    c.Nombre                        AS Categoria,
    COUNT(r.RegistroID)             AS Entregas,
    SUM(r.Kilos)                    AS Kilos,
    SUM(r.PuntosGenerados)          AS Puntos,
    SUM(r.Co2Evitado)               AS Co2Evitado,
    CAST(SUM(r.Kilos) * 100.0 /
         NULLIF((SELECT SUM(Kilos) FROM RegistrosReciclaje), 0) AS DECIMAL(5,1)) AS Porcentaje
FROM CategoriasMaterial c
    INNER JOIN Materiales m ON m.CategoriaID = c.CategoriaID
    INNER JOIN RegistrosReciclaje r ON r.MaterialID = m.MaterialID
GROUP BY c.Nombre;
GO


/* El nivel se calcula en la vista y no se guarda en la tabla: es un dato derivado
   de PuntosHistoricos, y guardarlo obligaria a actualizarlo en cada entrega. */
CREATE VIEW vw_RankingVecinos
AS
SELECT
    p.PersonaID,
    p.Nombre,
    d.Nombre                AS Distrito,
    u.PuntosDisponibles,
    u.PuntosHistoricos,
    CASE
        WHEN u.PuntosHistoricos >= 5000 THEN 'Oro'
        WHEN u.PuntosHistoricos >= 2000 THEN 'Plata'
        WHEN u.PuntosHistoricos >= 500  THEN 'Bronce'
        ELSE 'Inicial'
    END                     AS Nivel,
    ISNULL(SUM(r.Kilos), 0) AS KilosReciclados
FROM Personas p
    INNER JOIN Usuarios u ON u.PersonaID = p.PersonaID
    INNER JOIN Distritos d ON d.DistritoID = u.DistritoID
    LEFT JOIN RegistrosReciclaje r ON r.UsuarioID = u.PersonaID
WHERE p.Activo = 1
GROUP BY p.PersonaID, p.Nombre, d.Nombre, u.PuntosDisponibles, u.PuntosHistoricos;
GO


CREATE PROCEDURE sp_RegistrarReciclaje
    @UsuarioID       INT,
    @MaterialID      INT,
    @CentroID        INT,
    @Kilos           DECIMAL(8,2),
    @PuntosGenerados INT,
    @Co2Evitado      DECIMAL(8,2),
    @RegistradoPor   INT = NULL,
    @Fecha           DATETIME2 = NULL,
    @RegistroID      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Kilos <= 0
    BEGIN
        THROW 51001, 'La cantidad entregada debe ser mayor a cero.', 1;
    END

    IF @Kilos > 500
    BEGIN
        THROW 51002, 'Una entrega individual no puede pasar de 500 kg.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM Materiales WHERE MaterialID = @MaterialID AND Activo = 1)
    BEGIN
        THROW 51003, 'El material no existe o no se esta recibiendo.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM CentrosAcopio WHERE CentroID = @CentroID AND Activo = 1)
    BEGIN
        THROW 51004, 'El centro de acopio no existe o esta cerrado.', 1;
    END

    SET @Fecha = ISNULL(@Fecha, SYSDATETIME());

    -- El insert y la actualizacion del saldo van juntos o no van:
    -- si falla el update, no puede quedar una entrega sin acreditar.
    BEGIN TRANSACTION;

    BEGIN TRY
        INSERT INTO RegistrosReciclaje
            (UsuarioID, MaterialID, CentroID, RegistradoPor, Kilos, PuntosGenerados, Co2Evitado, Fecha)
        VALUES
            (@UsuarioID, @MaterialID, @CentroID, @RegistradoPor, @Kilos, @PuntosGenerados, @Co2Evitado, @Fecha);

        SET @RegistroID = SCOPE_IDENTITY();

        UPDATE Usuarios
        SET PuntosDisponibles = PuntosDisponibles + @PuntosGenerados,
            PuntosHistoricos  = PuntosHistoricos + @PuntosGenerados
        WHERE PersonaID = @UsuarioID;

        IF @@ROWCOUNT = 0
        BEGIN
            THROW 51005, 'El vecino no esta inscrito en el programa.', 1;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


CREATE PROCEDURE sp_CanjearRecompensa
    @UsuarioID    INT,
    @RecompensaID INT,
    @Codigo       VARCHAR(30),
    @CanjeID      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Costo INT, @Stock INT, @Activa BIT, @Saldo INT, @NombreRecompensa VARCHAR(100);

    BEGIN TRANSACTION;

    BEGIN TRY
        -- UPDLOCK evita que dos cajas canjeen a la vez la ultima unidad del premio.
        SELECT @Costo = CostoPuntos,
               @Stock = Stock,
               @Activa = Activa,
               @NombreRecompensa = Nombre
        FROM Recompensas WITH (UPDLOCK, ROWLOCK)
        WHERE RecompensaID = @RecompensaID;

        IF @Costo IS NULL
        BEGIN
            THROW 51010, 'La recompensa no existe.', 1;
        END

        IF @Activa = 0
        BEGIN
            THROW 51011, 'La recompensa ya no esta en el catalogo.', 1;
        END

        IF @Stock <= 0
        BEGIN
            THROW 51012, 'La recompensa ya no tiene existencias.', 1;
        END

        SELECT @Saldo = PuntosDisponibles
        FROM Usuarios WITH (UPDLOCK, ROWLOCK)
        WHERE PersonaID = @UsuarioID;

        IF @Saldo IS NULL
        BEGIN
            THROW 51013, 'El vecino no esta inscrito en el programa.', 1;
        END

        IF @Saldo < @Costo
        BEGIN
            THROW 51014, 'El vecino no tiene puntos suficientes para este canje.', 1;
        END

        -- Primero se aparta el premio y despues se debita: si no hay stock,
        -- el vecino no puede quedarse sin puntos y sin recompensa.
        UPDATE Recompensas SET Stock = Stock - 1 WHERE RecompensaID = @RecompensaID;
        UPDATE Usuarios SET PuntosDisponibles = PuntosDisponibles - @Costo WHERE PersonaID = @UsuarioID;

        INSERT INTO Canjes (UsuarioID, RecompensaID, PuntosDebitados, Codigo)
        VALUES (@UsuarioID, @RecompensaID, @Costo, @Codigo);

        SET @CanjeID = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO


CREATE PROCEDURE sp_EstadoCuentaUsuario
    @UsuarioID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Encabezado
    SELECT * FROM vw_RankingVecinos WHERE PersonaID = @UsuarioID;

    -- Entregas
    SELECT
        r.Fecha,
        m.Nombre    AS Material,
        c.Nombre    AS Categoria,
        r.Kilos,
        r.PuntosGenerados,
        r.Co2Evitado,
        ca.Nombre   AS Centro
    FROM RegistrosReciclaje r
        INNER JOIN Materiales m ON m.MaterialID = r.MaterialID
        INNER JOIN CategoriasMaterial c ON c.CategoriaID = m.CategoriaID
        INNER JOIN CentrosAcopio ca ON ca.CentroID = r.CentroID
    WHERE r.UsuarioID = @UsuarioID
    ORDER BY r.Fecha DESC;

    -- Canjes
    SELECT
        cj.Fecha,
        cj.Codigo,
        rc.Nombre AS Recompensa,
        cj.PuntosDebitados,
        cj.Estado
    FROM Canjes cj
        INNER JOIN Recompensas rc ON rc.RecompensaID = cj.RecompensaID
    WHERE cj.UsuarioID = @UsuarioID
    ORDER BY cj.Fecha DESC;
END;
GO
