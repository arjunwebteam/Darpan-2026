<?php

if(isset($_POST['submit3'])){
$name=$_POST['name2'];
$email=$_POST['email2'];
$phone=$_POST['phone2'];
$address=$_POST['address2'];
$pincode=$_POST['pincode2'];
$services=$_POST['services2'];
$calendar=$_POST['UpdatedDate3'];
$timeslot=$_POST['timeslots2'];

$to="info@darpanfurnishings.com,vgreenmedia@gmail.com";

$subject='You have received a new mail. Details of the customer mentioned below:';

//$message="Name: ".$name."\n"."Email: ".$email."\n"."Phone: ".$phone."\n"."Address: ".$address."\n"."Pincode: ".$pincode"\n". "Services: ".$services."\n"."Calendar: ".$calendar."\n"."Timeslot: ".$timeslot."\n"."Preferred Mode: ".$onlinemode;
$message="Name: ".$name."\n"."Email: ".$email."\n"."Phone Number: ".$phone."\n"."Address: ".$address."\n"."Pincode: ".$pincode."\n"."Services: ".$services."\n"."Calendar: ".$calendar."\n"."Time Slots: ".$timeslot;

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
