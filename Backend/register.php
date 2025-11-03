<?php
header('Content-Type: application/json');
include "databaseConnect.php";

$username = $_POST['username'] ?? null;
$email = $_POST['email'] ?? null;
$password = $_POST['password'] ?? null;

if (!$username || !$email || !$password) {
    echo json_encode(["success" => false, "message" => "Datos incompletos"]);
    exit;
}

$sha1Pass = sha1($password);

$checkUser = $conn->prepare("SELECT * FROM usuarios WHERE nombre = ?");
$checkUser->bind_param("s", $username);
$checkUser->execute();
$result = $checkUser->get_result();

if ($result->num_rows > 0) {
    echo json_encode(["success" => false, "message" => "El usuario ya existe"]);
    exit;
}

$query = $conn->prepare("INSERT INTO usuarios (nombre, email, contraseña) VALUES (?, ?, ?)");
$query->bind_param("sss", $username, $email, $sha1Pass);

if ($query->execute()) {
    echo json_encode(["success" => true, "message" => "Registro exitoso"]);
} else {
    echo json_encode(["success" => false, "message" => "Error al registrar usuario"]);
}

$conn->close();
?>
