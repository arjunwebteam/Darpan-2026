<?php

if(isset($_POST['submit1'])){
$name=$_POST['name1'];
$email=$_POST['email1'];
$phone=$_POST['phone1'];
$address=$_POST['address1'];
$pincode=$_POST['pincode1'];
$services=$_POST['services1'];
$calendar=$_POST['UpdatedDate2'];
$timeslot=$_POST['timeslots1'];
$onlinemode=$_POST['mode1'];
$to="info@darpanfurnishings.com,vgreenmedia@gmail.com";

$subject='You have received a new mail. Details of the customer mentioned below:';

//$message="Name: ".$name."\n"."Email: ".$email."\n"."Phone: ".$phone."\n"."Address: ".$address."\n"."Pincode: ".$pincode"\n". "Services: ".$services."\n"."Calendar: ".$calendar."\n"."Timeslot: ".$timeslot."\n"."Preferred Mode: ".$onlinemode;
$message="Name: ".$name."\n"."Email: ".$email."\n"."Phone Number: ".$phone."\n"."Address: ".$address."\n"."Pincode: ".$pincode."\n"."Services: ".$services."\n"."Calendar: ".$calendar."\n"."Time Slots: ".$timeslot."\n"."Preferred Mode: ".$onlinemode;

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
