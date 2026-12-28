<%@ Register TagPrefix="cc2" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="SZ" %>
<%@ Register TagPrefix="v3" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="sz1.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.sz1" %>

<html>
	<head>
		<title><%RenderTitle(Response.Output);%></title>
	    <base target="_self" />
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
	</head>
	<body>
		<%RenderSriptBlock(Response.Output);%>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>
	    <br />
		<%RenderNtfKurator(Response.Output);%>
        <%RenderNtfDocumentDate(Response.Output);%>
		<table style="WIDTH:100%;BORDER-COLLAPSE:collapse" cellspacing="0" cellpadding="<%=IsPrintVersion?2:0%>">
			<tr>
				<td class="blb btb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "PaymentDate");%></td>
				<td class="btb brb bbg spc" width="100%" colspan="2"><v3:Date id="DataPlatezha" runat="server" width="100%"></v3:Date></td>
			</tr>
			<tr>
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "Sum");%></td>
				<td class="brb bbg vif spc" colspan="2" width="100%">
					<table cellpadding="0" cellspacing="0" class="v3ctrl" valign="middle" style="margin-bottom:4px">
						<tr>
							<td nowrap valign="top"><v3:Number id="Summa" minScale="2" maxScale="2" runat="server" Width="120"></v3:Number></td>
							<td nowrap valign="top"><v3:List id="Valyuta" runat="server" Width="180"></v3:List></td>
							<td width="100%"></td>
						</tr>
					</table>
					<div id="OsnovaniyaSumCheckRes">
						<nobr>
							<%RenderOsnovaniyaSumCheckRes(Response.Output);%>
						</nobr>
					</div>
					<div id="wrongPayedSumm"><%RenderUnpayedSumm(Response.Output);%></div>
				</td>
			</tr>
			<tr id="ValyutaPlatezhaContainer" style="display:<%=ShowValutaPlatezha%>;">
				<td class="blb brb bbg bLine spc" colspan="2"><%RenderLabelText(Response.Output, "label", "CurrencyOfPayment");%></td>
				<td class="brb bbg bLine spc" width="100%" colspan="2">
					<table cellpadding="0" cellspacing="0" width="100%" class="v3ctrl">
						<tr>
							<td nowrap><v3:List id="ConvertType" runat="server" Width="340"></v3:List></td>
							<td id="ConvertDiv1"><%=ConvertDiv1%></td>
							<td nowrap><v3:Number id="ConvertKurs" runat="server" Width="60" MinScale="0" MaxScale="2"></v3:Number></td>
							<td id="ConvertDiv2"><%=ConvertDiv2%></td>
							<td title="выбор даты курса" id="EasyTypeSelectArea"><v3:ShortDate id="KursFromDate" runat="server"></v3:ShortDate></td>
							<td width="100%" align="right" nowrap>
									<div id="SummaRUR">
										<%RenderSummaRUR(Response.Output);%>
									</div>
							</td>
						</tr>
						<tr>
							<td></td>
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
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "ThePayer");%></td>
				<td class="brb bbg vif spc">
					<v3:Person id="Platelschik" runat="server" CLID="28" Width="100%"></v3:Person>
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
								<v3:flag id="PlatelschikForFlag" runat="server"></v3:flag>
							</td><%}%>
							<td valign="top" width="100%" style="PADDING-LEFT:0px;"> 							
								<v3:Person id="PlatelschikFor" runat="server" CLID="28" Width="100%"></v3:Person>
							</td>
						</tr>
					</table>
				</td>				
			</tr>
			<%}%>
			<tr>
				<td class="blb brg bbg spc" rowspan="2" valign="middle"><%RenderLabelText(Response.Output, "label", "TheAddresse");%></td>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "TheAddresseeTheName");%></td>
				<td class="brb bbg vif spc" colspan="2">
					<div id="PoluchatelNameArea">
						<%RenderPoluchatelRS(Response.Output);%>
					</div>
				</td>
			</tr>
			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "AddresseeINN");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc2:PersonInn id="PoluchatelINN" runat="server" CLID="29" Width="100%"></cc2:PersonInn>
				</td>
			</tr>
			<%if (sz._PoluchatelFor.Length > 0 || DocEditable){%>
			<tr>
				<td class="blb brb bbg spc" colspan="2" align="right" valign="top">получатель за:</td>
				<td class="brb bbg vif spc" colspan="2">
					<table cellspacing="0" cellpadding="0" width="100%">
						<tr>
							<%if (DocEditable){%>
							<td style="PADDING-LEFT:0px;">							
								<v3:flag id="PoluchatelForFlag" runat="server"></v3:flag>
							</td><%}%>
							<td valign="top" width="100%" style="PADDING-LEFT:0px;">							
								<v3:Person id="PoluchatelFor" runat="server" CLID="28" Width="100%"></v3:Person>
							</td>
						</tr>
					</table>
				</td>				
			</tr>
			<%}%>
			<tr>
				<td class="blb brg bbg spc" rowspan="4" valign="middle"><%RenderLabelText(Response.Output, "label", "EssentialElements");%></td>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsRS");%></td>
				<td class="brb bbg spc" colspan="2">
					<v3:Sklad id="PoluchatelRS" CLID="31" runat="server" PopupMaxRecords="30" Width="100%"></v3:Sklad>
				</td>
			</tr>
			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsBankName");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<v3:Label id="PoluchatelBankFilial" runat="server" Width="100%"></v3:Label>
					<v3:Person id="PoluchatelBankName" CLID="30" runat="server" Width="100%"></v3:Person>
				</td>
			</tr>
			<tr>
				<td class="brb bbg spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsKS");%></td>
				<td class="brb bbg spc" colspan="2">
					<cc2:PersonKs id="PoluchatelBankKS" CLID="30" runat="server" Width="100%"></cc2:PersonKs>
				</td>
			</tr>
			<tr>
				<td class="brb bbg bLine spc"><%RenderLabelText(Response.Output, "label", "EssentialElementsBIK");%></td>
				<td class="brb bbg bLine spc" colspan="2">
					<cc2:PersonBik id="PoluchatelBankBIK" CLID="30" runat="server" Width="100%"></cc2:PersonBik>
				</td>
			</tr>
			<tr>
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "Contract");%></td>
				<td class="brb bbg spc" colspan="2">
					<v3:Doc id="Dogovor" runat="server" Width="100%"></v3:Doc>
					<%RenderNotByDogovorWarning(Response.Output);%>
				</td>
			</tr>
			<tr>
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "DocumentBasis");%></td>
				<td class="brb bbg spc" colspan="2" valign="top">
					<span id="DokumentyOsnovaniya"><%RenderDokumentyOsnovaniya(Response.Output);%></span>
					<v3:DocWithEmptySF id="NewDokumentOsnovanie" runat="server" Width="100%"></v3:DocWithEmptySF>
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
                    <v3:Errors id="OrderCode" Width="252px" runat="server"></v3:Errors>
                    <%} %>
                </td>
            </tr>


            <tr id="PasportSdelkiContainer" style="display:<%=PasportSdelkiContainerStyleDisplay%>;">
				<td class="blb brb bbg spc" colspan="2"><%RenderLabelText(Response.Output, "label", "Passport");%></td>
				<td class="brb bbg spc" colspan="2">
					<v3:Doc id="PasportSdelki" runat="server" Width="100%"></v3:Doc>
				</td>
			</tr>
			<tr id="ndsstavka" <%if(IsPrintVersion && _sz.Positions.Count > 1){%>style="display:none;"<%}%>>
				<td class="blb brb spc" colspan="2" valign="top" nowrap>Ставка НДС:</td>
				<td class="brb spc" colspan="2" align="left" Width="30px" >
					<table cellSpacing="0" cellPadding="0" width="100%">
					    <tr>
						    <td align="left" style="PADDING-RIGHT: 3px; PADDING-TOP: 3px; vertical-align: top">
							    <a <%if(IsPrintVersion || !DocEditable){%>style="display:none"<%}%> href="#" onkeydown="if(event.keyCode==13){event.returnValue=false;doSrvCmd('EditPosition','');}" 
							                                              onclick="doSrvCmd('EditPosition','');"><img src="/styles/new.gif" alt="New" border="0" /></a>
						    </td>
						    <td align="left" nowrap>
							    <v3:Select id="NDS" runat="server" Width="120px" RefreshRequired="False"></v3:Select>
						    </td>
					    </tr>
					</table>
				</td>
			</tr>
			<tr id="ndsdetail" <%if(IsPrintVersion && _sz.Positions.Count == 1){%>style="display:none;"<%}%>>
				<td class="blb brb spc" colspan="2" valign="top" nowrap><%RenderLabelText(Response.Output, "label", "VATDetails");%></td>
				<td class="brb spc" colspan="2" style="padding-bottom:3px;padding-top:3px;margin:0px;">
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td style="padding:0px;">
								<div id="Positions" style="PADDING-LEFT: <%=ShowNDSTable%> important"></div>
							</td>
						</tr>
					</table>
					<div id="NdsTotalCheck">
						<nobr>
							<%RenderNdsTotalCheck(Response.Output);%>
						</nobr>
					</div>
				</td>
			</tr>
			<tr id="ndssimple" <%if(_sz.Positions.Count != 1 ){%>style="display:none;"<%}%>>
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
				<td class="blb brb bbg spc" colspan="2" nowrap valign="top"><%RenderLabelText(Response.Output, "label", "PaymentPurpose");%><%RenderCalculateNaznacheniePlatezhaButton(Response.Output);%></td>
				<td  class="brb bbg spc" colspan="2">
					<div <%if(IsPrintVersion || !DocEditable){%>style='display:none'<%}%>>	
						<v3:String id="NaznacheniePlatezha" runat="server" Width="100%" Height="60px" MultiLine="true" IsCheckCount="True" OnV3EV_Changed="NaznacheniePlatezhaChanged"></v3:String>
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
							<v3:BudgetLine id="Budget" runat="server" Width="250px" RefreshRequired="False"></v3:BudgetLine>
						</td>
					</tr>
					</table>
				</td>
			</tr>
			<tr id="budgetdetail" <%if(IsPrintVersion && _sz.BudgetPositions.Count == 0){%>style='display:none;'<%}%>>
				<td class="blb brb spc" colspan="2" valign="top" nowrap><%RenderLabelText(Response.Output, "label", "BudgetDetails");%></td>
				<td style="padding-bottom:3px;padding-top:3px;margin:0px;" class="brb spc" colspan="2">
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
		<%RenderStatus(Response.Output);%>
		<%RenderMenu(Response.Output);%>
		<%RenderMessages(Response.Output);%>
		<%RenderClientCode(Response.Output);%>
		<%RenderButtons(Response.Output);%>
		<div id="divLinkMTR"> <%RenderMTR(Response.Output);%></div>
        <%RenderPP(Response.Output);%>
	</body>
</html>
