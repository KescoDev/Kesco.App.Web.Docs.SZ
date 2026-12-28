<%@ Page language="c#" Codebehind="sz5.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.sz5" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="cc2" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="SZ" %>

<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
        <script type="text/javascript">
        function getLenNaznachenie(objNazn)
        {                    
            var dNazn = document.getElementById("divNazn");
            if (objNazn != null && dNazn != null) {
                var maxL=<%=BC_NAZNACHENIE_LENGTH %>;
                var l = objNazn.value.length;
                if (l == 0) {
                    dNazn.innerHTML=""; 
                    return;
                }
                dNazn.innerHTML = "<font style='color:"  + ((l > maxL) ? "red" : "dimgray") + "'><%=BC_NAZNACHENIE_LENGTH_DIV%>: " + l + "</font>";
            }
        }
        </script>
	</HEAD>

	<body>
		<%RenderSriptBlock(Response.Output);%>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
		<br>
        
        
		<table cellspacing="0" cellpadding="<%=IsPrintVersion?2:0%>" style="WIDTH:100%;BORDER-COLLAPSE:collapse" border="0">
			<tr>
				<td class="blb btb brb bbg bLine spc" colspan="2" width="242"><%RenderLabelText(Response.Output, "label", "DateOfPayment");%></td>
				<td class="btb brb bbg bLine spc" width="100%" colspan="2">
					<cc1:Date id="DataPlatezha" runat="server" Width="100%"></cc1:Date>
				</td>
			</tr>

			<tr>
				<td class="blb brb bbg spc" colspan="2" width="242"><%RenderLabelText(Response.Output, "label", "ThePayer");%></td>
				<td class="brb bbg vif spc" colspan="2">
					<cc1:Person id="Platelschik" runat="server" Width="100%"></cc1:Person>
				</td>
			</tr>
			<tr>
				<td class="blb brg bbg spc" 
                
                <%if ((sz._PoluchatelOKATO.Length > 0 && sz._PoluchatelOKTMO.Length > 0) || (DateTime.Now.Year == YEAR_OKTMO || (sz._Date.Length > 0 && sz.Date.Year == YEAR_OKTMO) )) {%> 
                    rowspan="5" 
                 <% } else {%> 
                    rowspan="4"
                 <% }%> 
                
                
                valign="middle"><%RenderLabelText(Response.Output, "label", "TheAddressee");%></td>
				<td class="brb bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "TheAddresseeName");%></td>
				<td class="brb bbg vif spc" colspan="2">
					<div id="PoluchatelNameArea">
						<%RenderPoluchatelRS(Response.Output);%>
					</div>
				</td>
			</tr>
			<tr>
				<td class="brb bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "TheAddresseeINN");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc2:PersonInn id="PoluchatelINN" CLID="29" runat="server" Width="100%"></cc2:PersonInn>
				</td>
			</tr>
			<tr>
				<td class="brb bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "TheAddresseeKPP");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc1:Label id="PoluchatelKPP" runat="server"></cc1:Label>
				</td>
			</tr>

             <%if (sz._PoluchatelOKATO.Length > 0 || (sz._Date.Length > 0 && sz.Date.Year <= YEAR_OKTMO) || (sz._Date.Length == 0 && DateTime.Now.Year <= YEAR_OKTMO))
              {%>
			<tr>
				<td class="brb bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "TheAddresseeOKATO");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc1:String id="PoluchatelOKATO" runat="server" Width="100%"></cc1:String>
				</td>
			</tr>
            <%} %>

             <%if (sz._PoluchatelOKTMO.Length > 0 || (sz._Date.Length > 0 && sz.Date.Year >= YEAR_OKTMO) || (sz._Date.Length == 0 && DateTime.Now.Year >= YEAR_OKTMO))
              {%>
            <tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeOKTMO");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<cc1:String id="PoluchatelOKTMO" runat="server" Width="100%" MaxLength=11></cc1:String>
				</td>
			</tr>
            <% } %>


			<tr>
				<td class="blb btb brb bbg bLine spc" rowspan="4" valign="middle"><%RenderLabelText(Response.Output, "label", "EssentialElements");%></td>
				<td class="brb bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "EssentialElementsRS");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc1:Sklad id="PoluchatelRS" CLID="31" runat="server" Width="100%"></cc1:Sklad>
				</td>
			</tr>
			<tr>
				<td class="brb bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "EssentialElementsBankName");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc1:Label id="PoluchatelBankFilial" runat="server" Width="100%"></cc1:Label>
					<cc1:Person id="PoluchatelBankName" CLID="30" runat="server" Width="100%"></cc1:Person>
				</td>
			</tr>
			<tr>
				<td class="brb bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "EssentialElementsKS");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc2:PersonKs id="PoluchatelBankKS" CLID="30" runat="server" Width="100%"></cc2:PersonKs>
				</td>
			</tr>
			<tr>
				<td class="brg bbg spc" width="103"><%RenderLabelText(Response.Output, "label", "EssentialElementsBIK");%></td>
				<td class="brb bbb spc" colspan="2">
					<cc2:PersonBik id="PoluchatelBankBIK" CLID="30" runat="server" Width="100%"></cc2:PersonBik>
				</td>
			</tr>
            
            <tr>
				<td class="blb btb brb bbg bLine spc" colspan="2" nowrap width="242">
					<table cellpadding="0" cellspacing="0" width="100%"><tr><td><%RenderLabelText(Response.Output, "label", "PaymentPeriod");%></td><td align="right">

								<%if(!IsPrintVersion&&DocEditable){%>
								<IMG src="/styles/information.gif" alt=<%=FieldHelp%> onclick=<%=FieldHelpClick%>>
								<%}%></td></tr>
					</table>

				</td>
				<td class="blb brb bbg spc" colspan="2">

					<cc1:NalogPeriod id="Period" runat="server" Width="100%"></cc1:NalogPeriod></td>
			</tr>
			<tr> 
				<td class="brb blb bbg spc" align="center"><%RenderLabelText(Response.Output, "label", "TAX");%></td>
				<td class="brg bbg spc" align="center"><%RenderLabelText(Response.Output, "label", "Sum");%></td>
				<td class="brg bbg spc" align="center" width="50%"><%RenderLabelText(Response.Output, "label", "Sum");%></td>
				<td class="brb bbg spc" align="center" width="50%"><%RenderLabelText(Response.Output, "label", "RegNumber");%></td>
			</tr>
            <tr style="display:<%=fieldsStateModel.Summa2Visible ? "" : "none"%>">
				<td id="tdLabelSumma2" class="brb blb bbg spc" nowrap><%=fieldsStateModel.Summa2Name%></td>
				<td class="brg bbg spc" align="right"><cc1:Number id="Summa2" runat="server" MinScale="2" Width="100%"></cc1:Number></td>
				<td class="brg bbg spc" nowrap><cc1:Label id="KBK2" RefreshRequired="True" runat="server" Width="100%"></cc1:Label></td>
				<td class="brb bbg spc"><cc1:String id="RegNum2" runat="server" Width="100%"></cc1:String></td>
			</tr>
            <tr id="trSumma1" style="display:<%=fieldsStateModel.Summa1Visible ? "" : "none"%>">
				<td id="tdLabelSumma1" class="brb blb bbg spc" nowrap><%=fieldsStateModel.Summa1Name%></td>
				<td class="brg bbg spc" align="right"><cc1:Number id="Summa1" runat="server" MinScale="2" Width="100%"></cc1:Number></td>
				<td class="brg bbg spc" nowrap><cc1:Label id="KBK1" RefreshRequired="True" runat="server" Width="100%"></cc1:Label></td>
				<td class="brb bbg spc"><cc1:String id="RegNum1" runat="server" Width="100%"></cc1:String></td>
			</tr>
            <tr id="trSumma7" style="display:<%=fieldsStateModel.Summa7Visible ? "" : "none"%>">
				<td id="tdLabelSumma7" class="brb blb bbg spc" nowrap><%=fieldsStateModel.Summa7Name%></td>
				<td class="brg bbg spc" align="right"><cc1:Number id="Summa7" runat="server" MinScale="2" Width="100%"></cc1:Number></td>
				<td class="brg bbg spc" nowrap><cc1:Label id="KBK7" RefreshRequired="True" runat="server" Width="100%"></cc1:Label></td>
				<td class="brg bbg spc"><cc1:String id="RegNum7" runat="server" Width="100%"></cc1:String></td>
			</tr>

			<tr id="trSumma3" style="display:<%=fieldsStateModel.Summa3Visible ? "" : "none"%>">
				<td class="brb blb bbg spc" nowrap><%RenderLabelText(Response.Output, "label", "PFstore");%></td>
				<td class="brg bbg spc" align="right"><cc1:Number id="Summa3" runat="server" MinScale="2" Width="100%"></cc1:Number></td>
				<td class="brg bbg spc" nowrap><cc1:Label id="KBK3" runat="server" Width="100%"></cc1:Label></td>
				<td class="brb bbg spc"><cc1:String id="RegNum3" runat="server" Width="100%"></cc1:String></td>
			</tr>

			<tr id="trSumma5" style="display:<%=fieldsStateModel.Summa5Visible ? "" : "none"%>">
				<td class="brb blb bbg spc" nowrap><%RenderLabelText(Response.Output, "label", "TFOMS");%></td>
				<td class="brg bbg spc" align="right"><cc1:Number id="Summa5" runat="server" MinScale="2" Width="100%"></cc1:Number></td>
				<td class="brg bbg spc" nowrap><cc1:Label id="KBK5" runat="server" Width="100%"></cc1:Label></td>
				<td class="brb bbg spc"><cc1:String id="RegNum5" runat="server" Width="100%"></cc1:String></td>
			</tr>
			<tr style="display:<%=fieldsStateModel.Summa6Visible ? "" : "none"%>">
				<td id="tdLabelSumma6" class="brb blb bbg spc" nowrap><%=fieldsStateModel.Summa6Name%></td>
				<td class="brg bbg spc" align="right"><cc1:Number id="Summa6" runat="server" MinScale="2" Width="100%"></cc1:Number></td>
				<td class="brg bbg spc" nowrap><cc1:Label id="KBK6" RefreshRequired="True" runat="server" Width="100%"></cc1:Label></td>
				<td class="brb bbg spc"><cc1:String id="RegNum6" runat="server" Width="100%"></cc1:String></td>
			</tr>
            
           
           
            <tr id="trSumma4" style="display:<%=fieldsStateModel.Summa4Visible ? "" : "none"%>">
                
				<td id="tdLabelSumma4" class="brb blb bbg spc" nowrap><%=fieldsStateModel.Summa4Name%></td>
				<td class="brg bbg spc" align="right"><cc1:Number id="Summa4" runat="server" MinScale="2" Width="100%"></cc1:Number></td>
				<td class="brg bbg spc" nowrap><cc1:Label id="KBK4" RefreshRequired="True" runat="server" Width="100%"></cc1:Label></td>
				<td class="brb bbg spc"><cc1:String id="RegNum4" runat="server" Width="100%"></cc1:String></td>
			</tr>



			<tr <%RenderDistribSummStyle(Response.Output);%> >
				<td class="blb bbg brb spc" colspan="2" width="242" MinScale="2"><%RenderLabelText(Response.Output, "label", "SumToIncome");%></td>
				<td class="blb bbg brb vif spc" colspan="2">
					<cc1:Number id="Summa8" runat="server" Width="100" MinScale="2"></cc1:Number>
				</td>
			</tr>

			<tr>
				<td class="blb bbg brb spc" colspan="2" width="242" MinScale="2"><%RenderLabelText(Response.Output, "label", "DistributionSum");%></td>
				<td class="blb bbg brb vif spc" colspan="2">
						<cc1:Number id="Summa" runat="server" Width="100" MinScale="2"></cc1:Number>
						<div id=wrongPayedSumm><%RenderUnpayedSumm(Response.Output);%></div>
				</td>
			</tr>
			<tr>
				<td class="brb btb blb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "PayerStatus");%></td>
				<td class="brb blb bbg vif spc" colspan="2">
					<cc1:List id="PayerStatus" runat="server" width="350px"></cc1:List>
				</td>
			</tr>

			
			<tr valign="top" <%if(IsPrintVersion || !DocEditable){%>style='height:60px;'<%}%>>
				<td class="blb bbg brb spc" colspan="2" nowrap width="242" valign="top"><%RenderLabelText(Response.Output, "label", "PurposePayment");%></td>
				<td class="blb bbg brb spc" colspan="2" height="40" valign="top">
					<div <%if(IsPrintVersion || !DocEditable){%>style='display:none'<%}%>>	
						<cc1:String id="NaznacheniePlatezha" runat="server" Width="100%" Height="60px" MultiLine="true" IsCheckCount="True" OnV3EV_Changed="NaznacheniePlatezhaChanged"></cc1:String>
                        <div id="divNazn"></div>
					</div>
					<%RenderNaznacheniePlatezha(Response.Output);%>
				</td>
			</tr>
		</table>
		<br>
        <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>
        <cc1:Number id="oldTaxDate" Visible="False" runat="server" MinScale="2" Width="100%"></cc1:Number>
		<%RenderMenu(Response.Output);%>
		<%RenderMessages(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
		<%RenderButtons(Response.Output);%>
		<%RenderPP(Response.Output);%>
	</body>
</HTML>
