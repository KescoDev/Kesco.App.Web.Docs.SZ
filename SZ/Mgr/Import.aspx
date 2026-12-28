<%@ Page language="c#" Codebehind="Import.aspx.cs" AutoEventWireup="True" Inherits="SZ.Mgr.Import" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
  <HEAD>
		<title>Import</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
  </HEAD>
	<body MS_POSITIONING="GridLayout">

		<form id="Form1" method="post" runat="server" target="_blank">
			
			<select id="moduleID" name="moduleID" runat="server">
				<option>ВТБ</option>
				<option>Сбербанк</option>
				<option>Сбербанк УФА</option>
				<option>МДМ</option>
				<option>Альфа Банк</option>
			</select>
			<INPUT runat="server" id="file1" type="file" >
			<input   type="submit" value="Загрузить">
		</form>

	</body>
</HTML>


