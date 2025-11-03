<?php
    header('Content-Type: application/json');

    $host = 'localhost';
    $username = 'root';
    $password = '';
    $database = 'ut';

    $conn = new mysqli($host, $username, $password, $database);

    if ($conn->connect_error) {
        die("Error al conectar a la base de datos: " . $conn->connect_error);
    }
?>