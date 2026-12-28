<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="cc2" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V4" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="AllSZList.aspx.cs" AutoEventWireup="True" Inherits="SZ.AllSZList" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Служебные записки</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<link rel="stylesheet" type="text/css" href="szStyles.css">
	</HEAD>
	<body MS_POSITIONING="GridLayout" style="background-color:#fff">
		<table style="BORDER-RIGHT-STYLE: none" width="100%" border="0" style="position:absolute;top:0px;left:0px;">
			<tr class="gridHeader">
				<td colSpan="2">
					<div class="headerCaptionDiv" style="position:absolute;top:3px;left:20px;" >
						<p><strong><%RenderLabelText(Response.Output, "label", "ArchiveOfDocuments");%></strong><p>
					</div>
					<div class="subHeaderCaptionDiv" style="position:absolute;top:20px;left:40px;">
						<h3><%RenderLabelText(Response.Output, "label", "ServiceRecords");%></h3>
					</div>
					<div>
					</div>
				</td></tr>
			<tr>
				<td style="WIDTH: 1%" valign="top" rowSpan="2">
					<div class="HMnu0">
						<table id="tabs" cellpadding="0" cellspacing="0" style="MARGIN: 0px">
							<tr id="tr1">
								<td id="td11" noWrap>
									<a class="mam-kvn-nav-right" id="vkl1" onmouseover="this.style.cursor='hand';ShowTab(1);" style="WIDTH: 100px" onclick="ShowTab(1);"><%RenderLabelText(Response.Output, "label", "Filter");%></a>
								</td>
								<td id="td12" vAlign="top">
									<div id="vkl1D" style="DISPLAY: none; WIDTH: 680px; POSITION: absolute; HEIGHT: 500px">
										<table style="WIDTH: 100%; HEIGHT: 100%">
											<tr class="gridHeader" style="HEIGHT: 5px">
												<td align="right" colSpan="3"><IMG onmouseover="this.style.cursor='hand';" title="закрыть окно" onclick="CloseTab('vkl1');" src="/styles/cancel.gif">
												</td></tr>
											<tr height="5">

												<td align="center" width="30"><cc1:flag id="SZTypeFlag" runat="server"></cc1:flag></td>
												<td width="1%"><nobr><p><strong><%RenderLabelText(Response.Output, "label", "Type");%></strong></p></nobr></td>
												<td><cc1:list id="SZType" runat="server" width="300px"></cc1:list></td></tr>
											<tr height="5">
												<td align="center" width="30"><cc1:flag id="NumberFlag" runat="server"></cc1:flag></td>
												<td width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "Number");%></strong></p>
												</td>
												<td>
													<table cellSpacing="0" cellPadding="0" width="110%">
														<tr>
															<td width="100px">
																<cc1:list id="HowSearch" runat="server" Width="110"></cc1:list>
															</td>
															<td align="left">
																<cc1:string id="Number" runat="server" Width="110"></cc1:string>
															</td>
														</tr>
													</table>
												</td>
											</tr>
											<tr height="5">
												<td colSpan="3">
													<DIV class="center-wrp-1">
														<DIV class="center-wrp-2">
															<DIV id="navi-bar">
																<UL>
																	<div class="HMnu1">
																		<nobr id="tabsF">
																			<LI id="klF1" class="active">
																				<a id="vklF1" onmouseover="this.style.cursor='hand';ShowTabFilter(1);" onclick="ShowTabFilter(1);"><%RenderLabelText(Response.Output, "label", "Persons");%></a>
																				<DIV>&nbsp;</DIV>
																			</LI>
																			<LI id="klF2" class="lst">
																				<a id="vklF2" onmouseover="this.style.cursor='hand';ShowTabFilter(2);" onclick="ShowTabFilter(2);"><%RenderLabelText(Response.Output, "label", "Communications");%></a>
																				<DIV>&nbsp;</DIV>
																			</LI>
																			<LI id="klF3" class="lst">
																				<a id="vklF3" onmouseover="this.style.cursor='hand';ShowTabFilter(2);" onclick="ShowTabFilter(3);"><%RenderLabelText(Response.Output, "label", "Payment");%></a>
																				<DIV>&nbsp;</DIV>
																			</LI>
																			<LI id="klF4" class="lst">
																				<a id="vklF4" onmouseover="this.style.cursor='hand';ShowTabFilter(3);" onclick="ShowTabFilter(4);"><%RenderLabelText(Response.Output, "label", "ConditionsOfDelivery");%></a>
																				<DIV>&nbsp;</DIV>
																			</LI>
																			<LI id="klF5" class="lst">
																				<a id="vklF5" onmouseover="this.style.cursor='hand';ShowTabFilter(4);" onclick="ShowTabFilter(5);"><%RenderLabelText(Response.Output, "label", "Resources");%></a>
																				<DIV>&nbsp;</DIV>
																			</LI>
																			<LI id="klF6" class="lst">
																				<a id="vklF6" onmouseover="this.style.cursor='hand';ShowTabFilter(6);" onclick="ShowTabFilter(7);"><%RenderLabelText(Response.Output, "label", "Addition");%></a>
																				<DIV>&nbsp;</DIV>
																			</LI>
																			<LI class="clsli">
																				<SPAN>&nbsp;</SPAN>
																				<DIV>&nbsp;</DIV>
																			</LI>
																		</nobr>
																	</div>
																</UL>

															</DIV>
														</DIV>
													</DIV>

													<!-- Лица -->
													<div id="vklF1D" style="WIDTH: 100%"><br>
														<table cellSpacing="0" cellPadding="0" width="100%">
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="ProdavetsFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "Seller");%></strong></p></td>
																<td vAlign="top" width="45"><cc1:list id="ProdavetsIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="ProdavetsData"><%RenderProdavetsData(Response.Output);%></span><cc1:person id="Prodavets" runat="server" Width="100%"></cc1:person></td></tr>
															<tr>
																<td vAlign="top" colSpan="4"><hr width="100%" SIZE="1"></td></tr>
															<tr>
																<td vAlign="top"><cc1:flag id="PokupatelFlag" runat="server"></cc1:flag></td>
																<td vAlign="top"><p><strong><%RenderLabelText(Response.Output, "label", "Buyer");%></strong></p></td>
																<td vAlign="top"><cc1:list id="PokupatelIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="PokupatelData"><%RenderPokupatelData(Response.Output);%></span><cc1:person id="Pokupatel" runat="server" Width="100%"></cc1:person></td>
															</tr>
															<tr>
																<td vAlign="top" colSpan="4"><hr width="100%" SIZE="1"></td></tr>
															<tr>
																<td vAlign="top"><cc1:flag id="GPFlag" runat="server"></cc1:flag></td>
																<td vAlign="top"><p><strong><%RenderLabelText(Response.Output, "label", "CargoAddressee");%></strong></p></td>
																<td vAlign="top"><cc1:list id="GPIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="GPData"><%RenderGPData(Response.Output);%></span><cc1:person id="GP" runat="server" Width="100%"></cc1:person></td>
															</tr>
														</table>
													</div>
													<!-- Связи -->
													<div id="vklF2D" style="DISPLAY: none; WIDTH: 100%">
														<table width="100%"><br>
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="DogovorFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" width="100"><p><strong><%RenderLabelText(Response.Output, "label", "Contract");%></strong></p></td>
																<td vAlign="top" width="45"><cc1:list id="DogovorIn" runat="server" width="45px"></cc1:list></td>
																<td width="80%"><span id="DogovorData"><%RenderDogovorData(Response.Output);%></span><cc1:doc id="Dogovor" runat="server" Width="100%"></cc1:doc></td></tr>
															<tr>
																<td vAlign="top"><cc1:flag id="PrilFlag" runat="server"></cc1:flag></td>
																<td vAlign="top"><p><strong><%RenderLabelText(Response.Output, "label", "Appendix");%></strong></p></td>
																<td vAlign="top"><cc1:list id="PrilIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="PrilData"><%RenderPrilData(Response.Output);%></span><cc1:doc id="Pril" runat="server" Width="100%"></cc1:doc></td></tr>
															<tr>
																<td vAlign="top"><cc1:flag id="PasportFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" nowrap><p><strong><%RenderLabelText(Response.Output, "label", "passport");%></strong></p></td>
																<td vAlign="top"><cc1:list id="PasportIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="PasportData"><%RenderPasportData(Response.Output);%></span><cc1:doc id="Pasport" runat="server" Width="100%"></cc1:doc></td>
															</tr>
															<tr>
																<td vAlign="top"><cc1:flag id="ZvkBuyFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" nowrap><p><strong><%RenderLabelText(Response.Output, "label", "ApplicationForPurchase");%></strong></p></td>
																<td vAlign="top"><cc1:list id="ZvkBuyIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="ZvkBuyData"><%RenderZvkBuyData(Response.Output);%></span><cc1:doc id="ZvkBuy" runat="server" Width="100%"></cc1:doc></td>
															</tr>
														</table>
														<div style="display:none">
															<hr width="100%" SIZE="1">
															<i>Документы вытекающие</i>
															<table width="100%">
																<tr>
																	<td vAlign="top" width="5"><cc1:flag id="SchetNaPredoplatuFlag" runat="server"></cc1:flag></td>
																	<td vAlign="top" width="150"><p><strong></strong></p>Счета на предоплату:</td>
																	<td vAlign="top" width="45"><cc1:list id="SchetNaPredoplatuIn" runat="server" width="45px"></cc1:list></td>
																	<td><span id="SchetNaPredoplatuData"><%RenderSchetNaPredoplatuData(Response.Output);%></span><cc1:doc id="SchetNaPredoplatu" runat="server" Width="100%"></cc1:doc></td></tr>
																<tr>
																	<td vAlign="top" width="5"><cc1:flag id="ZVKFlag" runat="server"></cc1:flag></td>
																	<td vAlign="top" width="150"><p><strong>Заявки на отгрузку:</strong></p></td>
																	<td vAlign="top" width="45"><cc1:list id="ZVKIn" runat="server" width="45px"></cc1:list></td>
																	<td><span id="ZVKData"><%RenderZVKData(Response.Output);%></span><cc1:doc id="ZVK" runat="server" Width="100%"></cc1:doc></td></tr>
																<tr>
																	<td vAlign="top" width="5"><cc1:flag id="TTNFlag" runat="server"></cc1:flag></td>
																	<td vAlign="top" width="150"><p><strong>ТТН:</strong></p></td>
																	<td vAlign="top" width="45"><cc1:list id="TTNIn" runat="server" width="45px"></cc1:list></td>
																	<td><span id="TTNData"><%RenderTTNData(Response.Output);%></span><cc1:doc id="TTN" runat="server" Width="100%"></cc1:doc></td></tr>
															</table>
														</div>
													</div>

													<!-- Валюта -->
													<div id="vklF3D" style="DISPLAY: none; WIDTH: 100%"><br>
														<table width="100%">
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="CurrencyFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "CurrencyOfPayment");%></strong></p></td>
																<td vAlign="top" width="100"></td>
																<td><span id="CurrencyData"><%RenderCurrencyData(Response.Output);%></span><cc1:Resource id="Currency" runat="server" Width="100%"></cc1:Resource></td></tr>
															<tr>
																<td vAlign="top"><cc1:flag id="SumFlag" runat="server"></cc1:flag></td>
																<td vAlign="top"><p><strong><%RenderLabelText(Response.Output, "label", "SumOfPayment");%></strong></p></td>
																<td></td>
																<td>
																	<table cellSpacing="0" cellPadding="0">
																		<tr>
																			<td vAlign="top" noWrap><%RenderLabelText(Response.Output, "label", "ItsMoreOrEqually");%></td>
																			<td vAlign="top"><cc1:number id="SumFrom" runat="server" width="100px"></cc1:number></td>
																			<td vAlign="top" noWrap><%RenderLabelText(Response.Output, "label", "AlsoItsLessThanOrEqual");%></td>
																			<td vAlign="top"><cc1:number id="SumTo" runat="server" width="100px"></cc1:number></td>
																		</tr>
																	</table>
																</td>
															</tr>
														</table>
													</div>

													<!-- Транспотные узлы -->
													<div id="vklF4D" style="DISPLAY: none; WIDTH: 100%"><br>
														<table>
															<tr>
																<td><cc1:flag id="PredoplataFlag" runat="server"></cc1:flag></td>
																<td><p><strong><%RenderLabelText(Response.Output, "label", "ShipmentAdvancePayment");%></strong></p></td>
																<td><cc1:flag id="Predoplata" runat="server"></cc1:flag></td>
															</tr>
														</table>
														<table width="100%">
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="SenderPlaceFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "PlaceOfStorageSender");%></strong></p></td>
																<td vAlign="top" width="45"><cc1:list id="SenderPlaceIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="SenderPlaceData"><%RenderSenderPlaceData(Response.Output);%></span><cc1:select id="SenderPlace" runat="server" Width="100%"></cc1:select></td></tr>
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="BazisPostavkiFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "BasisOfDelivery");%></strong></p></td>
																<td vAlign="top" width="45"><cc1:list id="BazisPostavkiIn" runat="server" width="45px"></cc1:list></td>
																<td><cc1:list id="BazisPostavki" runat="server" width="100%"></cc1:list></td></tr>
															<tr>
																<td vAlign="top"><cc1:flag id="GPWeselFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap><p><strong><%RenderLabelText(Response.Output, "label", "Destination");%></strong></p></td>
																<td vAlign="top"><cc1:list id="GPWeselIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="GPWeselData"><%RenderGPWeselData(Response.Output);%></span><cc1:select id="GPWesel" runat="server" Width="100%"></cc1:select></td>
															</tr>
														</table>
													</div>
													<!-- Ресурсы -->
													<div id="vklF5D" style="DISPLAY: none; WIDTH: 100%"><br>
														<table width="100%">
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="SkladToFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "WarehouseAddressee");%></strong></p></td>
																<td vAlign="top" width="45"><cc1:list id="SkladToIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="SkladToData"><%RenderSkladToData(Response.Output);%></span><cc1:sklad id="SkladTo" runat="server" Width="100%"></cc1:sklad></td></tr>
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="ResourceFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "Resource");%></strong></p></td>
																<td vAlign="top" width="45"><cc1:list id="ResourceIn" runat="server" width="45px"></cc1:list></td>
																<td><span id="ResourceData"><%RenderResourceData(Response.Output);%></span><cc1:resource id="Resource" runat="server" Width="100%"></cc1:resource></td></tr>
															<tr>
																<td colSpan="4"><hr width="100%" SIZE="1"></td></tr>
															<tr>
																<td vAlign="top"><cc1:flag id="KolFlag" runat="server"></cc1:flag></td>
																<td vAlign="top"><p><strong><%RenderLabelText(Response.Output, "label", "Quantity");%></strong></p></td>
																<td></td>
																<td>
																	<table cellSpacing="0" cellPadding="0">
																		<tr>
																			<td vAlign="top" noWrap><%RenderLabelText(Response.Output, "label", "ItsMoreOrEqually");%></td>
																			<td vAlign="top"><cc1:number id="KolFrom" runat="server" width="100px"></cc1:number></td>
																			<td vAlign="top" noWrap><%RenderLabelText(Response.Output, "label", "AlsoItsLessThanOrEqual");%></td>
																			<td vAlign="top"><cc1:number id="KolTo" runat="server" width="100px"></cc1:number></td>
																		</tr>
																	</table>
																</td>
															</tr>
														</table>
													</div>
													<!-- Дополнительно -->
													<div id="vklF6D" style="DISPLAY: none; WIDTH: 100%"><br>
														<table width="100%">
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="Sign0Flag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap width="1%"><p><strong><%RenderLabelText(Response.Output, "label", "DocumentSigned");%></strong></p></td>
																<td vAlign="top"><cc1:flag id="Sign0" runat="server"></cc1:flag></td></tr>
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="SignMeFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap><p><strong><%RenderLabelText(Response.Output, "label", "DocumentSignedByMe");%></strong></p></td>
																<td vAlign="top"><cc1:flag id="SignMe" runat="server"></cc1:flag></td></tr>
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="SignEmlFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap><p><strong><%RenderLabelText(Response.Output, "label", "DocumentSignedByEmployee");%></strong></p></td>
																<td><cc1:employee id="SignEml" runat="server" width="100%"></cc1:employee></td></tr>
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="SignNoEmlFlag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap><p><strong><%RenderLabelText(Response.Output, "label", "DocumentNotSignedByEmployee");%></strong></p></td>
																<td><cc1:employee id="SignNoEml" runat="server" width="100%"></cc1:employee></td></tr>
															<tr>
																<td vAlign="top" width="5"><cc1:flag id="Sign1Flag" runat="server"></cc1:flag></td>
																<td vAlign="top" noWrap><p><strong><%RenderLabelText(Response.Output, "label", "DocumentExecuted");%></strong></p></td>
																<td vAlign="top"><cc1:flag id="Sign1" runat="server"></cc1:flag></td></tr>
														</table>
													</div>
												</td>
											</tr>
											<tr>
												<td colSpan="3"></td></tr>
											<tr style="HEIGHT: 5px">
												<td align="right" colSpan="3"><nobr>
														<A class="lnk-btn" href="javascript:CloseTab('vkl1');doCmd('FilterClear');"><%RenderLabelText(Response.Output, "label", "ClearFilter");%></A>
														<A class="lnk-btn" href="javascript:CloseTab('vkl1');doCmd('FilterApply');"><%RenderLabelText(Response.Output, "label", "ApplyFilter");%></A>
													</nobr></td></tr></table></div></td></tr>
							<tr id="tr2">
								<td id="td21" noWrap>
									<a class="mam-kvn-nav-right" id="vkl2" onmouseover="this.style.cursor='hand';ShowTab(2);" style="WIDTH: 100px" onclick="ShowTab(2);"><%RenderLabelText(Response.Output, "label", "Columns");%></a>

								</td>

								<td id="td22" vAlign="top">
									<div id="vkl2D" style="DISPLAY: none; WIDTH: 400px; POSITION: absolute; HEIGHT: 300px">
										<table height="100%" width="100%">
											<tr class="gridHeader" style="HEIGHT: 5px">
												<td align="right" colSpan="2"><IMG onmouseover="this.style.cursor='hand';" title="закрыть окно" onclick="CloseTab('vkl2');" src="/styles/cancel.gif"></td></tr>
											<tr style="HEIGHT: 5px">
												<td align="left" colSpan="2">
													<table width="100%">
														<tbody>
															<tr>
																<td width="96%">
																	<p><strong><%RenderLabelText(Response.Output, "label", "DisplayOrder");%></strong></p>
																</td>
																<td align="left">
																	<IMG class="lnk-help" title="Для изменения порядка следования выполните смещение нужных столбцов удерживая левую кнопку мыши">
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
											<tr>

												<td id="GridColumns" colSpan="2"><% RenderListColums(Response.Output); %></td></tr>
											<tr style="HEIGHT: 5px">
												<td align="right" colSpan="2">
													<A class="lnk-btn" href="javascript:CloseTab('vkl2');doCmd('FilterApply');"><%RenderLabelText(Response.Output, "label", "ToApply");%></A>
												</td></tr></table></div></td></tr>
						</table></div>
				</td><td align="left">
					<!-- Контрол перехода по страницам-->
					<div style=" BACKGROUND-COLOR: #ebebeb; width:380;HEIGHT:50;border: 1px solid #ACA899">
						<table align="center" cellSpacing="0" cellPadding="0" border="0">
							<tr>
								<td cellSpacing="0" cellPadding="0" colspan="10" align="left" width="100%">
									<table align="left">
										<tr>
											<td><p><%RenderLabelText(Response.Output, "label", "ByDocCode");%></p></td>
											<td align="left"><cc1:string id="CodeDoc" runat="server" width="150px"></cc1:string></td>
											<td align="left"><A class="lnk-btn" href="javascript:doCmd('FilterApply');"><%RenderLabelText(Response.Output, "label", "Search");%></A></td>
										</tr>
										<tr>
											<td colspan="3">
												<cc2:PeriodTimePicker id="periodObj" runat="server"></cc2:PeriodTimePicker>
											</td>
										</tr>
									</table>
								</td>
							</tr>
							<tr>
								<td>
									<table>
										<tr width="70%">
											<td align="right">
											</td>
											<td><input class="DisabledButton" id="imgFirst" onmouseover="OnPageNavMouseOver();" title="первая страница" onclick="doCmd('NavFirst');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PageFirst.gif"></td>
											<td><input class="DisabledButton" id="imgPrev" onmouseover="OnPageNavMouseOver();" title="предыдущая страница" onclick="doCmd('NavPrev');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PagePrev.gif"></td>
											<td><cc1:number id="PageNum" runat="server" width="50px" MaxScale="0" MinScale="0" MinValue="1"></cc1:number></td>
											<td>из</td>
											<td><cc1:number id="PageCount" runat="server" width="50px" MaxScale="0" MinScale="0" MinValue="0" ReadOnly="true"></cc1:number></td>
											<td><input class="DisabledButton" id="imgNext" onmouseover="OnPageNavMouseOver();" title="следующая страница" onclick="doCmd('NavNext');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PageNext.gif"></td>
											<td><input class="DisabledButton" id="imgLast" onmouseover="OnPageNavMouseOver();" title="последняя страница" onclick="doCmd('NavLast');" onmouseout="OnPageNavMouseOut();" type="image" src="/STYLES/PageLast.gif"></td>
											<td><%RenderLabelText(Response.Output, "label", "RowsOnPage");%></td>
											<td><cc1:number id="ItemsPerPage" runat="server" width="50px" MinValue="1" MinScale="0" MaxScale="0" MaxValue="50"></cc1:number></td></tr></table></td>
										</tr>
									</table>
				</td>
			</tr>
			<tr width="70%">
				<td>&nbsp;</td>
			</tr>
			<tr>
				<td colSpan="2">
					<div id="grid" width="100%"></div>
				</td>
			</tr>
		</table>
		</div>
		<div id="divSearch"></div>
		<script language="javascript">
<!--

var hide=true;
var NormalButtonStyle = "NormalButton";
var HoverButtonStyle = "HoverButton";
var DisabledButton = "DisabledButton";

function OnPageNavMouseOver(){

	var btn=event.srcElement;
	if (btn.src.indexOf("Active")!=-1)
	{	
		btn.className = HoverButtonStyle;
	}
}

function OnPageNavMouseOut(){
	
	var btn=event.srcElement;
	if (btn.src.indexOf("Active")==-1)
		btn.className = DisabledButton;
	else
		btn.className = NormalButtonStyle;
			
}

function Highlight(){

	event.srcElement.className='HoverButton';
}

function DisabledButton(){

	event.srcElement.className='DisabledButton';
}

function SetStyleNavButton(){

	var PageNum=parseInt(document.getElementById("PageNum").value,10);
	var PageCount=document.getElementById("PageCount").innerText.replace(' ','');
	if(PageCount>PageNum)
	{
		document.getElementById('imgNext').src='/STYLES/PageNextActive.gif';
		document.getElementById('imgLast').src='/STYLES/PageLastActive.gif';
	}
	else
	{
		document.getElementById('imgNext').src='/STYLES/PageNext.gif';
		document.getElementById('imgNext').className='DisabledButton';
		document.getElementById('imgLast').src='/STYLES/PageLast.gif';
		document.getElementById('imgLast').className='DisabledButton';
	}

	if(PageNum>1)
	{
		document.getElementById('imgPrev').src='/STYLES/PagePrevActive.gif';;
		document.getElementById('imgFirst').src='/STYLES/PageFirstActive.gif';
	}
	else
	{
		document.getElementById('imgPrev').src='/STYLES/PagePrev.gif';
		document.getElementById('imgPrev').className='DisabledButton';
		document.getElementById('imgFirst').src='/STYLES/PageFirst.gif';
		document.getElementById('imgFirst').className='DisabledButton';
	}
}
	
function CloseTab(name){
	
	document.getElementById(name + "D").style.display='none';
	document.getElementById(name).className='mam-kvn-nav-right';
}

function doCmd(cmd){	

	document.body.style.cursor='wait';
	window.setTimeout("doSrvCmd('"+cmd+"');",0);
}


function ShowTab(DocType){

	var objTR;
	var objTD;

	for(var i=0;i<document.getElementById('tabs').children[0].children.length;i++)	
	{
		objTR=document.getElementById('tabs').children[0].children[i];
		
		for(var j=0;j<objTR.children.length;j++)
		{
			objTD=objTR.children[j];
			
			for(var k=0;k<objTD.children.length;k++)
			{
					if (document.getElementById(objTD.children[k].id + "D")!=null)
						document.getElementById(objTD.children[k].id + "D").style.display='none';
				
				document.getElementById(objTD.children[k].id).className="Item";
			}			
		}	
	}
	
	event.srcElement.className ="Item";
	document.getElementById("vkl1").className="mam-kvn-nav-right";
	document.getElementById("vkl2").className="mam-kvn-nav-right";
	document.getElementById(event.srcElement.id + "D").style.display='block';
}

function ShowTabFilter(inx){

	for(var i=0;i<document.getElementById('tabsF').children.length - 1;i++) {
		if(document.getElementById('tabsF').children(i).className =="active") {
			if (i == 0)
				document.getElementById('tabsF').children(i).className ="frst";
			else
				document.getElementById('tabsF').children(i).className ="lst";
		}
		
		if ("v"+document.getElementById('tabsF').children(i).id == event.srcElement.id) {
			document.getElementById('tabsF').children(i).className = "active";
			document.getElementById("v"+document.getElementById('tabsF').children(i).id+"D").style.display = 'block';
		}
		else
			document.getElementById("v"+document.getElementById('tabsF').children(i).id+"D").style.display = 'none'
	}
}

function MakeLC(){

	var cb;
	var checkedCol="";
	var AscDesc="";
	var r=document.getElementById("listColumns").rows;
	for(var i=0;i<r.length;i++)
	{
		cb=r[i].cells(1).all.tags("INPUT")[0];
		if(cb.checked)
			checkedCol+=r[i].col+",";
		//cb.checked= true;
	}

	checkedCol=checkedCol.substring(0,checkedCol.length-1); 
	var lc=frmXml.selectSingleNode("Form");
	lc.setAttribute('ListDisplayColumns',checkedCol);
}

	function tblMouseDown(){   
	
		if(event.srcElement.tagName=="TD")
			event.srcElement.dragDrop();
	}
	function fnCancelDefault(){
	
		if (event.dataTransfer.effectAllowed != "uninitialized")
			if(event.dataTransfer.getData("Text").indexOf('tf;') == 0)
				event.returnValue = false; 
	}
	
	function fnGetInfo(){
	
		var row_to = event.srcElement.parentElement.rowIndex;
		var row_from = parseInt(event.dataTransfer.getData("Text").replace(/tf;/,""));  
		
		var r=document.getElementById("listColumns").rows;
		var cb1=r[row_to].cells(1).all.tags("INPUT")[0].checked;
		var cb2=r[row_from].cells(1).all.tags("INPUT")[0].checked;
		
		listColumns.moveRow(row_from, row_to);
		
		r[row_from].cells(1).all.tags("INPUT")[0].checked = cb1;
		r[row_to].cells(1).all.tags("INPUT")[0].checked = cb2;
		
		MakeLC();
	}
	function fnSetInfo(){  
	
		if(event.srcElement.tagName == "TD")
		{ 
			var td=event.srcElement;
			var tr=td.parentElement;
			event.dataTransfer.setData("Text","tf;"+tr.rowIndex);
			event.dataTransfer.effectAllowed = "move";
		}
	}
	function SetImgSort(){
		var lc=frmXml.selectSingleNode("Form");
		var sortCol=lc.getAttribute('SZSortColumn');
		var sortDirect=lc.getAttribute('SZSortDirect');
		
		var r=document.getElementById("listColumns").rows;
		for(var i=0;i<r.length;i++)
		{
			if(r[i].cells(0).all.length>0)		
			{
				var oChild=r[i].cells(0).children(0);
				r[i].cells(0).removeChild(oChild);
			}	
							
			if(r[i].col==sortCol)
			{
				var img=document.createElement('IMG');
				if(sortDirect==0)
					img.src='/styles/ScrollDownEnabled.gif';
				else
					img.src='/styles/ScrollUpEnabled.gif';
				
				r[i].cells(0).appendChild(img);
			}
		}
	}

var SelectedItem;
var SelectedX, SelectedY;
var MouseX, MouseY;

function Move(ClickedItem){

SelectedItem = ClickedItem;
SelectedX = SelectedItem.offsetLeft;
SelectedY = SelectedItem.offsetTop;
MouseX = event.clientX;
MouseY = event.clientY;
document.onmousemove = Drag;
document.onmouseup = Drop;
}

function Drag(){

SelectedItem.style.left = SelectedX + (event.clientX - MouseX);
SelectedItem.style.top = SelectedY + (event.clientY - MouseY);
return false;
}

function Drop(){

document.onmousemove = null;
document.onmouseup = null;
}

function ShowDetails(id,div){

	document.getElementById(div+id).style.display='block';
	doSrvCmd('ShowOtgruzheno',id);
}
function CloseDetails(id,div){

	document.getElementById(div+id).innerHTML='';
	document.getElementById(div+id).style.display='none';
}
//-->
		</script>

	</body>
</HTML>
