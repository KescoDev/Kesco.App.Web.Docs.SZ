<%@ Page language="c#" Codebehind="szRec.aspx.cs" AutoEventWireup="True" Inherits="SZ.szRec" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="cc2" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="SZ" %>

<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
	</HEAD>
	<body>

		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<br>
		<table style="WIDTH: 100%; BORDER-COLLAPSE: collapse" cellSpacing=0 
cellPadding="<%=IsPrintVersion?2:0%>" border=0>
			<tr>
				<td class="blb btb brb bbg spc" vAlign="top" noWrap>Цель</td>
				<td class="brb btb bbg spc" width="85%"><cc1:string id="Purpose" Width="100%" runat="server"></cc1:string></td></tr>
			<tr>
				<td class="blb brb bbg spc" noWrap>Drive</td>
				<td class="brb bbg spc"><cc1:select id="Device" Width="100%"  runat="server"></cc1:select></td></tr>
			<tr>
				<td class="blb brb bbg spc" vAlign="top" noWrap><div style="MARGIN-BOTTOM:3px">Файлы:</div></td>
				<td class="brb bbg spc">
					<span id="sx" ondeactivate="frmXml.documentElement.setAttribute('xmlData',filesList.XmlData);">
						<OBJECT width="100%" id="filesList" classid="/styles/srv4js.dll#srv4js.FilesList" VIEWASTEXT>
							<PARAM NAME="XmlData" VALUE="<%=XmlData%>">
							<PARAM NAME="ReadOnly" VALUE="<%=sz.Signed%>">
						</OBJECT>
					</span>
				</td>
			</tr>

			<%RenderDocDescription(Response.Output, 1);%>
		</table>
		<input type="button"  runat="server" Visible="<%#sz.CanRecord()%>"
				style="BACKGROUND: buttonface url(/Styles/save.gif) no-repeat left center; height:25px" 
				onclick="if(document.activeElement==this)doSrvCmd('Record');"
				value="  Записать"><%RenderMenu(Response.Output);%>
		<%RenderMessages(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
<script language=javascript>
<!--
var x = filesList;
function releaseX(){
	sx.innerHTML='';
	if(x){
		x.DisposeIt();
		x=null;
	}
}
window.attachEvent('onbeforeunload', releaseX);
//-->
</script>

	</body>
</HTML>
