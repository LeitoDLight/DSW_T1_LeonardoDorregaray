--PREGUNTA01
CREATE DATABASE BDVENTAS2025
GO

USE BDVENTAS2025
GO

CREATE TABLE Clientes(
    cod_cli INT IDENTITY PRIMARY KEY,
    nom_cli VARCHAR(100) NOT NULL
)
GO

CREATE TABLE Vendedor(
    cod_ven INT IDENTITY PRIMARY KEY,
    nom_ven VARCHAR(100) NOT NULL
)
GO

CREATE TABLE Ventas_Cab(
    num_vta INT IDENTITY PRIMARY KEY,
    fec_vta DATE,
    cod_cli INT,
    cod_ven INT,
    tot_vta DECIMAL(10,2),

    FOREIGN KEY (cod_cli) REFERENCES Clientes(cod_cli),
    FOREIGN KEY (cod_ven) REFERENCES Vendedor(cod_ven)
)
GO


--INSERCION DE LOS DATOS CLIENTES VENDEDOR Y 

INSERT INTO Clientes(nom_cli) VALUES
('Leonardo Fabricio'),
('Harvey Specter'),
('Elmo')
GO

INSERT INTO Vendedor(nom_ven) VALUES
('Pedro Ramos'),
('Luis Diaz'),
('Sabedondevives')
GO

INSERT INTO Ventas_Cab(fec_vta,cod_cli,cod_ven,tot_vta) VALUES
('2025-03-10',1,1,2500),
('2025-06-18',2,2,4200),
('2025-11-05',3,1,1800),
('2026-01-15',1,2,3100),
('2026-02-20',2,1,2750),
('2026-03-08',3,2,1950)
GO

--Procedimiento - se ve asi porque mi BD es del 2014 profesor, mayormente trabajo con SQL 2014 al 2008 antiguos por mi trabajo.

IF OBJECT_ID('usp_Ventas_Por_Anio') IS NOT NULL
    DROP PROCEDURE usp_Ventas_Por_Anio
GO

CREATE PROCEDURE usp_Ventas_Por_Anio
@anio INT
AS
BEGIN
    SELECT 
        v.num_vta,
        v.fec_vta,
        c.nom_cli,
        ve.nom_ven,
        v.tot_vta
    FROM Ventas_Cab v
        INNER JOIN Clientes c ON v.cod_cli = c.cod_cli
        INNER JOIN Vendedor ve ON v.cod_ven = ve.cod_ven
    WHERE YEAR(v.fec_vta) = @anio
    ORDER BY v.fec_vta DESC
END
GO

EXEC usp_Ventas_Por_Anio 2025




--PREGUNTA02
CREATE TABLE Categorias(
    cod_cat INT IDENTITY PRIMARY KEY,
    nom_cat VARCHAR(50) NOT NULL
)
GO

CREATE TABLE Articulos(
    cod_art CHAR(5) PRIMARY KEY,
    nom_art VARCHAR(50) NOT NULL,
    uni_med VARCHAR(25) NOT NULL,
    pre_art DECIMAL(7,2),
    stk_art INT,
    cod_cat INT,
    FOREIGN KEY (cod_cat) REFERENCES Categorias(cod_cat)
)
GO

-- Procedimientos
-- Procedimiento Listar categorias 
IF OBJECT_ID('usp_Listar_Categorias') IS NOT NULL
    DROP PROCEDURE usp_Listar_Categorias
GO

CREATE PROCEDURE usp_Listar_Categorias
AS
SELECT cod_cat, nom_cat FROM Categorias
GO

-- Procedimiento Listar articulos
IF OBJECT_ID('usp_Listar_Articulos') IS NOT NULL
    DROP PROCEDURE usp_Listar_Articulos
GO

CREATE PROCEDURE usp_Listar_Articulos
AS
SELECT 
    A.cod_art,
    A.nom_art,
    A.uni_med,
    A.pre_art,
    A.stk_art,
    C.nom_cat
FROM Articulos A
INNER JOIN Categorias C ON A.cod_cat = C.cod_cat
GO

-- Procedimiento Insertar articulo

IF OBJECT_ID('usp_Insertar_Articulo') IS NOT NULL
    DROP PROCEDURE usp_Insertar_Articulo
GO

CREATE PROCEDURE usp_Insertar_Articulo
@cod_art CHAR(5),
@nom_art VARCHAR(50),
@uni_med VARCHAR(25),
@pre_art DECIMAL(7,2),
@stk_art INT,
@cod_cat INT
AS
INSERT INTO Articulos VALUES(@cod_art,@nom_art,@uni_med,@pre_art,@stk_art,@cod_cat)
GO

--INSERTAR

INSERT INTO Categorias (nom_cat) VALUES ('Bebidas');
INSERT INTO Categorias (nom_cat) VALUES ('Snacks');
INSERT INTO Categorias (nom_cat) VALUES ('Limpieza');
GO

--Consulta 

select*from Articulos
select*from Categorias

