<%@ Page language="c#" Codebehind="DistribStore.aspx.cs" AutoEventWireup="True" Inherits="Distrib.DistribStore" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Остатки на складах</title>
	</HEAD>
	<body>
		<table width="100%">
			<tr>
				<td width="30%">Владелец ресурса:</td>
				<td width="70%"><cc1:person id="ResourceOwner" runat="server" Width="100%" CLID="28" ReadOnly="true"></cc1:person></td></tr>
			<tr>
				<td>Место хранения:</td>
				<td><cc1:select id="StoragePlace" runat="server" Width="100%" ReadOnly="true"></cc1:select></td></tr>
			<tr>
				<td>Ресурс:</td>
				<td><cc1:resource id="Resource" runat="server" Width="100%" ReadOnly="true"></cc1:resource></td></tr>
			<tr>
				<td>Единица измерения:</td>
				<td><cc1:unit id="Unit" runat="server" Width="100%" ReadOnly="true"></cc1:unit></td></tr>
			<tr>
				<td>Свободно:</td>
				<td><cc1:number id="Available" runat="server" Width="100%" ReadOnly="true"></cc1:number></td></tr>
			<tr>
				<td colspan="2">
					<table border="1" cellpadding="0" cellspacing="0" width="100%">
						<tr align="center">
							<td width="60%">Склады</td>
							<td width="20%">Расчетное состояние</td>
							<td width="20%">Набор</td>
						</tr>
						<%RenderOstatki(Response.Output);%>
					</table>
				</td>
			</tr>
			<tr>
				<td colspan="2">
					<input type="button" value="ОК" style="WIDTH:80px" onclick="Ok()">
					<input type="button" value="Отмена" style="WIDTH:80px" onclick="window.close();">
				</td>
			</tr>

		</table>

		<%RenderClientCode(Response.Output);%>
		<script language="javascript">
	<!--
		function openDetail(idStore)
		{
			var keys=document.URL.split('?')[1];
			var	rez=Kesco.windowShowModalDialog("DistribTran.aspx?Sklad="+idStore+"&"+keys,
					frmXml.documentElement.getAttribute('XmlDetail'),'resizable:1');
			if(rez!=null) doSrvCmd("GetDetail",rez);
		}
		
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
