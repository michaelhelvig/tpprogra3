<?php

$conexion = new mysqli("localhost", "root", "root", "mi_banco_db");

if ($conexion->connect_error) {
    die("Error de conexión: " . $conexion->connect_error);
}

$resultado = $conexion->query("SHOW TABLES");

if ($resultado) {
    echo "Conexión exitosa.<br><br>";

    while ($fila = $resultado->fetch_array()) {
        echo $fila[0] . "<br>";
    }
}

?>