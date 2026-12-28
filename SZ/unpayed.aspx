<%@ Page language="c#" Codebehind="unpayed.aspx.cs" AutoEventWireup="True" Inherits="documentAnaliz.unpayed" CodePage="65001" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="own"   Namespace="sz.Controls" Assembly="sz" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title><%= R("PageTitle") %></title>
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
		<meta http-equiv="X-UA-Compatible" content="chrome=1">		
		<script language="JavaScript" src="/styles/script.js" type="text/javascript"></script>
		<script language="JavaScript" src="Controls/sizzle.min.js" type="text/javascript"></script>
		<style media="screen" type="text/css">
			.cbxGroup { padding: 0; height: 15px; width: 15px; margin-right: 0px; }
			.cbxItem { padding: 0; height: 15px; width: 15px; margin-right: 5px; margin-bottom: 3px;}
			.personGroupLoading { color: red; }
			.invalidGridData { filter: alpha(opacity = 50); }
			.printOnly { display: none !important; }
			.reportContainer { overflow: hidden; }
			.reportPlaceholder { position: relative; overflow: auto; height: 100%; }
			.wrappedWords { word-wrap: break-word; word-break: break-all;}
			body { overflow: hidden; overflow-x: auto; }
			#tableCell > table.td { word-wrap: break-word; }
			.warningImg { position: relative; top: 2px; z-index: 5;}
			
			.workFor select { color: red !important; }
		</style>
		<style media="print" type="text/css">
			.cbxGroup, .cbxItem, .imgGroupToggle, .personGroupTools, .personGroupLoading { display: none !important; }
			.noprint { display: none !important; }

			.invalidGridData { display: none !important; }
			.printEachPageTableHead { display: table-header-group; }
			.gridHeader { font-size: 12px; font-weight: bold; }
			#tableCell > table.td { word-wrap: break-word; }
			.wrappedWords { word-wrap: break-word;  word-break: break-all; }
		</style>
		<script language="javascript" type="text/javascript">
			(function(scope) {
				scope.$S = Sizzle;
			})(window);
		</script>
	</HEAD>
	<body MS_POSITIONING="GridLayout">
	
<div id="actionsMenu" style="position: absolute; top: -1000; display: none;">
<table width="100%" height="100%" cellpadding="3" cellspacing="0" style="FONT-SIZE: 8pt;FONT-FAMILY: Verdana">
	<tr onmouseenter="this.style.background='gold';this.style.cursor='pointer';" onmouseleave="this.style.background='';">
		<td style="padding: 3px 2px 6px 15px; color: MenuText " onclick="parent.sendMessage(-1);">
			ќтправить сообщение
		</td>
	</tr>
	<tbody id="rowActionsSendAndSign" >
	<tr onmouseenter="this.style.background='gold';this.style.cursor='pointer';" onmouseleave="this.style.background='';">
		<td style="padding: 3px 2px 4px 15px;border-top: 1px solid ThreeDDarkShadow; color: MenuText" onclick="parent.sendMessage(0);"
			>&nbsp;&nbsp;&nbsp;+ ѕодписать</td>
	</tr>
	<tr onmouseenter="this.style.background='gold';this.style.cursor='pointer';" onmouseleave="this.style.background='';" onclick="parent.sendMessage(1);">
		<td style="padding: 3px 2px 6px 15px;border-top: 1px solid ThreeDDarkShadow; color: MenuText"
			>&nbsp;&nbsp;&nbsp;+ ¬ыполнено-работа завершена</td>
	</tr>
	</tbody>
</table>
</div>
	
<table width="100%" height="100%" border="0" cellspacing="0" cellpadding="0" style="background-color2: silver;">
<tr>
	<td class="noprint" height="55">
		<table width="100%">
		<tr>
			<td>
				<table style="border-bottom: #ffcc00 thin double; height: 50px; background-color: white" width="100%">
				<tr valign="middle" width="100%">
					<td style="padding-right: 3px; width: 100%; text-align: left">
						<img alt="" src="/styles/reports.gif" align="absMiddle">
						<span  style="font-size: 15pt;">&nbsp;<%= R("PageTitle") %></span> 
					</td>
					<td>
						<table runat="server" id="—отрудник«а онтейнер">
						<tr>
							<td nowrap><%= R("WorkFor") %>:</td>
							<td class="workFor"><cc1:list id="п—отрудник«а" Width="235px" runat="server"></cc1:list></td>
						</tr>
						
						</table>
					</td>
					<td><img src='/Styles/print.gif' onclick="print()" onmouseover="style.cursor='hand'"></td>
					<td><a href="javascript:window.print();"><%= R("Print") %></a></td>
					<td><img src='/Styles/search.gif' onclick="printPreview()" onmouseover="style.cursor='hand'"></td>
					<td><a href="javascript:printPreview();"><%= R("Preview") %></a></td>
				</tr>
				</table>
			</td>
		</tr>
		</table>
	</td>
</tr>
<tr>
	<td class="noprint" height="100" style="border-bottom: 1px dashed silver">
		<table id="rootTBL" border="0" width="">
		<tr>
			<td align="right" width="120px" valign="top" nowrap="nowrap" style="padding-top: 6px;">
				<nobr><span style="border-bottom: 1px dashed silver; cursor: default;" title="<%= R("MemorandumStatus") %>"
					><%= R("MemorandumStatus") %>:</span></nobr>
			</td>
			<td valign=top width="440px"  style="padding-top: 3px;" title="<%= R("MemorandumStatus") %>">
				<cc1:list id="п“ип" Width="435px" runat="server"></cc1:list>
			</td>
			<!-- “ип служебной записки//-->
			<td align="right" valign="top" nowrap="nowrap" style="padding-top: 6px;" >
				<nobr><span style="border-bottom: 1px dashed silver; cursor: default;" title="<%= R("MemorandumType") %>"
					><%= R("MemorandumType") %>:</span></nobr>
			</td>
			<td valign=top  style="padding-top: 3px;" title="<%= R("MemorandumType") %>">
				<cc1:list id="п‘ильтр“ип—лужебной«аписки" Width="352px" runat="server"></cc1:list>
			</td>
		</tr>
		<tr>
			<td align="right" valign="top" nowrap style="padding-top: 3px;">
				<span id="пѕодписьƒаты"><%= R("PaymentDate") %>:</span>
			</td>
			<td>
				<own:IntervalDatePicker runat="server" id="п»нтервал"></own:IntervalDatePicker>
			</td>
			<!-- Ѕизнес-проект плательшика//-->
			<td align="right" valign="top" style="padding-top: 3px; visibility: visible;" nowrap >
                <span style="border-bottom: 1px dashed silver; cursor: default;" title="<%= R("BusinessProject") %>"><%= R("BusinessProject") %>:</span>
			</td>
            <td title="<%= R("BusinessProject") %>" style="visibility: visible;" width="355px" >
                <cc1:bizProject id="п‘ильтрЅизнесѕроект" Width="352px" runat="server"></cc1:bizProject>
            </td>
		</tr>
        <tr>
            <td colspan="2"></td>
            <td align="right" valign="top" style="padding-top: 3px; visibility: visible;" nowrap >
                <span style="border-bottom: 1px dashed silver; cursor: default;" title="<%= R("OrderCode") %>"><%= R("OrderCode") %>:</span>
            </td>
            <td title="<%= R("OrderCode") %>" style="visibility: visible;" width="355px" >
                <cc1:Errors id="п‘ильтр од«а€вки" Width="352px" runat="server"></cc1:Errors>
            </td>
        </tr>
		<tr id="rPodpis" valign="top" >
			<!-- ѕодписанты //-->
			<td align="right" valign="top" style="padding-top: 3px;" nowrap>
				<div><%= R("SignedBy") %>:</div>
			</td>
			<td >
				<table cellspacing="0" cellpadding="0" border="0" >
				<tr>
					<td style="padding-left: 0px;"><cc1:list id="пѕодпись_”словиеќбъединени€" Width="130px" runat="server"></cc1:list>
					</td>
					<td><cc1:employee id="пѕодпись" width="300px" runat="server"></cc1:employee></td>
				</tr>
				<tr><td>&nbsp;</td>
					<td><span id="ѕодписи" runat="server"></span></td>
				</tr>
				</table>
			</td>
			<!-- Ќеподписанты //-->
			<td align="right" valign="top" style="padding-top: 3px;" nowrap><%= R("NotSignedBy") %>:</td>
			<td >
				<table cellspacing="0" cellpadding="0" border="0" >
				<tr valign="top" >
					<td  style="padding-left: 0px;"><cc1:list id="пѕоискЌеподписанта_”словиеќбъединени€" Width="130px" runat="server"></cc1:list>
					</td>
					<td>
						<cc1:employee id="пѕоискЌеподписанта" width="220px" runat="server"></cc1:employee>
						
					</td>
				</tr>
				<tr><td>&nbsp;</td>
					<td><span id="Ќеподписанты" runat="server"></span></td>
				</tr>
				</table>
			</td>
		</tr>
		<tr>
			<td colspan="4" style="border-bottom: 1px dashed silver;">
				<div style="text-align: right; margin-bottom: 5px;">
					<input	type="button" value="<%= R("Search") %>" title="<%= R("SearchTitle") %>"
						id="btnSearch"
						style="width: 100px; background: buttonface url(/Styles/search.gif) no-repeat left center; height:22px; padding-left: 15px;" 
						onclick="if(document.activeElement==this) doSearch(); "
					></div>
			</td>
		</tr>
		<tr class="noprint" >
			<td valign="top" align="right" ><%= R("To") %>:</td>
			<td style="padding: 0px;">
				<table cellpadding="0" cellspacing="0" border="0">
				<tr>
					<td>
					<cc1:Employee runat="server" id="NewRecepient" width="300px"></cc1:Employee>
					</td>
					<td>
					<own:DistributionListButton runat="server" id="distributionListBtn" />
					</td>
				</tr>
				</table>
				<div id="RecepientsDIV" style="width: 450px;"></div>
			</td>
			<td>&nbsp;</td>
			<td valign="top" rowspan="2">
				<fieldset style="margin-left:30px;">
					<legend><%= R("OnSigning") %>:&nbsp; </legend>
					<table cellspacing="0" border="0" cellpadding="0" style="margin: 5px;">
					<tr>
						<td><cc1:Flag runat="server" id="флажокќтправить—ообщениеѕриѕодписании"></cc1:Flag></td>
						<td><label for="флажокќтправить—ообщениеѕриѕодписанииInp"><%= R("SendMessage") %></label></td>
						<td>&nbsp;</td>
						<td><cc1:Flag runat="server" id="флажок”далить»з–аботыѕриѕодписании"/></td>
						<td><label for="флажок”далить»з–аботыѕриѕодписанииInp"><%= R("DeleteFromWork") %></label></td>
					</tr>
					</table>
				</fieldset>
                <INPUT type='button' value='ќперации' id="actionsButton" runat="server"
                       style='width: 100px; visibility: hidden; background: buttonface url(/Styles/tools.gif) no-repeat left center; height:22px; padding-left: 10px; display: none;'
                       onclick='showActionsPopup(this);' 
                />
			</td>
		</tr>
		<tr class="noprint" >
			<td valign="top" nowrap align="right" ><%= R("Message") %>:</td>
			<td height="36px">
				<cc1:string runat="server" multiline=true width="100%" height="100%" id="Message"></cc1:string>
			</td>
			<td style="padding-top: 5px;" align="left">
                <input type="button" id="btnSendMessage" runat="server"
                       onclick="sendMessageToDocList(0);"
                       style="background-color: buttonface; width: 80px;"/>
				<div style="height: 5px"></div>
                <input type="button" id="btnSendMessageAndRemoveFromWork" runat="server"
                       onclick="sendMessageToDocList(1)"
                       style="background-color: buttonface; width: 210px;"/>
			</td>
		</tr>
		</table>
	</td>
</tr>
<tr valign="top">
	<td height="100%" class="reportContainer" style="padding-top: 5px;">
		<div class="reportPlaceholder" id="tableCell" runat="server" style=";"></div>
	</td>
</tr>
<tr>
	<td>&nbsp;</td>
</tr>
</table>
		
		
		<script language="javascript">
<!--

function docView_show(id)
{
	srv4js('OPENDOC','id='+id+'&newwindow=1',docView_show_result,null);
}
function docView_show_result(rez,obj)
{
	if (rez.error) alert('<%= R("DocViewInteroperabilityError") %>:\n'+rez.errorMsg);
}

function openDocument(hr, docID)
{
	var obj=wsdirect('srv.asmx','checkDocument',new Array('docID',docID));
	if (obj.error)
	{
		alert(obj.errorMsg);
		return;
	}
	if (obj.value == "") {alert("<%= R("DocViewInteroperabilityError_ErrorWhileAccessChecking") %>");return;}
	if (obj.value == "1") {Kesco.windowOpen(hr,'_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');return;}
	usrs = obj.value.split(';');
	al = "<%= R("DocViewInteroperabilityError_AccessDeniedToDoc") %> #"+ docID+String.fromCharCode(13)+"<%= R("DocViewInteroperabilityError_AskEmployeesToGrantAccess") %>";
	for(i=0;i<usrs.length;i++)
	{
		al = al + String.fromCharCode(13) + "	--"+ usrs[i];
	}
	
	alert(al);
}

	function openLevel_Status(groupElement, statusText)
	{
		var status = $S(".personGroupLoading", groupElement);
		if (status.length) status[0].innerHTML = statusText;
	}
	
	function openLevel_Load(groupElement, callback)
	{
		var 
			oID = groupElement.getAttribute("personID"),
			rID = groupElement.getAttribute("currencyID"),
			type = getControlElement('п“ип').getAttribute('value'),
			docType = getControlElement('п‘ильтр“ип—лужебной«аписки').getAttribute('value'),
			employeeID = getControlElement('п—отрудник«а').getAttribute('value'),
			conditionType = Math.abs(parseInt(getControlElement('conditionTypeп»нтервал').getAttribute('value'))),
			dateFrom = (conditionType == 1) ? getControlElement('dateToп»нтервал').getAttribute('value') : getControlElement('dateFromп»нтервал').getAttribute('value'),
			dateTo = getControlElement('dateToп»нтервал').getAttribute('value'),
			//пѕоискЌеподписанта_”словиеќбъединени€
			s = document.getElementById('ѕодписи'),
			u = document.getElementById('Ќеподписанты'),
			signers = (s && s.firstChild)?s.firstChild.getAttribute('value'):"",
			allSigners = getControlElement('пѕодпись_”словиеќбъединени€').getAttribute('value'),
			unsigners = (u && u.firstChild)?u.firstChild.getAttribute('value'):"",
			allUnsigners = getControlElement('пѕоискЌеподписанта_”словиеќбъединени€').getAttribute('value')
			;
			
		openLevel_Status(groupElement, '<%= R("LoadingTheDetalization") %>');
		wsdirect(
				'srv.asmx',
				'CreateTable', 
				new Array(
					'type', type,
					'docType', docType,
					'oID', oID, 
					'rID', rID, 
					'dateFrom', dateFrom, 
					'dateTo', dateTo, 
					'signers', signers,
					'allSigners', (allSigners == "1")?"1":"0",
					'unsigners', unsigners,
					'allUnsigners', (allUnsigners == "1")?"1":"0",
					'employeeID', employeeID,
					'culture', '<%= culture %>'
					), //args
				function (retObj, /*context*/ groupElement) { // callback
					var status = $S(".personGroupLoading", groupElement);
					openLevel_Status(groupElement, '');
					if (retObj.error) { 
						openLevel_Status(groupElement, 'ќшибка загрузки');
						if (callback) callback(groupElement);
						alert(retObj.errorMsg); 
					}else if (retObj.value != "") {
						var data = new ActiveXObject("Msxml2.DOMDocument.3.0");
						data.loadXML(retObj.value);
						
						if (data.parseError.errorCode != 0) {
							openLevel_Status(groupElement, '<%= R("ErrorProcessingData") %>');
							var myErr = data.parseError;
							alert("<%= R("ErrorProcessingData") %>: " + myErr.reason);
						}
						
						var newRow, newCell, i, j,
							cRow = groupElement.childNodes[0],
							cTableBody = cRow.parentElement;
						
						var rows = data.documentElement.childNodes;

						for(i=0;i<rows.length;i++) {
							var row = rows[i];
							if (row.nodeName == 'SUMMARY') {
								var $total = $S('.personGroupTotal', groupElement);
								if ($total.length) $total[0].innerHTML = row.getAttribute("total");
								continue;
							}
							newRow = cTableBody.insertRow();
							newRow.style.display = 'block';
							newRow.className = 'personCurrencyOrder';
							newRow.setAttribute("documentID", row.getAttribute("documentID"));
							for(j=0; j<row.childNodes.length; j++)
							{
								cell = row.childNodes[j];
								
								newCell = newRow.insertCell();
								for(k=0; k<cell.attributes.length; k++)
									newCell.setAttribute(cell.attributes[k].nodeName, cell.attributes[k].nodeValue);				
									
								newCell.innerHTML = cell.childNodes[0].text.length==0?"&nbsp;":cell.childNodes[0].xml  ;
							}
						}
						
						// нет данных -> удалить строки
						if (!rows.length) {
							var trs = $S("TR", groupElement);
							for (var i=0; i < trs.length; i++) {
								trs[i].removeNode(true);
							}
						}
	
						openLevel2_Adjust(groupElement, true);
						if (callback) callback(groupElement);
						
						// если все группы пустые --> удалить заголовок
						var 
							header =  $S("tbody.person[personID='"+oID+"']"),
							allRows = $S("tbody.personGroup[personID='"+oID+"'] > tr");
							
						if (header.length && !allRows.length) header[0].removeNode(true);
						
						
					}
					
				},
				groupElement // context
			);
				
	}

function openLevel2(element, show, callback) {
	
	// найдЄм ближайшую группу Ћицо/¬алюта
	element = getPersonGroupElement(element);
	
	// если группа не найдена, выходим
	if (!element) return;
	
	var 
		oID = element.getAttribute("personID"), 
		rID = element.getAttribute("currencyID"),
		summary = $S(".personCurrencySummary", element),
		orders = $S(".personCurrencyOrder", element);
		
	if (show == 1) {
	
		if (orders.length) openLevel2_Adjust(element, false);
	
	} else if (show == 2) {

		if (orders.length) openLevel2_Adjust(element, true);
		else openLevel_Load(element, callback);
		
	} else {

		if (!orders.length)
			openLevel_Load(element, callback);	
		else if (orders[0].style.display == 'none')	
			openLevel2_Adjust(element, true);	
		else if (orders[0].style.display == 'block')		
			openLevel2_Adjust(element, false);
	
	}
	
}

function openLevel2_All() {
	var i = 0,
		groups = $S(".personGroup"),
		cnt = 0 + (groups.length || 0),
		container = $S("#tableCell")[0];
	
	var callback = function() {
		--cnt;
		if (cnt <= 0) {
			if (groups.length) document.getElementById('actionsButton').style.display = 'block';
			if (container) container.style.cursor = "default";
			doSrvCmd('SearchComplete');
		}
	}
	
	
	function iterator() {
		if (i < groups.length) {
			openLevel2(groups[i], 2, callback); i++;
			setTimeout(iterator, 100);
		}
	}

	if (!cnt) callback();
	else {
		if (container) container.style.cursor = "wait";
		setTimeout(iterator, 1);
	}
		
}

function openLevel2_HideAll() {
	var i = 0,
		groups = $S(".personGroup"),
		cnt = groups.length || 0;
	
	function iterator() {
		if (i < cnt) {
			openLevel2(groups[i], 1); i++;
			setTimeout(iterator, 5);
		}
	}
	
	setTimeout(iterator, 1);

}

function openLevel2_Adjust(groupElement, show)
{

	if (!groupElement) return;
	
	var 
		tools = $S(".personGroupTools", groupElement),
		cbx = $S(".personCurrencySummary input.cbxGroup", groupElement),
		img = $S(".personCurrencySummary img.imgGroupToggle", groupElement),
		orders = $S(".personCurrencyOrder", groupElement);
	
	if (tools.length) 
		for (var t=0; t < tools.length; t++)
			tools[t].style.display = (show)?'block':'none';

	if (cbx.length) cbx[0].disabled = show == false;

	if (img.length)
		img[0].src = show?"/styles/minus.gif":"/styles/plus.gif";
	
	for (var i=0; i < orders.length; i++) {
		orders[i].style.display = show?'block':'none';
	}
	
}

function refreshLevel(groupElement) {
	groupElement = getPersonGroupElement(groupElement);
	
	var summary = $S(".personCurrencySummary", groupElement);
	var orders = $S(".personCurrencyOrder", groupElement);

	if (orders.length) {
		for (var i=0; i < orders.length; i++) {
			orders[i].removeNode(true);
		}
	}
	
	setTimeout(function() { openLevel2(groupElement, 2, toggleSendMessageForm) }, 100);
}

function openDetail(oID, rID)
{
	Kesco.windowShowModalDialog('unpayedDetail.aspx?oID='+oID+'&rID='+rID,null,'dialogHeight:200px;dialogWidth:400px;center:yes;status:no;help:no;resizable:yes;');
	location.href = location.href;
}

function getPhones(id)
{
	try
	{
		var result=wsdirect('<%=Kesco.Lib.Web.Config.Settings.user_srv%>',"GetPhones",new Array("id",id));
		if (result.error)	throw new Error(result.errorMsg);
		return result.value;
	}
	catch(e)
	{
		alert("getPhones->" + e.description);
		return -1;    
	}	
}

var tooltip = null;

function highlight(cbx) {
	var tr = cbx;
	while (tr && tr.tagName != "TR") tr = tr.parentNode;
	if (cbx.checked) {
		tr.className += " GridItemS"; 
		//validateDocument(tr);
	} else {
		$S(".warningImg", tr)[0].style.visibility = 'hidden';
		tr.className = tr.className.replace(/(?:^|\s)GridItemS(?!\S)/g , '' );
	}
	
	setTimeout(toggleSendMessageForm, 10);
}

function createTooltip() {
	if (!tooltip)
		document.body.insertAdjacentHTML("beforeEnd", 
			"<div id='tooltipDiv' class='bgMain' style='FONT-WEIGHT: bold; TEXT-DECORATION: none; COLOR: #222; border: 1px solid silver; padding: 3px; POSITION: absolute; Z-INDEX: 1000; TOP: -1000px;' ></div>");
	tooltip = document.getElementById('tooltipDiv');
}

function mouseOver(id)
{	
	var PString = new String();
	PString = '';
	//place = getPlace(id);
	phones = getPhones(id);
	var pat = new RegExp("([^;]{1,})\\:([^;]{1,})","ig");
	while (arr = pat.exec(phones))
	{
		if (PString.length == 0)
				PString = arr[2];
		else
		{
			if (arr[2].substring(0,1)!="*")
			{
				var pat1 = new RegExp("(?:\\D|^){1,}" + arr[2] + "(?:\\D|$){1,}","i");
				if (PString.search(pat1)<0)
					PString = PString + ', ' + arr[2];
			}
			else
				PString = PString + ', ' + arr[2];
				
		}
		
	}
	
	if (PString.length > 0)
			PString = 'т.: ' + PString;
	else 
		return;
		
	createTooltip();
	
	//oldValue = event.srcElement.innerHTML;
	
	//alert(document.body.scrollHeight + " : " +  document.body.scrollTop + " : " + document.body.clientHeight + " : " + screen.availHeight);
	
	var R = document.body.clientWidth;
	
	//if (document.body.clientHeight > 330)
	//{
		//if (window.event.clientY < document.body.clientHeight/2)
		//	Y = document.body.scrollTop + window.event.clientY + 50;
		//else
		Y = document.body.scrollTop + window.event.clientY;
		//X = 0;
		X = window.event.clientX + 24;
	//}
	//else
	//{
	//	X = 120;
	//	Y = document.body.scrollTop + 50;
	//}
	
	R = 20;
	Y -= 25;
	X -= tooltip.offsetWidth/2;
	tooltip.style.top = ""+Y+"px";
	tooltip.style.left = ""+X+"px";
	//event.srcElement.innerHTML =  oldValue + "<div class= \"bgMain\" style =\"WIDTH: 260px; FONT-WEIGHT: bold; TEXT-DECORATION: none; COLOR: black; POSITION: absolute; Z-INDEX: 1000; TOP: " + Y + "px; RIGHT: " + R + "px \"><span style =\"FLOAT: left; TEXT-DECORATION: none\" > " + PString +" </span></div>";
	tooltip.innerHTML = "<span style='text-align: right;'>"+PString+"</span>";
	tooltip.style.display = "block";
}

function mouseOut()
{
	if (tooltip) {
		tooltip.style.display = "none";
		tooltip.innerHTML = "";
	}
	//event.srcElement.innerHTML = oldValue;
}

		function printPreview()
		{ 
			var browserStub = '<OBJECT ID="webBrowser" WIDTH=0 HEIGHT=0 CLASSID="CLSID:8856F961-340A-11D0-A96B-00C04FD705A2"></OBJECT>'; 
			document.body.insertAdjacentHTML('beforeEnd', browserStub); 
			webBrowser.ExecWB(7, 1); 
			webBrowser.outerHTML = '';
		}

		var actionsMenuPopup = window.createPopup();
		
		function showActionsPopup(btn)
		{
			var div = $S("#actionsMenu")[0];
			actionsMenuPopup.document.body.style.backgroundColor = "menu";
			actionsMenuPopup.document.body.style.border = "1px solid activeBorder";
			actionsMenuPopup.document.body.innerHTML = div.innerHTML;
			actionsMenuPopup.show(0-230+btn.offsetWidth, btn.offsetHeight, 230, div.offsetHeight ,btn);
		}
		
		function showWarning(img)
		{
			var warning = $S(".warning", img.parentNode)[0];
			actionsMenuPopup.document.body.style.backgroundColor = "InfoBackground";
			actionsMenuPopup.document.body.style.border = "1px solid activeBorder";
			actionsMenuPopup.document.body.style.fontFamily = "Tahoma";
			actionsMenuPopup.document.body.style.fontSize = "11px";
			actionsMenuPopup.document.body.innerHTML = warning.innerHTML;
			actionsMenuPopup.show(-350, -60, 340, 160, img);
		}

		function doSelectAll(b, domElement)
		{
			actionsMenuPopup.hide();
			var cbxs = $S(".cbxItem:checkbox", domElement || $S("#tableCell")[0] || document);
			
			if (!cbxs.length) return;
			for(var i=0; i < cbxs.length; i++) {
				cbxs[i].checked = b;
				highlight(cbxs[i]);
			}
			
		}

		function doDeselectAll(domElement) {
			doSelectAll(false, domElement)
		}

		function getPersonGroupElement(element) {
			while (element && element.tagName != 'TBODY') element = element.parentNode;
			return element;
		}
		
		function validateDocument(rowElement, callback)
		{
			var 
				docID = rowElement.getAttribute("documentID");
				
			wsdirect(
					'srv.asmx',
					'ValidateDocument', 
					new Array(
						'docID', docID
						), //args
					function (retObj, /*context*/ rowElement) { // callback
						var 
							warningElement = $S(".warning", rowElement)[0],
							warningImg = $S(".warningImg", rowElement)[0];
						if (warningElement) {
							warningElement.innerHTML = '';
							warningImg.style.visibility = 'hidden';
							warningImg.src = "/styles/Warning.gif";
						}
						if (retObj.error) { 
							if (callback) callback(groupElement);
							if (warningElement) {
								warningElement.innerHTML = retObj.errorMsg;
								warningImg.src = "/styles/Error.gif";
								warningImg.style.visibility = 'visible';
							}
							alert(retObj.errorMsg); 
						} else if (retObj.value != "") {
							var data = new ActiveXObject("Msxml2.DOMDocument.3.0");
							data.loadXML(retObj.value);
							
							if (data.parseError.errorCode != 0) {
								var myErr = data.parseError;
								if (warningElement) {
									warningElement.innerHTML = "<%= R("ErrorProcessingData") %>: " + myErr.reason;
									warningImg.src = "/styles/Error.gif";
									warningImg.style.visibility = 'visible';
								}
								alert("<%= R("ErrorProcessingData") %>: " + myErr.reason);
							} else {
								//alert(data.documentElement.xml);
								if (warningElement) {
									warningElement.innerHTML = data.documentElement.xml;
									warningImg.style.visibility = 'visible';
								}
							}
							if (callback) callback(rowElement);
						} 
						
					},
					rowElement // context
				);
					
		}

		
		function doSearch() {
			doSrvCmd('PrepareAndSearch');
		}
		
		function toggleSendMessageForm() {
			return;
			var	checkboxes = $S(".cbxItem"),
				hide = true,
				container = $S("#sendMessageFormContainer");
				ids = [];
			
			if (getControlElement('флажокќтправить—ообщениеѕриѕодписании').getAttribute('value') == "1")
				hide = false;
				
			if (checkboxes.length) {
				for(var i = 0; i < checkboxes.length; i++)
					if (checkboxes[i].checked) { hide = false; break; }
			}
			
			if (container && container.length) container[0].style.display = hide ?"none":"block";
			
		}
		
		function sendMessageToDocList(removeFromWork) {
			
			//return;
			var checkboxes = $S(".cbxItem");
			
			if (checkboxes.length) {
				var ids = [];
				for(var i = 0; i < checkboxes.length; i++)
					if (checkboxes[i].checked) ids.push(checkboxes[i].value);
			
				if (ids.length > 0)	{
					var docs = ids.join(',');
					doSrvCmd('SendMessageToDocList', docs, removeFromWork);
				} else alert('<%= R("NoMemorandumsSelected") %>');
			
			} else alert('<%= R("NoMemorandumsFound") %>');
			
		}
//-->
		</script>


	</body>
</HTML>
