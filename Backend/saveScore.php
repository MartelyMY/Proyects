<?php
    header('Content-Type: application/json');
    include "databaseConnect.php";

    $userId = $_POST['user_id'];
    $score = $_POST['score'];
    $date = $_POST['date'];
    $record;
    $records = [];

    if(!isset($userId) || !isset($score) || !isset($date)){
        echo json_encode(["success" => false, "message" => "Datos incompletos"]);
        exit;
    }

    $query = $conn->prepare("SELECT * FROM clasificacion WHERE id_usuario=?");
    $query->bind_param("i", $userId);
    $query->execute();
    $result = $query->get_result();
    
    if($result->num_rows == 0){
        $record = 'S';
    }else{
        while($valid = $result->fetch_assoc()){
            $records[] = $valid['resultado'];
        }

        if($score > max($records)){
            $record = 'S';
        }
    }

    $query = $conn->prepare("INSERT INTO clasificacion (id_usuario, resultado, fecho_obtencion, record) VALUES (?, ?, ?, ?)");
    $query->bind_param("iiss", $userId, $score, $date, $record);
    $query->execute();
?>