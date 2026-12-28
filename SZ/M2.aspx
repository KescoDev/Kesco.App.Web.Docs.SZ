<%@ Page language="c#" Codebehind="M2.aspx.cs" AutoEventWireup="True" Inherits="SZ.M2" %>
<%@ Register TagPrefix="X" Namespace="Kesco.Lib.Web.DataObjectModel.Web.Controls" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
  <HEAD>
		<title>M2</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
  </HEAD>
	<body MS_POSITIONING="GridLayout">

		<form id="Form1" method="post" runat="server">
			<X:Select id="sel1" runat="server"></X:Select>
			<X:Select id="sel2" DataSource="<%# this.X %>" runat="server">

			</X:Select>

			<INPUT onpropertychange="switch(event.propertyName){case 'value': alert(this.value); break;}" type="file">
			<INPUT onclick="srv4js('EditFilesList');" type="button" value="Button">
			<table>
				<tr>
					<td>Организация</td>
					<td>
						<select id="org">
							<option style="COLOR:gray" selected>выбрать</option>
							<option>Атэк</option>
							<option>Кеско-М</option>
						</select>
					</td>
				</tr>
				<tr>
					<td>Банк</td>
					<td>
						<select id="bank">
							<option style="COLOR:gray" selected>выбрать</option>
							<option>Атэк</option>
							<option>Кеско-М</option>
						</select>
					</td>
				</tr>

				<tr>
					<td>Валюта</td>
					<td></td>
				</tr>
				<tr>
					<td>Счета</td>
					<td></td>
				</tr>
			</table><asp:DataGrid id="DataGrid1" style="Z-INDEX: 101; LEFT: 272px; POSITION: absolute; TOP: 216px" runat="server" AutoGenerateColumns="False" BorderColor="Gray" BorderWidth="1px" GridLines="Horizontal">
<AlternatingItemStyle BackColor="Wheat">
</AlternatingItemStyle>

<ItemStyle BackColor="Cornsilk">
</ItemStyle>

<Columns>
<asp:TemplateColumn>
<HeaderStyle Width="12px">
</HeaderStyle>

<HeaderTemplate>
							q

						
</HeaderTemplate>

<ItemTemplate>
							we

						
</ItemTemplate>
</asp:TemplateColumn>
<asp:TemplateColumn  ></asp:TemplateColumn>
<asp:TemplateColumn></asp:TemplateColumn>
<asp:TemplateColumn Visible=></asp:TemplateColumn>
</Columns>
			</asp:DataGrid>
		</form>

	</body>
</HTML>
