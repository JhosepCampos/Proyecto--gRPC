--Paso 1: Creamos la Base de Datos
CREATE  DATABASE TiendaBD;
GO

--Paso 2: Iniciamos la Base de Datos
USE TiendaBD;
GO

--Paso 3: Creamos la Tabla Alumno
CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL
);
GO

--Paso 4: Insertar productos
INSERT INTO Productos (Nombre, Precio) 
VALUES 
('Teclado mecánico', 149.90),
('Mouse', 79.50),
('1231', 1212.00);

--Paso 5: Listar datos
SELECT * FROM Productos;

--Paso 4: Creamos nuestro Procedimiento Almacenado
CREATE OR ALTER PROCEDURE LISTAR_PRODUCTOS
    @FILTRO VARCHAR(100) = NULL,
    @Pagina INT = 1,
    @RegistrosPorPagina INT = 5,
    @TotalRegistros INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT @TotalRegistros = COUNT(*)
    FROM Productos
    WHERE (@FILTRO IS NULL OR @FILTRO = '' OR Nombre LIKE '%' + @FILTRO + '%')
    OPTION (RECOMPILE);

    SELECT Id, Nombre, Precio
    FROM Productos
    WHERE (@FILTRO IS NULL OR @FILTRO = '' OR Nombre LIKE '%' + @FILTRO + '%')
    ORDER BY Id ASC
    OFFSET (@Pagina - 1) * @RegistrosPorPagina ROWS
    FETCH NEXT @RegistrosPorPagina ROWS ONLY
    OPTION (RECOMPILE);
END
GO


CREATE OR ALTER PROCEDURE INSERTA_PRODUCTO
(
	@Id			INT OUTPUT,
	@Nombre		VARCHAR(100),
	@Precio		DECIMAL(10, 2)
	
)
AS
BEGIN
	INSERT INTO Productos
		([Nombre], [Precio])
	VALUES
		(@Nombre,@Precio)
		SET @Id = SCOPE_IDENTITY()
END
GO

CREATE OR ALTER PROCEDURE ACTUALIZA_PRODUCTO
(
    @Id         INT,
    @Nombre     VARCHAR(100),
    @Precio     DECIMAL(10, 2)
)
AS
BEGIN
    UPDATE Productos
    SET Nombre = @Nombre,
        Precio = @Precio
    WHERE Id = @Id
END
GO

CREATE OR ALTER PROCEDURE ELIMINA_PRODUCTO
(
    @Id     INT
)
AS
BEGIN
    DELETE FROM Productos
    WHERE Id = @Id
END
GO

CREATE OR ALTER PROCEDURE OBTENER_PRODUCTO_ID
(
    @Id INT
)
AS
BEGIN
    SELECT Id, Nombre, Precio 
    FROM Productos 
    WHERE Id = @Id
END
GO