<?php
require("conexion.php");

if (isset($_POST["registrar"])) {

    // Obtener datos del formulario
    $tipo_doc = $_POST["tipo_doc"];
    $documento = trim($_POST["documento"]);
    $nombre = trim($_POST["nombre"]);
    $apellido = trim($_POST["apellido"]);
    $fecha_nacimiento = $_POST["fecha_nacimiento"];
    $email = trim($_POST["email"]);
    $usuario = trim($_POST["usuario"]);
    $passwordA = $_POST["passwordA"];
    $passwordB = $_POST["passwordB"];

    // Verificar que las contraseñas coincidan
    if ($passwordA != $passwordB) {
        echo "<script>
                alert('Las contraseñas no coinciden.');
                window.location='registro.html';
              </script>";
        exit();
    }

    // Buscar el usuario por DNI
    $sql = "SELECT * FROM usuarios WHERE documento = ?";
    $stmt = mysqli_prepare($conexion, $sql);
    mysqli_stmt_bind_param($stmt, "s", $documento);
    mysqli_stmt_execute($stmt);

    $resultado = mysqli_stmt_get_result($stmt);

    // Verificar que exista
    if (mysqli_num_rows($resultado) == 0) {
        echo "<script>
                alert('No existe un cliente registrado con ese documento.');
                window.location='registro.html';
              </script>";
        exit();
    }

    $fila = mysqli_fetch_assoc($resultado);

    // Verificar identidad
    if (
        $fila["tipo_doc"] != $tipo_doc ||
        $fila["nombre"] != $nombre ||
        $fila["apellido"] != $apellido ||
        $fila["fecha_nacimiento"] != $fecha_nacimiento ||
        $fila["email"] != $email
    ) {
        echo "<script>
                alert('Los datos ingresados no coinciden con los registrados por el banco.');
                window.location='registro.html';
              </script>";
        exit();
    }

    // Verificar que la cuenta no esté activada
    if ($fila["usuario"] != NULL || $fila["password"] != NULL) {
        echo "<script>
                alert('Esta cuenta ya fue activada.');
                window.location='registro.html';
              </script>";
        exit();
    }

    // Actualizar usuario y contraseña
    $update = "UPDATE usuarios
               SET usuario = ?, password = ?
               WHERE documento = ?";

    $stmt = mysqli_prepare($conexion, $update);
    mysqli_stmt_bind_param($stmt, "sss", $usuario, $passwordA, $documento);

    if (mysqli_stmt_execute($stmt)) {

        echo "<script>
                alert('Cuenta activada correctamente.');
                window.location='ingreso.html';
              </script>";

    } else {

        echo "<script>
                alert('Ocurrió un error al activar la cuenta.');
                window.location='registro.html';
              </script>";

    }

} else {

    header("Location: registro.html");
    exit();

}
?>