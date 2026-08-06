<?php

if(isset($_POST['submit'])){
$name=$_POST['name'];
$email=$_POST['email'];
$phone=$_POST['phone'];

$services=$_POST['services'];

$to="info@darpanfurnishings.com,vgreenmedia@gmail.com";
$subject='You have received a new mail. Details of the customer mentioned below:';

$message="Name: ".$name."\n"."Email: ".$email."\n"."Phone: ".$phone."\n". "Services: "."\n\n".$services;
$headers="From: ".$email;
if(mail($to, $subject, $message, $headers)){

//echo "<h1>sent success"." ".$name.",we will contact you soon</h1>";
header('location: success.html');
}
else{
echo "";
}


}
?>
