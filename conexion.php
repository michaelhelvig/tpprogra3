<?php

$conexion = mysqli_connect(
    "localhost",
    "root",
    "root",      // Cambiá esta contraseña por la de tu MySQL si es distinta
    "mi_banco_db"
);

if (!$conexion) {
    die("Error al conectar con la base de datos: " . mysqli_connect_error());
}

mysqli_set_charset($conexion, "utf8");

?>