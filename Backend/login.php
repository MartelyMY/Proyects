<?php
header('Content-Type: application/json');
include "databaseConnect.php";

$username = $_POST['username'];
$pass = $_POST['password'];

if (!isset($username) || !isset($pass)) {
    echo json_encode(["success" => false, "message" => "Datos incompletos"]);
    exit;
}

$sha1Pass = sha1($pass);

$checkUser = $conn->prepare("SELECT * FROM usuarios WHERE nombre = ?");
$checkUser->bind_param("s", $username);
$checkUser->execute();
$result = $checkUser->get_result();

if ($result->num_rows > 0) {
    $valid = $result->fetch_assoc();
    if ($valid['contraseña'] === $sha1Pass) {
        echo json_encode([
            "success" => true,
            "message" => "Login exitoso",
            "id_usuario" => intval($valid['id']),
            "username" => $valid['nombre'],
            "email" => $valid['email']
        ]);
    } else {
        echo json_encode(["success" => false, "message" => "Contraseña incorrecta"]);
    }
} else {
    echo json_encode(["success" => false, "message" => "Usuario no existe"]);
}

$conn->close();
?>