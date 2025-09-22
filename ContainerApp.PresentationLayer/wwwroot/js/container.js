$(document).ready(function () {
    cargarContainers();

    $(document).on("click", "#btnAgregar", function () {
        limpiarFormulario();
        $("#modalTitle").text("Agregar Contenedor");
        $("#modalContainer").modal("show");
    });

    $(document).on("click", ".btnEditar", function () {
        let cont = $(this).data();

        $("#containerId").val(cont.id);
        $("#name").val(cont.name);
        $("#capacity").val(cont.capacity);

        $("#modalTitle").text("Editar Contenedor");
        $("#modalContainer").modal("show");
    });

    $(document).on("click", "#btnGuardar", function () {
        let id = $("#containerId").val();
        let dto = {
            containerId: id ? parseInt(id) : 0,
            name: $("#name").val(),
            capacity: parseFloat($("#capacity").val())
        };

        let url = id ? "/Container/Editar" : "/Container/Crear";
        let type = id ? "PUT" : "POST";

        $.ajax({
            url: url,
            type: type,
            contentType: "application/json",
            data: JSON.stringify(dto),
            success: function () {
                $("#modalContainer").modal("hide");
                Swal.fire({
                    icon: "success",
                    title: "Éxito",
                    text: id ? "Contenedor actualizado correctamente" : "Contenedor creado correctamente"
                });
                cargarContainers();
            },
            error: function (xhr) {
                let errores = [];
                if (xhr.status === 400 && xhr.responseJSON) {
                    if (xhr.responseJSON.errors) {
                        for (let campo in xhr.responseJSON.errors) {
                            errores.push(xhr.responseJSON.errors[campo].join(", "));
                        }
                    } else if (xhr.responseJSON.error) {
                        errores.push(xhr.responseJSON.error);
                    }
                }
                if (errores.length === 0) {
                    errores.push("Error al procesar la solicitud.");
                }
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    html: errores.join("<br/>")
                });
            }
        });
    });

    $(document).on("click", ".btnEliminar", function () {
        let id = $(this).data("id");

        Swal.fire({
            title: "¿Estás seguro?",
            text: "Esta acción no se puede deshacer",
            icon: "warning",
            showCancelButton: true,
            confirmButtonText: "Sí, eliminar",
            cancelButtonText: "Cancelar"
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: "/Container/Eliminar/" + id,
                    type: "DELETE",
                    success: function () {
                        Swal.fire({
                            icon: "success",
                            title: "Eliminado",
                            text: "El contenedor fue eliminado correctamente"
                        });
                        cargarContainers();
                    },
                    error: function (xhr) {
                        let msg = xhr.responseJSON?.error || "Error al eliminar el contenedor.";
                        Swal.fire({
                            icon: "error",
                            title: "Oops...",
                            text: msg
                        });
                    }
                });
            }
        });
    });

    $(document).on("click", ".btnDetalle", function () {
        let id = $(this).data("id");

        $.get("/Container/Detalle/" + id, function (data) {
            Swal.fire({
                title: `<i class="fa-solid fa-box"></i> Detalle del Contenedor`,
                html: `
                <b>Id: </b>${data.containerId}<br/>
                <b>Nombre:</b> ${data.name} <br/>
                <b>Capacidad:</b> ${data.capacity} <br/>
                <b>Fecha creación:</b> ${new Date(data.createdDate).toLocaleDateString('es-PE')}
            `,
                icon: "info"
            });
        }).fail(function (xhr) {
            let msg = xhr.responseJSON?.error || "Error al obtener el detalle.";
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: msg
            });
        });
    });
});


function cargarContainers() {
    $.get("/Container/Lista", function (data) {
        let filas = data.map(c => `
            <tr class="text-center">
                <td>${c.name}</td>
                <td>${c.capacity}</td>
                <td>${new Date(c.createdDate).toLocaleDateString('es-PE')}</td>
                <td>
                 <button class="btn btn-sm btn-info btnDetalle" data-id="${c.containerId}">
                        <i class="fa-solid fa-circle-info"></i> Detalle
                    </button>
                    <button class="btn btn-sm btn-warning btnEditar"
                        data-id="${c.containerId}"
                        data-name="${c.name}"
                        data-capacity="${c.capacity}">
                        <i class="fa-solid fa-pen-to-square"></i> Editar
                    </button>
                    <button class="btn btn-sm btn-danger btnEliminar" data-id="${c.containerId}">
                        <i class="fa-solid fa-trash"></i> Eliminar
                    </button>
                </td>
            </tr>
        `).join("");

        $("#tablaContainers tbody").html(filas);
    });
}


function limpiarFormulario() {
    $("#containerId").val("");
    $("#name").val("");
    $("#capacity").val("");
}
