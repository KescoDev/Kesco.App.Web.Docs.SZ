<%@ Page language="c#" Codebehind="SZTranfer.aspx.cs" AutoEventWireup="True" Inherits="SZ.SZTransfer" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
		</STYLE>
	</HEAD>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<table width="100%">
			<tr>
				<td width="130"><%RenderLabelText(Response.Output, "Number");%></td>
				<td width="100%">
					<table cellSpacing="0" cellPadding="0">
						<tr>
							<td><%RenderNumber(Response.Output);%></td>
							<td>&nbsp;<%RenderLabelText(Response.Output, "Date");%></td>
							<td><cc1:date id="Date" runat="server" Width="70px"></cc1:date></td></tr>
					</table></td></tr>

			<tr>
				<td nowrap width=130 title="<%= sz_prm.FirmField._Description%>"><%= sz_prm.FirmField.Name%></td>
				<td><cc1:person id="Firm" runat="server" Width="100%" CLID="28"></cc1:person></td></tr>
			<tr>
				<td nowrap width=130 title="<%= sz_prm.MonthField._Description%>"><%= sz_prm.MonthField.Name%></td>
				<td><cc1:Month id="Month" runat="server" Width="100%"></cc1:Month></td></tr>
			<tr>
				<td nowrap width=130 title="<%= sz_prm.GOSkladField._Description%>"><%= sz_prm.GOSkladField.Name%></td>
				<td><cc1:sklad id="GOSklad" runat="server" Width="100%"></cc1:sklad></td></tr>
			<tr>
				<td nowrap width=130 title="<%= sz_prm.GPSkladField._Description%>"><%= sz_prm.GPSkladField.Name%></td>
				<td><cc1:sklad id="GPSklad" runat="server" Width="100%"></cc1:sklad></td></tr>
			<tr>
				<td nowrap width=130 title="<%= sz_prm.DostavkaField._Description%>"><%= sz_prm.DostavkaField.Name%></td>
				<td><cc1:flag id="Dostavka" runat="server" Width="100%"></cc1:flag></td></tr>
			<tr>
				<td nowrap width=130 title="<%= sz_prm.ResourceField._Description%>"><%= sz_prm.ResourceField.Name%></td>
				<td><cc1:resource id="Resource" runat="server" Width="100%"></cc1:resource></td></tr>
			<tr>
				<td nowrap width=130 title="<%= sz_prm.KolichestvoField._Description%>"><%= sz_prm.KolichestvoField.Name%></td>
				<td><table cellSpacing="0" cellPadding="0"><tr>
							<td><cc1:number id="Kolichestvo" runat="server" Width="120"></cc1:number></td>
							<td nowrap title="<%= sz_prm.UnitField._Description%>">&nbsp;<%= sz_prm.UnitField.Name%></td>
							<td Width="100"><cc1:list id="Unit" runat="server" Width="100%"></cc1:list></td>
						</tr></table></td></tr>
			<tr>
				<td colspan="2"><%RenderLabelText(Response.Output, "description");%></td></tr>
			<tr>
				<td colspan="2" width="100%"><cc1:string id="Description" runat="server" width="100%" Height="60px" multiline="true"></cc1:string></td></tr>

		</table>


		<%RenderMessages(Response.Output);%>
		<%RenderMenu(Response.Output);%>
		<%RenderClientCode(Response.Output);%>



	</body>
</HTML>
