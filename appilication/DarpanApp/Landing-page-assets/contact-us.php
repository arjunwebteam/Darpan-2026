<?php

if(isset($_POST['submit'])){
$name=$_POST['name'];
$email=$_POST['email'];
$phone=$_POST['phone'];

$address=$_POST['address'];
$cars=$_POST['cars'];
$birthdaytime=$_POST['birthdaytime'];

$to="info@darpanfurnishings.com,vgreenmedia@gmail.com";
$subject='You have received a new mail. Details of the customer mentioned below:';

$message="Name: ".$name."\n"."Email: ".$email."\n"."Phone: ".$phone."\n". "Address: "."\n\n".$address. "\n". "What are you looking for: ".$cars."\n". "\n". "Date & Time Slot: ".$birthdaytime;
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
