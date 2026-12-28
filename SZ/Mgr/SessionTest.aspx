<%@ Page language="c#" Codebehind="SessionTest.aspx.cs" AutoEventWireup="True" Inherits="SZ.Mgr.SessionTest" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
  <HEAD>
		<title>SessionTest</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
  </HEAD>
	<body MS_POSITIONING="GridLayout">

		<form id="Form1" method="post" runat="server">
			<%=st.id%>
		</form>
		<a href="javascript:Kesco.windowShowModalDialog('Import.aspx');">Загрузить</a>
	</body>
</HTML>
