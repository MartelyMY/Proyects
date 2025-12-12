<?php
header('Content-Type: application/json');
include "databaseConnect.php";

$userId = $_POST['user_id'] ?? 0;
$score  = $_POST['score']  ?? null;
$date   = $_POST['date']   ?? null;

$record = "N";
$records = [];

if ($userId == 0 || $score === null || $date === null) {
    echo json_encode([
        "success" => false,
        "message" => "Usuario invitado o datos incompletos"
    ]);
    exit;
}

// Comprobar si el usuario existe realmente
$check = $conn->prepare("SELECT id FROM usuarios WHERE id = ?");
$check->bind_param("i", $userId);
$check->execute();
$checkResult = $check->get_result();

if ($checkResult->num_rows == 0) {
    echo json_encode([
        "success" => false,
        "message" => "Usuario no válido"
    ]);
    exit;
}

// Consultar scores anteriores
$query = $conn->prepare("SELECT resultado FROM clasificacion WHERE id_usuario=?");
$query->bind_param("i", $userId);
$query->execute();
$result = $query->get_result();

if ($result->num_rows == 0) {
    $record = "S";
} else {
    while ($row = $result->fetch_assoc()) {
        $records[] = $row['resultado'];
    }

    if ($score > max($records)) {
        $record = "S";
    }
}

// Insertar score
$insert = $conn->prepare("
    INSERT INTO clasificacion (id_usuario, resultado, fecha_obtencion, record) 
    VALUES (?, ?, ?, ?)
");

$insert->bind_param("iiss", $userId, $score, $date, $record);

if ($insert->execute()) {
    echo json_encode([
        "success" => true,
        "record" => $record
    ]);
} else {
    echo json_encode([
        "success" => false,
        "message" => $conn->error
    ]);
}
?>
