<?php
session_start();
require("conexion.php");

// Verificar que el usuario haya iniciado sesión
if (!isset($_SESSION["documento"])) {
    header("Location: ingreso.html");
    exit();
}

$documento = $_SESSION["documento"];

// Obtener los datos del usuario y la tarjeta
$sql = "SELECT u.nombre,
               u.apellido,
               t.numero_tarjeta,
               t.banco_emisor,
               t.estado,
               t.saldo,
               t.num_cuenta
        FROM usuarios u
        INNER JOIN tarjetas t
        ON u.documento = t.dni_titular
        WHERE u.documento = ?";

$stmt = mysqli_prepare($conexion, $sql);
mysqli_stmt_bind_param($stmt, "s", $documento);
mysqli_stmt_execute($stmt);

$datos = mysqli_fetch_assoc(mysqli_stmt_get_result($stmt));

$numCuenta = $datos["num_cuenta"];

// Obtener todas las liquidaciones (la primera será la más reciente)
$sqlLiquidaciones = "SELECT *
                     FROM liquidaciones
                     WHERE num_cuenta = ?
                     ORDER BY periodo DESC";

$stmt = mysqli_prepare($conexion, $sqlLiquidaciones);
mysqli_stmt_bind_param($stmt, "i", $numCuenta);
mysqli_stmt_execute($stmt);

$liquidaciones = mysqli_stmt_get_result($stmt);

$ultima = mysqli_fetch_assoc($liquidaciones);
?>

<!DOCTYPE html>
<html lang="es">

<head>
    <meta charset="UTF-8">
    <title>Mis Tarjetas</title>

    <script src="https://cdn.tailwindcss.com"></script>
</head>

<body class="bg-gray-100">

<div class="max-w-5xl mx-auto mt-10 bg-white rounded-lg shadow p-8">

    <div class="flex justify-between items-center mb-8">

        <div>
            <h1 class="text-3xl font-bold text-blue-800">
                Bienvenido <?php echo $_SESSION["nombre"]; ?>
            </h1>

            <p class="text-gray-600">
                <?php echo $_SESSION["apellido"]; ?>
            </p>
        </div>

        <a href="cerrarSesion.php"
           class="bg-red-600 text-white px-4 py-2 rounded hover:bg-red-700">
            Cerrar sesión
        </a>

    </div>

    <hr class="mb-8">

    <h2 class="text-2xl font-bold mb-4">
        Datos de la Tarjeta
    </h2>

    <div class="grid grid-cols-2 gap-4 mb-10">

        <div>
            <strong>Número:</strong><br>
            <?php echo $datos["numero_tarjeta"]; ?>
        </div>

        <div>
            <strong>Banco:</strong><br>
            <?php echo $datos["banco_emisor"]; ?>
        </div>

        <div>
            <strong>Estado:</strong><br>
            <?php echo $datos["estado"]; ?>
        </div>

        <div>
            <strong>Saldo:</strong><br>
            $<?php echo number_format($datos["saldo"],2,",","."); ?>
        </div>

    </div>

    <h2 class="text-2xl font-bold text-blue-800 mb-4">
        Última Liquidación
    </h2>

<?php if($ultima){ ?>

    <div class="border rounded p-5 bg-blue-50 mb-8">

        <p><strong>Período:</strong> <?php echo $ultima["periodo"]; ?></p>

        <p><strong>Vencimiento:</strong> <?php echo $ultima["fecha_vencimiento"]; ?></p>

        <p><strong>Total a pagar:</strong>
            $<?php echo number_format($ultima["total_a_pagar"],2,",","."); ?>
        </p>

        <p><strong>Pago mínimo:</strong>
            $<?php echo number_format($ultima["pago_minimo"],2,",","."); ?>
        </p>

    </div>

<?php } else { ?>

    <p>No existen liquidaciones.</p>

<?php } ?>

<h2 class="text-2xl font-bold text-blue-800 mb-4">
    Historial
</h2>

<table class="w-full border">

<tr class="bg-gray-200">

    <th class="border p-2">Período</th>
    <th class="border p-2">Vencimiento</th>
    <th class="border p-2">Total</th>
    <th class="border p-2">Pago mínimo</th>

</tr>

<?php while($fila = mysqli_fetch_assoc($liquidaciones)){ ?>

<tr>

    <td class="border p-2"><?php echo $fila["periodo"]; ?></td>

    <td class="border p-2"><?php echo $fila["fecha_vencimiento"]; ?></td>

    <td class="border p-2">
        $<?php echo number_format($fila["total_a_pagar"],2,",","."); ?>
    </td>

    <td class="border p-2">
        $<?php echo number_format($fila["pago_minimo"],2,",","."); ?>
    </td>

</tr>

<?php } ?>

</table>

</div>

</body>
</html>