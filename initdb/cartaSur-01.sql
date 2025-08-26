CREATE DATABASE IF NOT EXISTS cartaSur1;

USE cartaSur1;

CREATE TABLE IF NOT EXISTS VENTAS (
    ID_VENTA INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    Fecha_venta DATETIME,
    Dni_cliente VARCHAR(10),
    Nombre_empleado VARCHAR(100),
    Nombre_cliente VARCHAR(100),
    Importe_total DECIMAL(10,2),
    Direccion_envio_cliente VARCHAR(100),
    Dirección_sucursal_venta VARCHAR(100),
    Nombre_sucursal_venta VARCHAR(100),
    Producto VARCHAR(20),
    Cantidad INT
);

INSERT INTO VENTAS 
(Fecha_venta, Dni_cliente, Nombre_empleado, Nombre_cliente, Importe_total, Direccion_envio_cliente, Dirección_sucursal_venta, Nombre_sucursal_venta, Producto, Cantidad)
VALUES
('2025-08-26 10:30:00', '36288820', 'Juan Pérez', 'Alexis Lopez', 19999.99, 'Pablo Giorello 2165', 'Paseo Colon 200', 'Centro', 'Teclado', 2),
('2025-08-26 10:30:00', '36288820', 'Ezequiel Fernandez', 'Alexis Lopez', 1999.99, 'Pablo Giorello 2165', 'Paseo Colon 200', 'Centro', 'Mouse', 1),
('2025-08-20 10:30:00', '38200143', 'Jesica Diaz', 'Naiara Di Blasi', 99999.50, 'Torquinst 2200', 'Av. Rodriguez Peña 1160', 'Tres de Febrero', 'Monitor', 1),
('2025-08-15 10:30:00', '38200143', 'Martin Fernandez', 'Naiara Di Blasi', 15000, 'Torquinst 2200', 'Av. Rodriguez Peña 1160', 'Tres de Febrero', 'Gabinete', 1),
('2025-08-26 10:30:00', '38200143', 'Martin Fernandez', 'Naiara Di Blasi', 1999.99, 'Torquinst 2200', 'Av. Rodriguez Peña 1160', 'Tres de Febrero', 'Mouse', 1);


-- CONSULTA PEDIDA
SELECT Fecha_venta, COUNT(*) AS Cantidad_Ventas
FROM VENTAS
GROUP BY Fecha_venta
ORDER BY Cantidad_Ventas DESC
LIMIT 1;