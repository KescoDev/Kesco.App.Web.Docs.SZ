<%@ Register TagPrefix="cc2" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="SZ" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>

<%@ Page Language="c#" CodeBehind="sz4.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.sz4" %>

<html>
<head>
	<title><%RenderTitle(Response.Output);%></title>
	<script type="text/javascript">
		function getLenNaznachenie(objNazn) {
			var dNazn = document.getElementById("divNazn");
			if (objNazn != null && dNazn != null) {
				var maxL =<%=BC_NAZNACHENIE_LENGTH %>;
				var l = objNazn.value.length;
				if (l == 0) {
					dNazn.innerHTML = "";
					return;
				}
				dNazn.innerHTML = "<font style='color:" + ((l > maxL) ? "red" : "dimgray") + "'><%=BC_NAZNACHENIE_LENGTH_DIV%>: " + l + "</font>";
			}
		}
	</script>
</head>
<body>
	<%RenderSriptBlock(Response.Output);%>
	<%RenderSigns(Response.Output);%>
	<%RenderHeader(Response.Output);%>
	<br>

	<table cellspacing="0" cellpadding="<%=IsPrintVersion?2:0%>" style="width: 100%; border-collapse: collapse" border="0">
		<tr>
			<td class="brb btb blb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "DateOfPayment");%></td>
			<td class="btb brb bbg spc" width="100%" colspan="2">
				<cc1:Date ID="DataPlatezha" runat="server" Width="100%"></cc1:Date></td>
		</tr>
		<%if (!IsStpState || IsStpState && sz.New)
			{%>
		<tr>
			<td class="brb btb blb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "TypeTax");%></td>
			<td class="brb blb bbg vif spc" colspan="2">
				<cc1:List ID="VidNaloga" runat="server" Width="140px"></cc1:List>
			</td>
		</tr>
		<%} %>
		<tr>
			<td class="brb btb blb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "Sum");%></td>
			<td class="brb blb bbg vif spc" colspan="2">
				<table cellspacing="0" cellpadding="0" border="0" class="v3ctrl" style="margin-bottom: 4px">
					<tr>
						<td>
							<cc1:Number ID="Summa" runat="server" Width="140px" MinScale="2"></cc1:Number></td>
					</tr>
				</table>
				<div id="wrongPayedSumm"><%RenderUnpayedSumm(Response.Output);%></div>
			</td>
		</tr>

		<tr>
			<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "ThePayer");%></td>
			<td class="brb bbg vif spc" colspan="2">
				<cc1:Person ID="Platelschik" runat="server" CLID="28" Width="100%"></cc1:Person>
			</td>
		</tr>

		<tr>
			<td class="blb brg bbg spc"
				<% if (IsStpState && !sz.New)
				{%>
				rowspan="3"
				<%} %>
				<%else if ((sz._PoluchatelOKATO.Length > 0 && sz._PoluchatelOKTMO.Length > 0) || (DateTime.Now.Year == YEAR_OKTMO || (sz._Date.Length > 0 && sz.Date.Year == YEAR_OKTMO)))
				{%>
				rowspan="5"
				<% }
				else
				{%>
				rowspan="4"
				<% }%>
				valign="middle"><%RenderLabelText(Response.Output, "label", "TheAddressee");%></td>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeName");%></td>
			<td class="brb bbg vif spc" colspan="2">
				<div id="PoluchatelNameArea">
					<%RenderPoluchatelRS(Response.Output);%>
				</div>
			</td>
		</tr>
		<tr>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeINN");%></td>
			<td class="brb bbg spc" colspan="2">
				<cc2:PersonInn ID="PoluchatelINN" CLID="29" runat="server" Width="100%"></cc2:PersonInn>
			</td>
		</tr>
		<tr>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeKPP");%></td>
			<td class="brb bbg spc" colspan="2" valign="top">
				<cc1:Label ID="PoluchatelKPP" runat="server" Width="100%"></cc1:Label>
			</td>
		</tr>
		<%if (sz._PoluchatelOKATO.Length > 0 || ((sz._Date.Length > 0 && sz.Date.Year <= YEAR_OKTMO) || (sz._Date.Length == 0 && DateTime.Now.Year <= YEAR_OKTMO)) && (!IsStpState || IsStpState && sz.New))
			{%>
		<tr>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeOKATO");%></td>
			<td class="brb bbg spc" colspan="2" valign="top">
				<cc1:String ID="PoluchatelOKATO" runat="server" Width="100%"></cc1:String>
			</td>
		</tr>
		<%} %>

		<%if (sz._PoluchatelOKTMO.Length > 0 || ((sz._Date.Length > 0 && sz.Date.Year >= YEAR_OKTMO) || (sz._Date.Length == 0 && DateTime.Now.Year >= YEAR_OKTMO)) && (!IsStpState || IsStpState && sz.New))
			{%>
		<tr>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeOKTMO");%></td>
			<td class="brb bbg spc" colspan="2" valign="top">
				<cc1:String ID="PoluchatelOKTMO" runat="server" Width="100%" MaxLength="11"></cc1:String>
			</td>
		</tr>
		<% } %>

		<tr>
			<td class="blb brg bbg bLine spc" rowspan="4" valign="middle"><%RenderLabelText(Response.Output, "label", "EssentialElements");%></td>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsRS");%></td>
			<td class="brb bbg spc" colspan="2" valign="top">
				<cc1:Sklad ID="PoluchatelRS" CLID="31" runat="server" Width="100%"></cc1:Sklad>
			</td>
		</tr>
		<tr>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsBankName");%></td>
			<td class="brb bbg spc" colspan="2" valign="top">
				<cc1:Label ID="PoluchatelBankFilial" runat="server" Width="100%"></cc1:Label>
				<cc1:Person ID="PoluchatelBankName" CLID="30" runat="server" Width="100%"></cc1:Person>
			</td>
		</tr>
		<tr>
			<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsKS");%></td>
			<td class="brb bbg spc" colspan="2" valign="top">
				<cc2:PersonKs ID="PoluchatelBankKS" CLID="30" runat="server" Width="100%"></cc2:PersonKs>
			</td>
		</tr>
		<tr>
			<td class="brb bbg bLine spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsBIK");%></td>
			<td class="brb bbg bLine spc" colspan="2">
				<cc2:PersonBik ID="PoluchatelBankBIK" CLID="30" runat="server" Width="100%"></cc2:PersonBik>
			</td>
		</tr>


		<tr>
			<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "KBK");%></td>
			<td class="brb bbg spc" colspan="2">
				<cc1:String ID="KBK" runat="server" Width="100%"></cc1:String>
			</td>
		</tr>
		<tr>
			<td class="brb btb blb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "PayerStatus");%></td>
			<td class="brb blb bbg vif spc" colspan="2">
				<cc1:List ID="PayerStatus" runat="server" Width="350px"></cc1:List>
			</td>
		</tr>

		<tr>
			<td class="blb brb bbg spc" colspan="2">

				<table cellpadding="0" cellspacing="0" width="100%">
					<tr>
						<td><%RenderLabelText(Response.Output, "label", "PeriodOfPaymentTax");%></td>
						<td align="right">

							<%if (!IsPrintVersion && DocEditable)
								{%>
							<img src="/styles/information.gif" alt="<%=FieldHelp%>" onclick="<%=FieldHelpClick%>">
							<%}%></td>
					</tr>
				</table>

			</td>
			<td class="brb bbg spc" colspan="2" valign="top">

				<cc1:NalogPeriod ID="Period" runat="server" Width="100%"></cc1:NalogPeriod>
			</td>
		</tr>

		<tr valign="top" <%if (IsPrintVersion || !DocEditable)
			{%>style='height:60px;'
			<%}%>>
			<td class="blb brb bbg spc" colspan="2" nowrap valign="top"><%RenderLabelText(Response.Output, "label", "PurposeOfPayment");%></td>
			<td class="brb bbg spc" colspan="2">
				<div <%if (IsPrintVersion || !DocEditable)
					{%>style='display:none'
					<%}%>>
					<cc1:String ID="NaznacheniePlatezha" runat="server" Width="100%" Height="60px" MultiLine="true" IsCheckCount="True" OnV3EV_Changed="NaznacheniePlatezhaChanged"></cc1:String>
					<div id="divNazn"></div>
				</div>
				<%RenderNaznacheniePlatezha(Response.Output);%>
			</td>
		</tr>
	</table>
	<br>
	<%StartRenderVariablePart(Response.Output, 100, 0, 60);%>

	<%RenderMenu(Response.Output);%>
	<%RenderMessages(Response.Output);%>
	<%RenderClientCode(Response.Output);%>

	<%RenderButtons(Response.Output);%>
	<%RenderPP(Response.Output);%>
</body>
</html>
