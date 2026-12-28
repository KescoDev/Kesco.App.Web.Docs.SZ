<%@ Page language="c#" Codebehind="SzPosition.aspx.cs" AutoEventWireup="True" Inherits="SZ.SzPosition" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>

<HTML>
	<HEAD>
		<title><%RenderLabelText(Response.Output, "Header");%></title>
	</HEAD>
	<body><br>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr>
				<td noWrap width="98"><%RenderLabelText(Response.Output, "SumWithVAT");%></td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td width="100">
								<cc1:Number id="Sum" runat="server" Width="150px" RefreshRequired="False"></cc1:Number>
							</td>
							<td width="10">&nbsp;</td>
							<td><%RenderLabelText(Response.Output, "VAT");%></td>
							<td>
								<cc1:Select id="NDS" runat="server" Width="120px" RefreshRequired="False"></cc1:Select>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td></TR>
			<TR>
			<tr>
				<td width="98"><%RenderLabelText(Response.Output, "VATSum");%></td>
				<td width="100%">
					<div id="NDSSum"><%RenderNDSSum(Response.Output);%></div>
				</td>
			</tr>
			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td></TR>
			<tr>
				<td colSpan="2"><input id="btAccept" style="BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Accept');" type="button" value='Подтверждаю'>
					<input id="btDelete" style="BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Delete');" type="button" value=' На удаление'>
					<input id="btCancel" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) window.close();" type="button" value='  Закрыть'>
				</td></tr></table>
		<%RenderClientCode(Response.Output);%>
		<script language="javascript">
<!--
window.returnValue=false;

//-->
		</script>



	</body>
</HTML>
