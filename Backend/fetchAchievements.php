<?php
    header('Content-Type: application/json');
    include "databaseConnect.php";

    $userId = $_POST['user_id'];

    if(!isset($userId)){
        echo json_encode(["success" => false, "message" => "Datos incompletos"]);
        exit;
    }

    $query = $conn->prepare("SELECT * FROM usuarios_logros WHERE id_usuario=?");
    $query->bind_param("i", $userId);
    $query->execute();
    $result = $query->get_result();

    $achievements = [];
    while ($row = $result->fetch_assoc()) {
        $achievements[] = $row;
    }

    echo json_encode($achievements);

    $query->close();
    $conn->close();
?>