<?php
    header('Content-Type: application/json');
    include "databaseConnect.php";

    $userId = $_POST['user_id'];

    if(!isset($userId)){
        echo json_encode(["success" => false, "message" => "Datos incompletos"]);
        exit;
    }

    $query = $conn->prepare("SELECT * FROM clasificacion WHERE id_usuario=? ORDER BY resultado DESC");
    $query->bind_param("i", $userId);
    $query->execute();
    $result = $query->get_result();

    
    $scores = [];
    while ($row = $result->fetch_assoc()) {
        $scores[] = $row;
    }

    echo json_encode($scores);

    $query->close();
    $conn->close();
?>