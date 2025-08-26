# Prueba Técnica CartaSur

## Descripción
Proyecto de prueba técnica que incluye:
- API en .NET 8 (`WebApplication1`) con arquitectura en capas
- La solución mantiene la arquitectura en capas (Models, Repositories, Services, API).
- Base de datos MariaDB levantada mediante Docker
- Scripts de inicialización de la base de datos
- Documento PDF de la prueba técnica

## Requisitos
- .NET 8 SDK
- Docker (opcional, solo se utiliza para levantar la base de datos)
- Visual Studio 2022 / 2023 o VS Code

## Levantar la base de datos y la aplicación
Para levantar la base de datos, ir a la carpeta raíz del repo (`cartaSur/`) y ejecutar:

```bash
docker-compose up -d

Esto levantará un contenedor de MariaDB en el puerto 3306. Los scripts de inicialización se encuentran en la carpeta initdb/, organizados de la siguiente manera:

cartaSur-01.sql → contiene la creación de la tabla del punto 1 y su consulta.

cartaSur-02.sql → contiene la creación de la tabla del punto 2 y su consulta.
```

## Levantar API
Para levantar la API, abrir la solución pruebatecnicaCartaSur/PruebaTecnicaCartaSur.sln en Visual Studio, restaurar los paquetes NuGet y ejecutar la API. Esto permitirá consumir los endpoints y probar la aplicación de manera local.

## Endpoints
- /api/empleados 
- /api/ventas 

## Frontend simple

La solución incluye un frontend básico ubicado en la carpeta `wwwroot` del proyecto API (`WebApplication1`).  

- Contiene archivos HTML, CSS y JavaScript simples.  
- No utiliza frameworks adicionales; todo es HTML, CSS y JS puro.  

### Cómo probarlo
2. Abrir un navegador y acceder a la URL base de la API (por ejemplo `http://localhost:5000/`).
3. El navegador cargará el contenido de `wwwroot/index.html` y se podrán probar las funcionalidades básicas que consumen la API.

## Documentación adicional
El PDF de la prueba técnica está incluido en la raíz del proyecto para referencia.

