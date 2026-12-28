<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Page language="c#" Codebehind="DistribTran.aspx.cs" AutoEventWireup="True" Inherits="Distrib.DistribTran" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Набор ресурса на отгрузку</title>
	</HEAD>
	<body>
		<table width="100%">
			<tr>
				<td>Владелец ресурса:</td>
				<td><cc1:person id="ResourceOwner" CLID="28" Width="100%" runat="server" ReadOnly="true"></cc1:person></td></tr>
			<tr>
				<td>Место хранения:</td>
				<td><cc1:select id="StoragePlace" Width="100%" runat="server" ReadOnly="true"></cc1:select></td></tr>
			<tr>
				<td>Склад:</td>
				<td><cc1:sklad id="Sklad" Width="100%" runat="server" ReadOnly="true"></cc1:sklad></td></tr>
			<tr>
				<td>Ресурс:</td>
				<td><cc1:resource id="Resource" Width="100%" runat="server" ReadOnly="true"></cc1:resource></td></tr>
			<tr>
				<td>Единица измерения:</td>
				<td><cc1:unit id="Unit" Width="100%" runat="server" ReadOnly="true"></cc1:unit></td></tr>
			<tr>
				<td>Свободно:</td>
				<td><cc1:number id="Available" Width="100%" runat="server" ReadOnly="true"></cc1:number></td></tr>
			<tr>
				<td colSpan="2">
					<table cellSpacing="0" cellPadding="0" width="100%" border="1">
						<tr>
							<td width="33%">Тип движения</td>
							<td width="33%">Расчетное состояние</td>
							<td width="33%">Набор</td></tr>
						<tr>
							<td>Инвентаризация</td>
							<td nowrap align='right'><%RenderClientCode(Response.Output,14);%></td>
							<td><cc1:number id="inventory" runat="server" width="100%" minValue="0"></cc1:number></td></tr>
						<tr>
							<td>Производство</td>
							<td nowrap align='right'><%RenderClientCode(Response.Output,11);%></td>
							<td><cc1:number id="process" runat="server" width="100%" minValue="0"></cc1:number></td></tr>
						<tr>
							<td>Покупка</td>
							<td nowrap align='right'><%RenderClientCode(Response.Output,12);%></td>
							<td><cc1:number id="buy" runat="server" width="100%" minValue="0"></cc1:number></td></tr>
						<tr>
							<td>Перемещение</td>
							<td nowrap align='right'><%RenderClientCode(Response.Output,13);%></td>
							<td><cc1:number id="transfer" runat="server" width="100%" minValue="0"></cc1:number></td></tr>
						<tr>
							<td><b>Итого</b></td>
							<td nowrap align='right'><b><cc1:number id="itogoRaschet" runat="server" width="100%" ReadOnly="true"></cc1:number></b></td>
							<td nowrap align="right"><b><cc1:number id="itogo" runat="server" width="100%" ReadOnly="true"></cc1:number></b></td></tr></table></td></tr>
			<tr>
				<td colSpan="2"><input style="WIDTH: 80px" onclick="Ok()" type="button" value="ОК">
					<input style="WIDTH: 80px" onclick="window.close();" type="button" value="Отмена">
				</td></tr></table>

		<%RenderClientCode(Response.Output);%>

		<script language="javascript">
<!--
		if(window.dialogArguments!=null)
		{
			doSrvCmd("GetDetail",window.dialogArguments);
		}

		function Ok()
		{
			window.returnValue=frmXml.documentElement.getAttribute('XmlDetail');
			window.close();
		}

//-->
		</script>

	</body>
</HTML>
