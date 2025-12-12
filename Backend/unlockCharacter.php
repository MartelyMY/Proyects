<?php
    header('Content-Type: application/json');
    include "databaseConnect.php";

    $userId = $_POST['user_id'] ?? 0;
    $charId = $_POST['character_id'] ?? 0;
    $unlocked = $_POST['unlocked'] ?? 'N';

    if ($userId == 0 || $charId == 0) {
        echo json_encode(["success" => false, "message" => "Datos incompletos"]);
        exit;
    }

    // Comprobar si ya existe
    $check = $conn->prepare("SELECT * FROM personajes_unlocked WHERE id_usuario=? AND id_personaje=?");
    $check->bind_param("ii", $userId, $charId);
    $check->execute();
    $result = $check->get_result();

    if ($result->num_rows == 0) {
        $query = $conn->prepare("
            INSERT INTO personajes_unlocked (id_usuario, id_personaje, unlocked) 
            VALUES (?, ?, ?)
        ");
        $query->bind_param("iis", $userId, $charId, $unlocked);
        $query->execute();
    } else {
        $query = $conn->prepare("
            UPDATE personajes_unlocked 
            SET unlocked=? 
            WHERE id_usuario=? AND id_personaje=?
        ");
        $query->bind_param("sii", $unlocked, $userId, $charId);
        $query->execute();
    }

    echo json_encode(["success" => true]);
?>