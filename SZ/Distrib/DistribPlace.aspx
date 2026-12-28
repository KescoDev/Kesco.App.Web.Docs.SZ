<%@ Page language="c#" Codebehind="DistribPlace.aspx.cs" AutoEventWireup="True" Inherits="Distrib.DistribPlace" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Остатки на местах хранения</title>
	</HEAD>
	<body>
		<table width="100%">
			<tr>
				<td width="30%">Владелец ресурса:</td>
				<td width="70%"><cc1:person id="ResourceOwner" ReadOnly="true" Width="100%" CLID="28" runat="server"></cc1:person></td></tr>
			<tr>
				<td>Ресурс:</td>
				<td><cc1:resource id="Resource" ReadOnly="true" Width="100%" runat="server"></cc1:resource></td></tr>
			<tr>
				<td>Единица измерения:</td>
				<td><cc1:unit id="Unit" ReadOnly="true" Width="100%" runat="server"></cc1:unit></td></tr>
			<tr>
				<td colSpan="2">
					<table cellSpacing="0" cellPadding="0" width="100%" border="1">
						<tr align="center">
							<td width="60%">Место хранения</td>
							<td width="20%">Свободно</td>
							<td width="20%">Набор</td></tr>
						<%RenderOstatki(Response.Output);%>
					</table></td></tr>
			<tr>
				<td colSpan="2"><input style="WIDTH: 80px" onclick="Ok()" type="button" value="ОК">
					<input style="WIDTH: 80px" onclick="window.close();" type="button" value="Отмена">
				</td></tr></table>

		<%RenderClientCode(Response.Output);%>
		<script language="javascript">
	<!--
		function openDetail(MesHr,Available)
		{
			var keys=document.URL.split('?')[1];
			var rez=Kesco.windowShowModalDialog("DistribStore.aspx?MesHr="+MesHr+"&Available="+Available+"&"+keys,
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
