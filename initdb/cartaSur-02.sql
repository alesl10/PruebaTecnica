CREATE DATABASE IF NOT EXISTS cartaSur2;

USE cartaSur2

CREATE TABLE IF NOT EXISTS EMPLEADOS (
    id_empleado INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(100),
    apellido VARCHAR(100),
    estado BOOLEAN,
    dni VARCHAR(10)
);

CREATE TABLE IF NOT EXISTS CLIENTES (
    id_cliente INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    dni VARCHAR(10),
    nombre VARCHAR(100),
    apellido VARCHAR(100),
    direccion VARCHAR(100)
);

CREATE TABLE IF NOT EXISTS SUCURSALES (
    id_sucursal INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(100),
    direccion VARCHAR(100)
);

CREATE TABLE IF NOT EXISTS PRODUCTOS (
    id_producto INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    nombre VARCHAR(50),
    precio DECIMAL(10,2),
    descripcion VARCHAR(500),
    stock INT
);

CREATE TABLE IF NOT EXISTS VENTAS (
    id_venta INT NOT NULL PRIMARY KEY AUTO_INCREMENT,
    fecha_venta DATETIME,
    cliente_id INT,
    empleado_id INT,
    sucursal_id INT,
    importe_total DECIMAL(10,2) NULL,
    FOREIGN KEY (cliente_id) REFERENCES CLIENTES(id_cliente),
    FOREIGN KEY (empleado_id) REFERENCES EMPLEADOS(id_empleado),
    FOREIGN KEY (sucursal_id) REFERENCES SUCURSALES(id_sucursal)
);

CREATE TABLE IF NOT EXISTS VENTA_PRODUCTOS (
    id_venta INT,
    id_producto INT,
    cantidad INT,
    precio_producto DECIMAL(10,2),
    PRIMARY KEY (id_venta, id_producto),
    FOREIGN KEY (id_venta) REFERENCES VENTAS(id_venta),
    FOREIGN KEY (id_producto) REFERENCES PRODUCTOS(id_producto)
);



-- INSERTO REGISTROS PARA EL OTRO EJERCICIO
INSERT INTO EMPLEADOS (nombre, apellido, estado, dni) VALUES
('Alexis', 'Lopez', TRUE, '39844232'),
('Naiara', 'Di Blasi', TRUE, '38200761'),
('Maria', 'Fernandez', FALSE, '20913874');

INSERT INTO CLIENTES (dni, nombre, apellido, direccion) VALUES
('18233098', 'Oscar', 'Gomez', 'Union 3500'),
('40122634', 'María', 'Diaz', 'Av. Rivadavia 500');

INSERT INTO SUCURSALES (nombre, direccion) VALUES
('Centro', 'Paseo Colon 200'),
('Tres de Febrero', 'Av. Rodriguez pena 2500');

INSERT INTO PRODUCTOS (nombre, precio, descripcion, stock) VALUES
('Teclado', 19999.99, 'Teclado Mecanico Redragon', 50),
('Mouse', 2500.00, 'Mouse Logitech', 20),
('Monitor', 150000.00, 'Monitor LG', 10);

INSERT INTO VENTAS (fecha_venta, cliente_id, empleado_id, sucursal_id) VALUES 
('2025-08-26 10:30:00', 1, 1, 1),
('2025-08-26 10:30:00', 2, 2, 1),
('2025-08-15 10:30:00', 2, 2, 2),
('2025-08-23 10:30:00', 1, 1, 2);

INSERT INTO VENTA_PRODUCTOS (id_venta, id_producto, cantidad, precio_producto) VALUES 
(1, 1, 1, 19999.99),
(1, 2, 3, 2500.00),
(2, 1, 2, 19999.99),
(2, 3, 1, 150000.00),
(3, 2, 7, 2500.00),
(4, 3, 1, 150000.00);

-- CONSULTA PEDIDA PUEDO USAR LA MISMA QUE ANTES
SELECT Fecha_venta, COUNT(*) AS Cantidad_Ventas
FROM VENTAS
GROUP BY Fecha_venta
ORDER BY Cantidad_Ventas DESC
LIMIT 1;