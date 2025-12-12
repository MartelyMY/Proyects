<?php
header('Content-Type: application/json');
include "databaseConnect.php";

$userId = $_POST['user_id'] ?? 0;
$logroId = $_POST['logro_id'] ?? 0;

if ($userId == 0 || $logroId == 0) {
    echo json_encode(["success" => false, "message" => "Datos inválidos"]);
    exit;
}

$query = $conn->prepare("
    INSERT INTO usuarios_logros (id_usuario, id_logro) 
    VALUES (?, ?)
    ON DUPLICATE KEY UPDATE id_logro = id_logro
");

$query->bind_param("ii", $userId, $logroId);

if ($query->execute()) {
    echo json_encode([
        "success" => true,
        "duplicado" => ($query->affected_rows == 0)
    ]);
} else {
    echo json_encode([
        "success" => false,
        "error" => $conn->error
    ]);
}
?>
