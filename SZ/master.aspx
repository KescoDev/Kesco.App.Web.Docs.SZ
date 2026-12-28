<%@ Page Language="c#" CodeBehind="master.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.master" %>

<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>

<html>
<head>
	<title>Мастер создания служебной записки на оплату</title>
	<link rel="stylesheet" type="text/css" href="/Styles/styles.css"></link>
</head>
<body>
	<table width="100%" height="100%">
		<tr>
			<td align="center" valign="middle">
				<table width="430" height="340" cellspacing="12" bgcolor="#efefef" style="border-right: darkgray 1px solid; border-top: darkgray 1px solid; border-left: darkgray 1px solid; border-bottom: darkgray 1px solid">


					<tr>
						<td colspan="2" style="font-family: Verdana; font-size: 11pt; font-weight: bold;">Создание новой служебной записки на оплату</td>
					</tr>
					<tr height="100%">
						<td valign="top" colspan="2">

							<div id="divPlatelshik">
								<b>Укажите плательщика:</b>
								<br>
								<cc1:Person ID="Platelschik" runat="server" CLID="28" Width="350"></cc1:Person>
							</div>




							<div id="divType" style="display: none">
								Плательщик: <span id='spPlatelshik0'></span>
								<br>
								<br>
								<b>Укажите тип платежа:</b>
								<table>
									<tr>
										<td>
											<input type="radio" name="typeGroup" id="typeC" onchange="" onclick="frmXml.documentElement.setAttribute('type','1');">
										</td>
										<td>
											<label for="typeC">коммерческий платеж</label></td>
									</tr>
									<tr>
										<td>
											<input type="radio" name="typeGroup" id="typeN" onchange="" onclick="frmXml.documentElement.setAttribute('type','2');"></td>
										<td>
											<label for="typeN">налоговый платеж</label></td>
									</tr>
								</table>
								<b></b>
							</div>




							<div id="divPoluchatel" style="display: none">
								Плательщик: <span id='spPlatelshik1'></span>
								<br>
								Комерческий платеж<br>
								<br>
								<b>Укажите получателя платежа</b><br>
								<br>
								<cc1:Person ID="Poluchatel" runat="server" CLID="29" Width="350"></cc1:Person>
							</div>

							<div id="divValyuta" style="display: none">
								Плательщик: <span id='spPlatelshik5'></span>
								<br>
								Комерческий платеж<br>
								Получатель: <span id='spPoluchatel2'></span>
								<br>
								<br>

								<b>Укажите валюту платежа:</b>
								<cc1:List ID="Valyuta" runat="server" Width="350" Size="9"></cc1:List>
							</div>

							<div id="divPoluchatelBank" style="display: none">
								Плательщик: <span id='spPlatelshik2'></span>
								<br>
								Комерческий платеж<br>
								Получатель: <span id='spPoluchatel0'></span>
								<br>
								<br>

								<b>Укажите банк получателя:</b>
								<cc1:List ID="PoluchatelBank" runat="server" Width="350" Size="9"></cc1:List>
								<br>
								<a href="#" onclick="doSrvCmd('NewRS');">создать новый счет</a>
							</div>


							<div id="divPoluchatelRS" style="display: none">
								Плательщик: <span id='spPlatelshik3'></span>
								<br>
								Комерческий платеж<br>
								Получатель: <span id='spPoluchatel1'></span>
								<br>
								Банк получателя: <span id='spPoluchatelBank0'></span>
								<br>
								<br>
								<b>Укажите счет получателя:</b>
								<cc1:List ID="PoluchatelRS" runat="server" Width="350" Size="6"></cc1:List>
								<br>
								<a href="#" onclick="doSrvCmd('NewRS');">создать новый счет</a>
							</div>





							<div id="divNalogType" style="display: none">
								Плательщик: <span id='spPlatelshik4'></span>
								<br>
								Налоговый платеж<br>
								<br>
								<b>Укажите вид налогового платежа:</b>
								<br>
								<br>

								<table>
									<tr>
										<td>
											<input type="radio" name="nalogGroup" id="nalogOther" onclick="frmXml.documentElement.setAttribute('nalogType','1');">
										</td>
										<td>
											<label for="nalogOther">Налоги</label></td>
									</tr>
									<tr>
										<td>
											<input type="radio" name="nalogGroup" id="nalogESN" onclick="frmXml.documentElement.setAttribute('nalogType','2');" onchange=""></td>
										<td>
											<label for="nalogESN">Страховые взносы</label></td>
									</tr>
								</table>
							</div>



							<div id="divFinal" style="display: none">
							</div>

						</td>
					</tr>
					<tr>
						<td align="left" nowrap>
							<input id="btCancel" type="button" value="Отмена" onclick="window.opener=window;window.close();">
						</td>

						<td align="right" nowrap>
							<input id="btPrev" type="button" value="Назад" onclick="if(document.activeElement==this) doSrvCmd('Prev');" style="display: inline">
							<input id="btNext" type="submit" value="Далее" onclick="if(document.activeElement==this) doSrvCmd('Next');">
							<input id="btDone" type="submit" value="Создать" onclick="if(document.activeElement==this) doSrvCmd('Done');" style="display: none">
						</td>
					</tr>

				</table>
			</td>
		</tr>
	</table>
	<%RenderClientCode(Response.Output);%>

	<script language="javascript">
<!--
	function refresh() {
		var el = frmXml.documentElement;
		document.getElementById('btPrev').style.display = el.getAttribute('btPrev');
		document.getElementById('btNext').style.display = el.getAttribute('btNext');
		document.getElementById('btDone').style.display = el.getAttribute('btDone');

		document.getElementById('spPlatelshik0').innerHTML =
			document.getElementById('spPlatelshik1').innerHTML =
			document.getElementById('spPlatelshik2').innerHTML =
			document.getElementById('spPlatelshik3').innerHTML =
			document.getElementById('spPlatelshik4').innerHTML =
			document.getElementById('spPlatelshik5').innerHTML = el.getAttribute('Platelshik');

		document.getElementById('spPoluchatel0').innerHTML =
			document.getElementById('spPoluchatel1').innerHTML =
			document.getElementById('spPoluchatel2').innerHTML = el.getAttribute('Poluchatel');




		document.getElementById('spPoluchatelBank0').innerHTML = el.getAttribute('PoluchatelBank');
	}

//-->
	</script>

</body>
</html>
