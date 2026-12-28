<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="SzZdPlan.aspx.cs" AutoEventWireup="True" Inherits="SZ.SzZdPlanPage" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
		 
		<style>
		 .BorderNone TD {border:none;}
		</style>		
		 
		 
	</HEAD>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<br>
		<table width="100%" <%if(!DocEditable||IsPrintVersion){%> class='grid8' style="BORDER-COLLAPSE:collapse;" <%}%>cellspacing=0 cellpadding=2>
			<tr>
				<td width="220"><%= sz.MonthShipField.Name%></td>
				<td><cc1:month id="MonthShip" runat="server" Width="150px"></cc1:month></td></tr>
			<tr>
				<td width="220" title="<%= sz.ProdavetsField._Description%>"><%= sz.ProdavetsField.Name%>:</td>
				<td><cc1:person id="Prodavets" runat="server" Width="100%" CLID="28"></cc1:person></td></tr>
			<tr>
				<td width="220" title="<%= sz.PokupatelField._Description%>"><%= sz.PokupatelField.Name%>:</td>
				<td><cc1:person id="Pokupatel" runat="server" Width="100%" CLID="28"></cc1:person></td></tr>
			<tr>
				<td width="220" title="<%= sz.DogovorField._Description%>" height=22><%= sz.DogovorField.Name%>:</td>
				<td><cc1:Doc id="Dogovor" runat="server" Width="100%"></cc1:Doc></td></tr>
			<tr>
				<td width="220" title="<%= sz.ResourceField._Description%>"><%= sz.ResourceField.Name%>:</td>
				<td><cc1:resource id="Resource" runat="server" Width="100%"></cc1:resource></td></tr>
			<tr>
				<td width="220" title="<%= sz.KolichestvoField._Description%>"><%= sz.KolichestvoField.Name%>:</td>
				<td style="padding:0px">
					<table cellpadding=0 cellspacing=0 class="BorderNone" style="BORDER: NONE;">
						<tr>
							<td width="100"><cc1:number id="Kolichestvo" runat="server" Width="100%"></cc1:number></td>
							<td width="150" align="right" title="<%= sz.UnitField._Description%>" ><%= sz.UnitField.Name%>:</td>
							<td width="100"><cc1:list id="Unit" runat="server" Width="100%"></cc1:list></td></tr></table></td></tr>
			<tr>
				<td rowspan=2 width="220" title="<%= sz.GPField._Description%>"><%= sz.GPField.Name%>:</td>
				<td><cc1:person id="GP" runat="server" Width="100%" CLID="28"></cc1:person></td></tr>
			<tr>
					<td><%= sz.GPRwIdField.Name%>:<cc1:label id="GPRwId" runat="server" Width="100%"></cc1:label>,
					<%= sz.GPOkpoField.Name%>:<cc1:label id="GPOkpo" runat="server" Width="100%"></cc1:label></td></tr>
			<tr>
				<td width="220" title="<%= sz.GPPostAddressField._Description%>"><%= sz.GPPostAddressField.Name%>:</td>
				<td><cc1:ConractAdv id="GPPostAddress" runat="server" Width="100%"></cc1:ConractAdv></td></tr>
			<tr>
				<td width="220" title="<%= sz.GPWeselField._Description%>"><%= sz.GPWeselField.Name%>:</td>
				<td><cc1:select id="GPWesel" runat="server" Width="100%"></cc1:select></td></tr>
			<tr>
				<td width="220" title="<%= sz.GPBorderWeselField._Description%>"><%= sz.GPBorderWeselField.Name%>:</td>
				<td><span id="GPBorderWeselData"><%RenderGPBorderWeselData(Response.Output);%></span>
					<cc1:select id="GPBorderWesel" runat="server" Width="100%"></cc1:select></td></tr>
			<tr>
				<td width="220"><%= sz.GPNoteField.Name%>:</td>
				<td><cc1:string id="GPNote" runat="server" width="100%" multiline="true"></cc1:string></td></tr>
			<tr>
				<td width="220" title="<%= sz.AgentRFField._Description%>"><%= sz.AgentRFField.Name%>:</td>
				<td><cc1:person id="AgentRF" runat="server" Width="100%" CLID="28"></cc1:person></td></tr>
			<tr>
				<td width="220"><%= sz.AgentOutBorderField.Name%>:</td>
				<td><cc1:string id="AgentOutBorder" runat="server" width="100%" multiline="true"></cc1:string></td></tr>
			<tr>
				<td width="220" title="<%= sz.CountryField._Description%>"><%= sz.CountryField.Name%>:</td>
				<td><cc1:area id="Country" runat="server" Width="100%"></cc1:area></td></tr>
			<tr>
				<td width="220"><%= sz.AdvNoteField.Name%>:</td>
				<td><cc1:string id="AdvNote" runat="server" width="100%" multiline="true"></cc1:string></td></tr>

			<%RenderDocDescription(Response.Output, 1);%>
		</table>

		<%RenderMessages(Response.Output);%>
		<%RenderMenu(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
	</body>
</HTML>
