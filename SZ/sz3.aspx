<%@ Page language="c#" Codebehind="sz3.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.sz3" %>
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
		<%RenderNtfKurator(Response.Output);%>
        <%RenderNtfDocumentDate(Response.Output);%>
<table style="WIDTH: 100%; BORDER-COLLAPSE: collapse" cellSpacing=0 cellPadding="<%=IsPrintVersion?2:0%>" border=0>
	<tr>
		<td class="blb btb brb bbg spc"  colSpan=2><%RenderLabelText(Response.Output, "label", "PaymentDate");%></td>
		<td class="btb brb bbg spc" width="100%" colSpan=2>
			<cc1:date id=DataPlatezha runat="server" Width="100%"></cc1:date>
		</td>
	</tr>
	
	<tr>
		<td class="blb brb bbg spc" colSpan=2><%RenderLabelText(Response.Output, "label", "Sum");%></td>
		<td class="brb bbg vif spc" width="100%" colSpan=2>
			<table cellSpacing=0 cellPadding=0 border=0 class="v3ctrl" style="margin-bottom:4px">
				<tr>
					<td><cc1:number id=Summa runat="server" minScale="2" maxScale="2" Width="120"></cc1:number></td>
					<td style="padding-left:8px;"><cc1:list id=Valyuta runat="server" Width="180"></cc1:list></td>
				</tr>
			</table>
			<div id='OsnovaniyaSumCheckRes'>
				<nobr>
					<%RenderOsnovaniyaSumCheckRes(Response.Output);%>
				</nobr>
			</div>
			<div id=wrongPayedSumm><%RenderUnpayedSumm(Response.Output);%></div>
		</td>
	</tr>
	
	<tr>
		<td class="blb brb bbg bLine spc" colSpan=2><%RenderLabelText(Response.Output, "label", "CurrencyOfPayment");%></td>
		<td class="brb bbg bLine spc" width="100%" colSpan=2>
			<cc1:list id=ValyutaPlatezha runat="server" Width="180"></cc1:list>
		</td>
	</tr>
	
	<tr>
		<td class="blb brb bbg spc" colSpan=2><%RenderLabelText(Response.Output, "label", "ThePayer");%></td>
		<td class="bbg brb vif spc" vAlign="top" colSpan=2>
			<cc1:Person id=Platelschik runat="server" CLID="28" Width="100%"></cc1:Person>
			</td>
	</tr>
	<%if (sz._PlatelschikFor.Length > 0 || DocEditable){%>
			<tr>
				<td class="blb brb bbg spc" colspan="2" align = "right" valign="top">плательщик за<br><font color="gray">ordering customer for</font>:</td>
				<td class="brb bbg vif spc" colspan="2">
					<table cellspacing="0" cellpadding="0" width="100%">
						<tr>
							<%if (DocEditable){%>
							<td style="PADDING-LEFT:0px;">							
								<cc1:flag id="PlatelschikForFlag" runat="server"></cc1:flag>
							</td><%}%>
							<td valign="top" width="100%" style="PADDING-LEFT:0px;"> 							
								<cc1:Person id="PlatelschikFor" runat="server" CLID="28" Width="100%"></cc1:Person>
							</td>
						</tr>
					</table>
				</td>				
			</tr>
			<%}%>

	<tr>
		<td class="blb bbg brg spc" vAlign="middle" rowSpan="3"><%RenderLabelText(Response.Output, "label", "Beneficiary");%>
		</td>
		<td class="bbg brb spc" vAlign=top><%RenderLabelText(Response.Output, "label", "BeneficiaryName");%></td>
		<td class="bbg brb vif spc" vAlign="top" colSpan=2>
			<div id="PoluchatelNameArea">
				<%RenderPoluchatelRS(Response.Output);%>
			</div>
		</td>
	</tr>
	
	<tr>
		<td class="bbg brb spc" vAlign=top><%RenderLabelText(Response.Output, "label", "BeneficiaryAddress");%></td>
		<td class="bbg brb spc" vAlign=top colSpan=2><cc1:label id=PoluchatelAddress runat="server"></cc1:label></td>
	</tr>
	
	<tr>
		<td class="bbg brb spc" vAlign=top><%RenderLabelText(Response.Output, "label", "BeneficiaryIBAN");%></td>
		<td class="bbg brb spc" colSpan=2><cc1:sklad id=PoluchatelRS CLID="31" PopupMaxRecords="30"  runat="server" Width="100%"></cc1:sklad></td>
	</tr>
	<%if (sz._PoluchatelFor.Length > 0 || DocEditable){%>
			<tr>
				<td class="blb brb bbg spc" colspan="2" align = "right" valign="top">получатель за<br><font color="gray">beneficiary for</font>:</td>
				<td class="brb bbg vif spc" colspan="2">
					<table cellspacing="0" cellpadding="0" width="100%">
						<tr>
							<%if (DocEditable){%>
							<td style="PADDING-LEFT:0px;">							
								<cc1:flag id="PoluchatelForFlag" runat="server"></cc1:flag>
							</td><%}%>
							<td valign="top" width="100%" style="PADDING-LEFT:0px;">							
								<cc1:Person id="PoluchatelFor" runat="server" CLID="28" Width="100%"></cc1:Person>
							</td>
						</tr>
					</table>
				</td>				
			</tr>
			<%}%>
	<tr>
		<td class="blb brg bbg bLine spc" vAlign="middle" rowSpan="3"><%RenderLabelText(Response.Output, "label", "BeneficiaryDetails");%></td>
		<td class="brb bbg spc" vAlign=top><%RenderLabelText(Response.Output, "label", "BeneficiaryDetailsBankName");%></td>
		<td class="brb bbg spc" vAlign=top colSpan=2>
			<cc1:Label id="PoluchatelBankFilial" runat="server" Width="100%"></cc1:Label>
			<cc1:Person id=PoluchatelBankName CLID="30" runat="server" Width="100%"></cc1:Person>
		</td>
	</tr>
	
	<tr>
		<td class="brb bbg spc" vAlign=top><%RenderLabelText(Response.Output, "label", "BeneficiaryDetailsBankAddress");%></td>
		<td class="brb bbg spc" vAlign=top colSpan=2><cc1:label id=PoluchatelBankAddress runat="server"></cc1:label></td>
	</tr>
	
	<tr>
		<td class="brb bbg bLine spc"><%RenderLabelText(Response.Output, "label", "BeneficiaryDetailsBankSwift");%></td>
		<td class="brb bbg bLine spc" vAlign=top CLID="30" colSpan=2>
			<cc2:PersonSwift id=PoluchatelBankSWIFT runat="server" Width="100%"></cc2:PersonSwift>
		</td>
	</tr>
	
	<tr>
		<td class="blb bbg brg bLine spc" vAlign="middle" rowSpan="4"><%RenderLabelText(Response.Output, "label", "IntermediaryBankDetails");%></td>
		<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "BeneficiaryBankAссount");%></td>
		<td class="brb bbg spc" vAlign=top colSpan=2>
			<cc1:sklad id=PoluchatelBankRS runat="server" CLID="31" PopupMaxRecords="30"  Width="100%"></cc1:sklad>
		</td>
	</tr>
	
	<tr>
		<td class="brb bbg spc" vAlign=top><%RenderLabelText(Response.Output, "label", "IntermediaryBank");%></td>
		<td class="brb bbg spc" vAlign=top colSpan=2>
			<cc1:Label id="KorBankFilial" runat="server" Width="100%"></cc1:Label>
			<cc1:Person id=KorBankName runat="server" CLID="30" Width="100%"></cc1:Person>
		</td>
	</tr>
	
	<tr>
		<td class="brb bbg spc" vAlign=top><nobr><%RenderLabelText(Response.Output, "label", "IntermediaryBankAddress");%></td>
		<td class="brb bbg spc" vAlign=top colSpan=2>
			<cc1:label id=KorBankAddress runat="server"></cc1:label>
		</td>
	</tr>
	
	<tr>
		<td class="brb bbg bLine spc"><%RenderLabelText(Response.Output, "label", "IntermediaryBankSwift");%></td>
		<td class="brb bbg bLine spc" vAlign=top colSpan=2>
			<cc2:PersonSwift id=KorBankSWIFT runat="server" CLID="30" Width="100%"></cc2:PersonSwift>
		</td>
	</tr>
	
	<tr>
		<td class="blb bbg brb spc" colSpan="2"><%RenderLabelText(Response.Output, "label", "Contract");%></td>
		<td class="bbg brb spc" colSpan=2>
			<cc1:doc id=Dogovor runat="server" Width="100%"></cc1:doc>
		</td>
	</tr>
	
	<tr> 
		<td class="blb bbg brb spc" colSpan="2"><%RenderLabelText(Response.Output, "label", "DocumentBasis");%></td>
		<td class="bbg brb spc" vAlign=top colSpan=2>
			<span id="DokumentyOsnovaniya"><%RenderDokumentyOsnovaniya(Response.Output);%></span>
			<cc1:DocWithEmptySF id=NewDokumentOsnovanie runat="server" Width="100%"></cc1:DocWithEmptySF>
		</td>
	</tr>

    <tr id="OrderCodeContainer">
        <td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "OrderCode");%></td>
        <td class="brb bbg spc" colspan="2">
            <% if ((this.IsInDocView || sz.Signed) && _OrderCode.Value.Length > 0) { 
                    RenderOrder(Response.Output);
                    }
                    else
                    {%>
            <cc1:Errors id="OrderCode" Width="252px" runat="server"></cc1:Errors>
                    <%} %>
            
        </td>
    </tr>

	<tr>
		<td class="blb bbg brb spc" colSpan=2><%RenderLabelText(Response.Output, "label", "Passport");%></td>
		<td class="bbg brb spc" colSpan=2>
			<cc1:doc id=PasportSdelki runat="server" Width="100%"></cc1:doc>
		</td>
	</tr>
	<tr id="budgetstavka" <%if(IsPrintVersion && _sz.BudgetPositions.Count > 1){%>style='display:none;'<%}%>>
				<td class="blb brb spc" colspan="2" valign="top" nowrap>Статья бюджета</td>
				<td class="brb spc" align="left" Width="30px" >
					<table cellSpacing="0" cellPadding="0" border="0" width="100%">
					<tr>
						<td align="left" style="PADDING-RIGHT: 3px; PADDING-TOP: 3px">
							<a <%if(IsPrintVersion || !DocEditable){%>style='display:none'<%}%> href="#" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditBudgetPosition','');}" onclick="doSrvCmd('EditBudgetPosition','');"><img src="/styles/new.gif" border=0></a>
						</td>
						<td align="left" nowrap>
							<cc1:BudgetLine id="Budget" runat="server" Width="250px" RefreshRequired="False"></cc1:BudgetLine>
						</td>
					</tr>
					</table>
				</td>
			</tr>
	<tr id="budgetdetail" <%if(IsPrintVersion && _sz.BudgetPositions.Count == 0){%>style='display:none;'<%}%>>
				<td class="blb brb bbg spc" colspan="2" valign="top" nowrap><%RenderLabelText(Response.Output, "label", "BudgetDetails");%></td>
				<td style="padding-bottom:3px;padding-top:3px;margin:0px;" class="brb bbg spc" colspan="2">
					<table cellSpacing="0" cellPadding="0" border="0" width="100%">
						<tr>
							<td style="padding:0px;">
								<div id="RenderBudgetPositions">
									<%RenderBudgetPositions(Response.Output);%>
								</div>
							</td>
						</tr>
					</table>
					<div id='BudgetTotalCheck'>
						<nobr>
							<%RenderBudgetTotalCheck(Response.Output);%>
						</nobr>
					</div>
				</td>
			</tr>
	<tr id="budgetdetail_fake">
		<td class="blb brb bbg spc" colspan="2" valign="top" nowrap></td>
		<td style="padding:0px;margin:0px;" class="brb bbg spc" colspan="2" >
		</td>
	</tr>
	<tr valign="top" <%if(IsPrintVersion || !DocEditable){%>style='height:60px;'<%}%>>
		<td class="blb bbg brb spc" vAlign="top" noWrap colSpan="2"><%RenderLabelText(Response.Output, "label", "PaymentPurpose");%><%RenderCalculateNaznacheniePlatezhaButton(Response.Output);%></td>
		<td class="bbg brb spc" colSpan=2>
			<div <%if(IsPrintVersion || !DocEditable){%>style='display:none'<%}%>>	
				<cc1:string id="NaznacheniePlatezha" runat="server" Width="100%" MultiLine="true" Height="60px" IsCheckCount="True" OnV3EV_Changed="NaznacheniePlatezhaChanged"></cc1:string>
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
<%RenderSwifts(Response.Output);%>
	</body>
</HTML>
