var NormalButtonStyle = "NormalButton";
var HoverButtonStyle = "HoverButton";
var DisabledButton = "DisabledButton";

function OnPageNavMouseOver()
{
	var btn=event.srcElement;
	if (btn.src.indexOf("Active")!=-1)
	{
		btn.className = HoverButtonStyle;
	}
	
}
	function OnPageNavMouseOut()
	{
		var btn=event.srcElement;
		if (btn.src.indexOf("Active")==-1)
			btn.className = DisabledButton;
		else
			btn.className = NormalButtonStyle;
			
	}
