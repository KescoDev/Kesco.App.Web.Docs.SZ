<%@ Page language="c#" Codebehind="menu.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.menu" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" > 

<html>
  <head>
    <title>menu</title>
    <meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
    <meta name="CODE_LANGUAGE" Content="C#">
    <meta name=vs_defaultClientScript content="JavaScript">
    <meta name=vs_targetSchema content="http://schemas.microsoft.com/intellisense/ie5">
  </head>
  <body MS_POSITIONING="GridLayout">
	<a href="master.aspx">Создать новую служебную записку</a><br>
	
    <form id="Form1" method="post" runat="server">
	<%
	Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc doc;
	for(int i=0; i<maxRecords;i++){
	doc = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(MyContext,ids[i]);
	
	%>
	<a href="<%=doc.DocType._Url+"?id="+doc.ID%>"><%=doc.FullName%></a><br>
	
	<%}%>
		<%=GetClientCode()%>
	

     </form>
	
  </body>
</html>
