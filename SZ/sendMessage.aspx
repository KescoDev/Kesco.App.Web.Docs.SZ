<%@ Page language="c#" Codebehind="sendMessage.aspx.cs" AutoEventWireup="True" Inherits="sz.sendMessagePage" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="own"   Namespace="sz.Controls" Assembly="sz" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" > 
<html>
  <head>
    <title runat="server" id="pageTitle"></title>
    <meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" Content="C#">
    <meta name=vs_defaultClientScript content="JavaScript">
    <meta name=vs_targetSchema content="http://schemas.microsoft.com/intellisense/ie5">
	<script language="JavaScript" src="/styles/script.js" type="text/javascript"></script>
	<style>
		.emp_red { color: red; }
	</style>
  </head>
<body MS_POSITIONING="GridLayout">

<table width="100%" height="100%" cellpadding="2">
	<tr>
		<td valign="top">Кому:</td>
		<td width="100%">
			<table cellpadding="0" cellspacing="0" border="0">
			<tr>
				<td width="100%">
				<cc1:Employee runat="server" id="NewRecepient" width="100%"></cc1:Employee>
				</td>
				<td>
				<own:DistributionListButton runat="server" id="distributionListBtn" />
				</td>
			</tr>
			</table>
			
		</td>
	</tr>
	<tr>
		<td valign="top" colspan="2">Общее сообщение:</td>
	</tr>
	<tr>
		<td width="100%" height="60px" colspan="2">
			<cc1:string runat="server" multiline=true width="100%" height="100%" id="Message"></cc1:string>
		</td>
	</tr>
	<tr>
		<td colspan="2">
			<span style="float: left">Работают с документом(ами)</span>
			<span style="float: right">кол-во/всего</span>
		</td>
	</tr>
	<tr>
		<td width="100%" height="100%" colspan="2" >
			<div id="RecepientsDIV" style="OVERFLOW:auto; HEIGHT:100%;">
			</div>
		</td>
	</tr>
	<tr>
		<td>&nbsp;</td>
		<td style="padding-top: 5px;">
			<input type="button" value="Отправить сообщение" id="btnSignAndSend" runat="server"
				onclick="doSrvCmd('Sign');"
				style="float: left; display: inline; background-color: buttonface; width: 250px;">
			<input type="button" value="Отмена" onclick="DialogPageReturn('', 0);"
				style="float: right; display: inline; width: 100px; background-color: buttonface;">
			<div runat="server" id="warning" style="clear: both; color: red;"><hr size="1" noshade="true" />
				Документы будут подписаны завершающей подписью.
			</div>
			<br>&nbsp;
		</td>
	</tr>
</table>

</body>
</html>
