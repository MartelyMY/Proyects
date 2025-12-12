<?php
header('Content-Type: application/json');
include "databaseConnect.php";

if (!isset($_POST['user_id'])) {
    echo json_encode(["success" => false, "message" => "user_id no recibido"]);
    exit;
}

$userId = intval($_POST['user_id']);
if ($userId <= 0) {
    echo json_encode(["success" => false, "message" => "user_id inválido"]);
    exit;
}

// JOIN para traer nombre y tipo
$query = $conn->prepare("
    SELECT pu.id_personaje, p.nombre, p.tipo, pu.unlocked
    FROM personajes_unlocked pu
    INNER JOIN personajes p ON pu.id_personaje = p.id
    WHERE pu.id_usuario = ?
");
$query->bind_param("i", $userId);
$query->execute();
$result = $query->get_result();

$characters = [];
while ($row = $result->fetch_assoc()) {
    $characters[] = $row;
}

echo json_encode(["success" => true, "characters" => $characters]);

$query->close();
$conn->close();
?>
