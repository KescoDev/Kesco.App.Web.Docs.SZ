<%@ Page language="c#" Codebehind="SZBudgetPosition.aspx.cs" AutoEventWireup="True" Inherits="SZ.SZBudgetPosition" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Позиция статьи бюджета</title>
	</HEAD>
	<body><br>
		<table cellSpacing="0" cellPadding="0" width="100%" border="0">
			<tr>
				<td noWrap width="1%">Сумма:</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td width="1%">
								<cc1:number id="Sum" runat="server" Width="100px" RefreshRequired="False"></cc1:number>
							</td>
							<td width="1%">&nbsp;</td>
							<td width=1%><nobr>Статья бюджета:</nobr></td>
							<td>
								<cc1:budgetline id="BLine" runat="server" Width="300px" RefreshRequired="False"></cc1:budgetline>
							</td>
						</tr>
					</table>
				</td>
			</tr>
			<TR>
			<TR>
				<td align="center" colSpan="2">
					<hr SIZE="1">
				</td></TR>
			<tr>
				<td colSpan="2">
					<input id="btAccept" style="BACKGROUND: url(/Styles/ok.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Accept');" type="button" value="Подтверждаю">
					<input id="btDelete" style="BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Delete');" type="button" value=" На удаление">
					<input id="btCancel" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) window.close();" type="button" value="  Закрыть">
				</td></tr></table>
		<%RenderClientCode(Response.Output);%>
		<script language="javascript">
<!--
window.returnValue=false;

//-->
		</script>



	</body>
</HTML>
