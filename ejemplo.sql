USE PE_WINET_CRM;


GO
IF OBJECT_ID('dbo.Ejemplo', 'U') IS NOT NULL
    DROP TABLE dbo.Ejemplo;


GO
CREATE TABLE dbo.Ejemplo (
    Id            INT          IDENTITY (1, 1) NOT NULL PRIMARY KEY,
    Nombre        VARCHAR (50) NOT NULL,
    Categoria     VARCHAR (50) NOT NULL,
    Activo        BIT          DEFAULT 1 NOT NULL,
    FechaCreacion DATETIME     DEFAULT GETDATE() NOT NULL
);


GO
INSERT  INTO dbo.Ejemplo (
    Nombre,
    Categoria,
    Activo
)
VALUES                   ('Ejemplo 1', 'General', 1),
                         ('Ejemplo 2', 'General', 1);


GO
CREATE OR ALTER PROCEDURE dbo.usp_Example_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT   *
    FROM     dbo.Ejemplo
    ORDER BY Id ASC;
END


GO
CREATE OR ALTER PROCEDURE dbo.usp_Example_Crear
    @Nombre    VARCHAR(50),
    @Categoria VARCHAR(50),
    @Activo    BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Ejemplo (Nombre, Categoria, Activo)
    OUTPUT INSERTED.Id
    VALUES (@Nombre, @Categoria, @Activo);
END


GO
CREATE OR ALTER PROCEDURE dbo.usp_Example_Eliminar
    @Id INT
AS
BEGIN
    SET NOCOUNT OFF;

    DELETE FROM dbo.Ejemplo
    WHERE Id = @Id;
END


GO
