<%@ Page language="c#" Codebehind="default.aspx.cs" AutoEventWireup="True" Inherits="SZ.Mgr.Default" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Test</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	</HEAD>
	<body MS_POSITIONING="GridLayout">

		<form id="Form1" method="post" runat="server">&nbsp;
			
			<table>
			<tr>
			<td valign="top">
			<%RenderOptionsList(Response.Output);%>
			<%RenderColumnsList(Response.Output);%>
			<%RenderSortOrderList(Response.Output);%>
			</td>
			<td valign="top">
			<%RenderOptionsEnabled(Response.Output);%>
			<%RenderGrid(Response.Output);%>
			<%RenderStatus(Response.Output);%>
			</td>
			</tr>
			</table>
		</form>

	</body>
</HTML>
