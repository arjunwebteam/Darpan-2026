
$(document).ready(function(){
	$(".toggle_container").hide();
	$("div.expand_heading").toggle(function(){
		$(this).addClass("active"); 
		}, function () {
		$(this).removeClass("active");
	});
	$("div.expand_heading").click(function(){
		$(this).next(".toggle_container").slideToggle("slow");
	});
	$(".expand_all").toggle(function(){
		$(this).addClass("expanded"); 
		}, function () {
		$(this).removeClass("expanded");
	});
	$(".expand_all").click(function(){
		$(".toggle_container").slideToggle("slow");
	}); 
	
// secound  
$(".toggle_container1").hide();
	$("div.expand_heading1").toggle(function(){
		$(this).addClass("active"); 
		}, function () {
		$(this).removeClass("active");
	});
	$("div.expand_heading1").click(function(){
		$(this).next(".toggle_container1").slideToggle("slow");
	});
	$(".expand_all1").toggle(function(){
		$(this).addClass("expanded1"); 
		}, function () {
		$(this).removeClass("expanded1");
	});
	$(".expand_all1").click(function(){
		$(".toggle_container1").slideToggle("slow");
	}); 
	
	
	
	$(".toggle_container2").hide();
	$("div.expand_heading2").toggle(function(){
		$(this).addClass("active"); 
		}, function () {
		$(this).removeClass("active");
	});
	$("div.expand_heading2").click(function(){
		$(this).next(".toggle_container2").slideToggle("slow");
	});
	$(".expand_all2").toggle(function(){
		$(this).addClass("expanded2"); 
		}, function () {
		$(this).removeClass("expanded2");
	});
	$(".expand_all12").click(function(){
		$(".toggle_container2").slideToggle("slow");
	}); 
	
	
	
		$(".toggle_container3").hide();
	$("div.expand_heading3").toggle(function(){
		$(this).addClass("active"); 
		}, function () {
		$(this).removeClass("active");
	});
	$("div.expand_heading3").click(function(){
		$(this).next(".toggle_container3").slideToggle("slow");
	});
	$(".expand_all3").toggle(function(){
		$(this).addClass("expanded3"); 
		}, function () {
		$(this).removeClass("expanded3");
	});
	$(".expand_all13").click(function(){
		$(".toggle_container3").slideToggle("slow");
	}); 
	 	
});

// currency
$(function() { 
$("#showCal").click(function () {
$("#priceCalc").toggle("slow");
});  
});

// Slide shows
$(function() { 
	//	Scrolled by user interaction
	$('#foo1').carouFredSel({  
		pagination: "#pager2",
	auto: {pauseDuration: 2000}
	});   
});


// tolltip
$(function(){
$(".tiptip").tipTip();
});

// banner
jQuery(window).load(function() {
    jQuery('#slider').nivoSlider();
});





