<?php
session_start();
require("conexion.php");

if (isset($_POST["ingresar"])) {

    $tipo_doc = $_POST["tipo_doc"];
    $documento = trim($_POST["documento"]);
    $usuario = trim($_POST["usuario"]);
    $password = $_POST["password"];

    $sql = "SELECT * FROM usuarios
            WHERE documento = ?
            AND tipo_doc = ?
            AND usuario = ?
            AND password = ?";

    $stmt = mysqli_prepare($conexion, $sql);
    mysqli_stmt_bind_param($stmt, "ssss", $documento, $tipo_doc, $usuario, $password);
    mysqli_stmt_execute($stmt);

    $resultado = mysqli_stmt_get_result($stmt);

    if (mysqli_num_rows($resultado) == 1) {

        $fila = mysqli_fetch_assoc($resultado);

        // Variables de sesión
        $_SESSION["documento"] = $fila["documento"];
        $_SESSION["usuario"] = $fila["usuario"];
        $_SESSION["nombre"] = $fila["nombre"];
        $_SESSION["apellido"] = $fila["apellido"];

        header("Location: resumen.php");
        exit();

    } else {

        echo "<script>
                alert('Usuario o contraseña incorrectos.');
                window.location='ingreso.html';
              </script>";
        exit();

    }

} else {

    header("Location: ingreso.html");
    exit();

}
?>