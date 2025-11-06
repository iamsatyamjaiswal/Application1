// JavaScript Document

(function($){
			$(window).load(function(){
				$("#questionarea").mCustomScrollbar({
					setTop:"0px"
				});
				
				$("#mailcontentarea").mCustomScrollbar({
					setTop:"0px"
				});
				$("#gallery").mCustomScrollbar({
					axis:"x",
					//theme:"dark-thin",
					autoExpandScrollbar:true,
					advanced:{autoExpandHorizontalScroll:true}
				});
				
			});
		})(jQuery);