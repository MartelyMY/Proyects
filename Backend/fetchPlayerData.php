<?php
header('Content-Type: application/json');
include "databaseConnect.php";

$user_id = $_POST['user_id'] ?? null;

if (!$user_id) {
    echo json_encode(["success" => false, "message" => "ID de usuario faltante"]);
    exit;
}

// Obtener personajes desbloqueados
$q_characters = $conn->prepare("SELECT c.id, c.name, c.type FROM characters_unlocked cu 
JOIN characters c ON cu.character_id = c.id 
WHERE cu.user_id = ?");
$q_characters->bind_param("i", $user_id);
$q_characters->execute();
$res_characters = $q_characters->get_result();
$characters = [];
while ($row = $res_characters->fetch_assoc()) {
    $characters[] = $row;
}

// Obtener logros
$q_achievements = $conn->prepare("SELECT achievement_name, unlocked, date_unlocked FROM achievements WHERE user_id = ?");
$q_achievements->bind_param("i", $user_id);
$q_achievements->execute();
$res_achievements = $q_achievements->get_result();
$achievements = [];
while ($row = $res_achievements->fetch_assoc()) {
    $achievements[] = $row;
}

// Obtener puntuaciones
$q_scores = $conn->prepare("SELECT score, date FROM scores WHERE user_id = ?");
$q_scores->bind_param("i", $user_id);
$q_scores->execute();
$res_scores = $q_scores->get_result();
$scores = [];
while ($row = $res_scores->fetch_assoc()) {
    $scores[] = $row;
}

echo json_encode([
    "success" => true,
    "characters" => $characters,
    "achievements" => $achievements,
    "scores" => $scores
]);

$conn->close();
?>
