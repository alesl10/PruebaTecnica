document.addEventListener("DOMContentLoaded", () => {
    const empleadoForm = document.getElementById("empleadoForm");
    const empleadoListBody = document.querySelector("#empleadoList tbody");
    const empleadosActivos = document.getElementById("empleadosActivos");
    const empleadosInactivos = document.getElementById("empleadosInactivos");
    const resultado = document.getElementById('resultado');
    const fecha = document.getElementById('fecha');

    let empleados = [];

    async function cargarEmpleadosIniciales() {
        try {
            const response = await fetch('http://localhost:5048/api/empleados');
            const data = await response.json();
            empleados = data;
            renderEmpleados();
        } catch (error) {
            console.error("Error al cargar empleados:", error);
        }
    }

    async function cargarFechaVentas() {
        try {
            const response = await fetch('http://localhost:5048/api/ventas/fecha-mas-ventas');
            const data = await response.json();
            fecha.textContent = data.mensaje;
        } catch (error) {
            console.error("Error al cargar la fecha con más ventas:", error);
            fecha.textContent = "No se pudo obtener la fecha";
        }
    }

    empleadoForm.addEventListener("submit", (e) => {
        e.preventDefault();
        const nombre = document.getElementById("nombre").value.trim();
        const apellido = document.getElementById("apellido").value.trim();
        const dni = document.getElementById("dni").value.trim();
        const estado = document.getElementById("estado").value === "Activo";

        const idEmpleado = empleados.length > 0 ? empleados[empleados.length - 1].idEmpleado + 1 : 1;

        const empleado = { idEmpleado, nombre, apellido, estado, dni };
        empleados.push(empleado);
        renderEmpleados();
        empleadoForm.reset();
    });

    function renderEmpleados() {
        empleadoListBody.innerHTML = "";
        empleadosActivos.innerHTML = "";
        empleadosInactivos.innerHTML = "";

        empleados.forEach(emp => {
            const row = document.createElement("tr");
            row.innerHTML = `
                <td>${emp.idEmpleado}</td>
                <td>${emp.nombre}</td>
                <td>${emp.apellido}</td>
                <td>${emp.dni}</td>
                <td>${emp.estado ? "Activo" : "Inactivo"}</td>
            `;
            empleadoListBody.appendChild(row);

            const li = document.createElement("li");
            li.textContent = `${emp.nombre} ${emp.apellido} - DNI: ${emp.dni}`;
            if (emp.estado) {
                empleadosActivos.appendChild(li);
            } else {
                empleadosInactivos.appendChild(li);
            }
        });
    }

    async function StatusApi() {
        resultado.textContent = "Consultando API...";
        try {
            const response = await fetch('https://svct.cartasur.com.ar/api/dummy');
            const text = await response.text();
            resultado.textContent = `${text}`;
        } catch (error) {
            resultado.textContent = `Error al consultar la API: ${error}`;
        }
    }

    cargarEmpleadosIniciales();
    cargarFechaVentas();
    StatusApi();
});
