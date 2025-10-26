<?php
    header('Content-Type: application/json');
    include "databaseConnect.php";

    $userId = $_POST['user_id'];
    $logroId = $_POST['logro_id'];

    if(!isset($userId) || !isset($logroId)){
        echo json_encode(["success" => false, "message" => "Datos incompletos"]);
        exit;
    }

    $query = $conn->prepare("INSERT IGNORE INTO usuarios_logros (id_usuario, id_logro) VALUES (?, ?)");
    $query->bind_param("ii", $userId, $logroId);

    if ($query->execute()) {
        echo json_encode(["success" => true, "message" => "Logro desbloqueado"]);
    } else {
        echo json_encode(["success" => false, "message" => "Error al desbloquear logro"]);
    }

?>