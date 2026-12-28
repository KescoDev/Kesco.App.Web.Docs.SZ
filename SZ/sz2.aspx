<%@ Page language="c#" Codebehind="sz2.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.sz2" %>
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
		<table style="WIDTH:100%;BORDER-COLLAPSE:collapse" cellspacing="0" cellpadding="<%=IsPrintVersion?2:0%>" border="0">
			<tr>
				<td class="blb btb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "DateOfPayment");%></td>
				<td class="btb brb bbg spc" width="100%" colspan="2">
					<cc1:Date id="DataPlatezha" runat="server" Width="100%"></cc1:Date>
				</td>
			</tr>
			<tr>
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "Sum");%></td>
				<td class="brb bbg vif spc" colspan="2" width="100%">

					<table cellpadding="0" cellspacing="0" border="0" class="v3ctrl" style="margin-bottom:4px">
						<tr>
							<td nowrap valign="top"><cc1:Number id="Summa" minScale="2" maxScale="2" runat="server" Width="120"></cc1:Number></td>
							<td nowrap valign="top" style="padding-left:8px;" align="left"><cc1:List id="Valyuta" runat="server" Width="180"></cc1:List></td>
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
			<tr id="ValyutaPlatezhaContainer" style="display:<%=ShowValutaPlatezha%>;">
				<td class="blb brb bbg bLine spc" colspan="2"><%RenderLabelText(Response.Output, "label", "CurrencyOfPayment");%></td>
				<td class="brb bbg bLine spc" width="100%" colspan="2">

					<table cellpadding="0" cellspacing="0" border="0" width="100%" class="v3ctrl">
						<tr>
							<td nowrap><cc1:List id="ConvertType" runat="server" Width="340"></cc1:List></td>
							<td id="ConvertDiv1"><%=ConvertDiv1%></td>
							<td nowrap><cc1:Number id="ConvertKurs" runat="server" Width="60" MinScale="0" MaxScale="2"></cc1:Number></td>
							<td id="ConvertDiv2"><%=ConvertDiv2%></td>
							<td title="выбор даты курса" id="EasyTypeSelectArea"><cc1:ShortDate id="KursFromDate" runat="server"></cc1:ShortDate></td>
							<td width="100%" align="right" nowrap><cc1:Label id="SummaRUR" runat="server" Width="60"></cc1:Label></td>
						</tr>
						<tr>
							<td>
							</td>
							<td colspan="5" align="left">
								<div id="Kurs2DataArea">
									<%RenderKurs2Data(Response.Output);%>
								</div>
							</td>
						</tr>
					</table>
				</td>
			</tr>

			<tr>
				<td class="brb blb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "ThePayer");%></td>
				<td class="brb bbg vif spc" colspan="2">
					<cc1:Person id="Platelschik" runat="server" CLID="28" Width="100%"></cc1:Person>
				</td>
			</tr>
			<%if (sz._PlatelschikFor.Length > 0 || DocEditable){%>
			<tr>
				<td class="blb brb bbg spc" colspan="2" align = "right" valign="top">плательщик за:</td>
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
				<td class="blb brg bbg spc" rowspan="4" valign="middle"><%RenderLabelText(Response.Output, "label", "TheAddressee");%></td>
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
					<cc2:PersonInn id="PoluchatelINN" CLID="29" runat="server" Width="100%"></cc2:PersonInn>
				</td>
			</tr>

			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeRS");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<cc1:Sklad id="PoluchatelRS" CLID="31" runat="server" PopupMaxRecords="30" Width="100%"></cc1:Sklad>
				</td>
			</tr>

			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeBankName");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<cc1:Label id="PoluchatelBankFilial" runat="server" Width="100%"></cc1:Label>
					<cc1:Person id="PoluchatelBankName" CLID="30" runat="server" Width="100%"></cc1:Person>
				</td>
			</tr>
			<%if (sz._PoluchatelFor.Length > 0 || DocEditable){%>
			<tr>
				<td class="blb brb bbg spc" colspan="2" align = "right" valign="top">получатель за:</td>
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
				<td class="blb brg bbg bLine spc" rowspan="5" valign="middle"><%RenderLabelText(Response.Output, "label", "BankEssentialElements");%></td>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "BankEssentialElementsRS");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<cc1:Sklad id="PoluchatelBankRS" CLID="31" runat="server" PopupMaxRecords="30" Width="100%"></cc1:Sklad>
				</td>
			</tr>
			
			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "BankEssentialElementsName");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<cc1:Label id="KorBankFilial" runat="server" Width="100%"></cc1:Label>
					<cc1:Person id="KorBankName" CLID="30" runat="server" Width="100%"></cc1:Person>
				</td>
			</tr>

			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "BankEssentialElementsINN");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<cc2:PersonInn id="KorBankINN" CLID="30" runat="server" Width="100%"></cc2:PersonInn>
				</td>
			</tr>

			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "BankEssentialElementsKS");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc2:PersonKs id="KorBankKS" CLID="30" runat="server" Width="100%"></cc2:PersonKs>
				</td>
			</tr>

			<tr>
				<td class="brb bbg bLine spc"><%RenderLabelText(Response.Output, "label", "BankEssentialElementsBIK");%></td>
				<td class="brb bbg bLine spc" colspan="2">
					<cc2:PersonBik id="KorBankBIK" CLID="30" runat="server" Width="100%"></cc2:PersonBik>
				</td>
			</tr>
			<tr>
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "Contract");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc1:Doc id="Dogovor" runat="server" Width="100%"></cc1:Doc>
				</td>
			</tr>

			<tr>
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "DocumentBasis");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<span id="DokumentyOsnovaniya"><%RenderDokumentyOsnovaniya(Response.Output);%></span>
					<cc1:DocWithEmptySF id="NewDokumentOsnovanie" runat="server" Width="100%"></cc1:DocWithEmptySF>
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
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "Passport");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc1:Doc id="PasportSdelki" runat="server" Width="100%"></cc1:Doc>
				</td>
			</tr>
			
			<tr id="ndsstavka" <%if(IsPrintVersion && _sz.Positions.Count > 1){%>style='display:none;'<%}%>>
				<td class="blb brb spc" colspan="2" valign="top" nowrap>Ставка НДС</td>
				<td class="brb spc" colspan="2" align="left" Width="30px">
					<table cellSpacing="0" cellPadding="0" border="0" width="100%">
					<tr>
						<td align="left" style="PADDING-RIGHT: 3px; PADDING-TOP: 3px; vertical-align: top">
							<a <%if(IsPrintVersion || !DocEditable){%>style='display:none'<%}%> href="#" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditPosition','');}" onclick="doSrvCmd('EditPosition','');"><img src="/styles/new.gif" border=0></a>
						</td>
						<td align="left" nowrap>
							<cc1:Select id="NDS" runat="server" Width="120px" RefreshRequired="False"></cc1:Select>
						</td>
					</tr>
					</table>
				</td>
			</tr>
			<tr id="ndsdetail" <%if(IsPrintVersion && _sz.Positions.Count == 1){%>style='display:none;'<%}%>>
				<td class="blb brb spc" colspan="2" valign="top" nowrap><%RenderLabelText(Response.Output, "label", "VATDetails");%></td>
				<td class="brb spc" colspan="2" style="padding-bottom:3px;padding-top:3px;margin:0px;">
					<table cellSpacing="0" cellPadding="0" border="0" width="100%">
						<tr>
							<td style="padding:0px;">
								<div id="Positions" style="PADDING-LEFT: <%=ShowNDSTable%> important">
									<%RenderNDSPositions(Response.Output);%>
								</div>
							</td>
						</tr>
					</table>
					<div id='NdsTotalCheck'>
						<nobr>
							<%RenderNdsTotalCheck(Response.Output);%>
						</nobr>
					</div>
				</td>
			</tr>
			<tr id="ndssimple" <%if(_sz.Positions.Count !=1 ){%>style='display:none;'<%}%>>
				<td class="blb brb spc"  colspan="2" valign="top" nowrap><%RenderLabelText(Response.Output, "label", "VATSum");%></td>
				<td class="brb spc" style="padding-bottom:3px;padding-top:3px;margin:0px;"  colspan="2" id="tdNDSSum">
					<%RenderNDSSumm(Response.Output);%>
				<td>	
			</tr>
			<tr id="ndsdetail_fake">
				<td class="blb brb bbg spc" colspan="2" valign="top" nowrap></td>
				<td style="padding:0px;margin:0px;" class="brb bbg spc" colspan="2" >
				</td>
			</tr>
			<tr valign="top" <%if(IsPrintVersion || !DocEditable){%>style='height:60px;'<%}%>>
				<td class="blb brb bbg spc" colspan="2" nowrap valign="top"><%RenderLabelText(Response.Output, "label", "PurposePayment");%><%RenderCalculateNaznacheniePlatezhaButton(Response.Output);%></td>
				<td class="brb bbg spc" colspan="2">
					<div <%if(IsPrintVersion || !DocEditable){%>style='display:none'<%}%>>	
						<cc1:String id="NaznacheniePlatezha" runat="server" Width="100%" Height="60px" MultiLine="true" IsCheckCount="True" OnV3EV_Changed="NaznacheniePlatezhaChanged"></cc1:String>
                        <div id="divNazn"></div>
					</div>
					<%RenderNaznacheniePlatezha(Response.Output);%>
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
		</table>
        <br>
        <%StartRenderVariablePart(Response.Output, 100, 0, 60);%>
		<%RenderMenu(Response.Output);%>
		<%RenderMessages(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
		<%RenderButtons(Response.Output);%>
		<%RenderPP(Response.Output);%>
	</body>
</HTML>
