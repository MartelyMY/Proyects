<?php
header('Content-Type: application/json');
include "databaseConnect.php";

$query = $conn->prepare("SELECT * FROM logros");
$query->execute();
$result = $query->get_result();

$logros = [];
while ($row = $result->fetch_assoc()) {
    $logros[] = $row;
}

echo json_encode($logros);

$query->close();
$conn->close();
?>
