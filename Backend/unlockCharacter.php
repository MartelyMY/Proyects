<?php
    header('Content-Type: application/json');
    include "databaseConnect.php";

    $userId = $_POST['user_id'];
    $charId = $_POST['character_id'];
    $unlocked = $_POST['unlocked'];

    if(!isset($userId) || !isset($charId)){
        echo json_encode(["success" => false, "message" => "Datos incompletos"]);
        exit;
    }

    if($unlocked == 'N'){
        $unlocked = 'S';
    }

    $query = $conn->prepare("SELECT * FROM personajes_unlocked WHERE id_usuario=? AND id_personaje=?");
    $query->bind_param("ii", $userId, $charId);
    $query->execute();
    $result = $query->get_result();
    
    if($result->num_rows == 0){
        $query = $conn->prepare("INSERT INTO personajes_unlocked (id_usuario, id_personaje, unlocked) VALUES (?, ?, ?)");
        $query->bind_param("iis", $userId, $charId, $unlocked);
        $query->execute();  
    }else{
        $query = $conn->prepare("UPDATE personajes_unlocked SET unlocked=? WHERE id_usuario=? AND id_personaje=?");
        $query->bind_param("sii",$unlocked, $userId, $charId);
        $query->execute(); 
    }
?>