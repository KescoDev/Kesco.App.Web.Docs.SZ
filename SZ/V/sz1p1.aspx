<%@ Page language="c#" Codebehind="sz1p1.aspx.cs" AutoEventWireup="True" Inherits="docs.SZ.sz1p1" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
  <HEAD>
		<title><%RenderTitle(Response.Output);%></title>
	 </HEAD>
	<body style="background-color:white;margin:10px;">
		<STYLE >
					.GRB { BORDER-LEFT-COLOR: gray; BORDER-BOTTOM-COLOR: gray; BORDER-TOP-STYLE: solid; BORDER-TOP-COLOR: gray; BORDER-RIGHT-STYLE: solid; BORDER-LEFT-STYLE: solid; BORDER-RIGHT-COLOR: gray; BORDER-BOTTOM-STYLE: solid }
					BODY { FONT-SIZE: 8pt; FONT-FAMILY: Verdana }
					TABLE { FONT-SIZE: 8pt; FONT-FAMILY: Verdana }
					.BL {BORDER-LEFT: gray 1px solid}
					.BT {BORDER-TOP: gray 1px solid}
					.BR {BORDER-RIGHT: gray 1px solid}
					.BB {BORDER-BOTTOM: gray 1px solid}
					
					.PT10 {PADDING-TOP: 6px}
					.PT20 {PADDING-TOP: 12px}
					.PB10 {PADDING-BOTTOM: 6px}
					.PB20 {PADDING-BOTTOM: 12px}
					
					.F0 {FONT-SIZE: 10pt;FONT-FAMILY: 'Verdana'}
					.F1 {FONT-SIZE: 11pt; FONT-FAMILY: 'Arial Black'}
					.F2 {FONT-WEIGHT: bold; FONT-SIZE: 13pt; FONT-FAMILY: Arial}
					
		
		.docHeader {FONT-SIZE: 11pt;TEXT-ALIGN: center;}
		.docHeaderNumber {FONT-WEIGHT: bold;}
		td		{FONT-SIZE: 9pt;}
		.signs  {FONT-SIZE: 9pt;}
		.edited {FONT-WEIGHT: bold;}
		</STYLE>		

<%RenderHeader(Response.Output);%>				
<br>
<br>		
<%RenderSigns(Response.Output);%>
<br>			
<br>			
<br>
<br>
<!--BORDER-TOP-STYLE: #eeeeee 1px solid; BORDER-RIGHT-STYLE: #eeeeee 1px solid; BORDER-BOTTOM-STYLE: #eeeeee 1px solid	-->		
			<TABLE id="Table1"  cellSpacing="0" cellPadding="4" width="100%" border="0"  style="BORDER-COLLAPSE: collapse">
				<TR>
					<TD valign=middle class="F0 BT BL PT10 PB10">Срок оплаты</TD>
					<TD valign=middle class="F1 BT BL BR  PT10 PB10">
						<%RenderFieldValue(Response.Output,sz.DataPlatezhaField);%>
					</TD>
				</TR>
				
				
				<TR>
					<TD class="F0 BL BT PT10">Сумма платежа</TD>
					<TD class="F1 BR BL BT PT10 ">
						<%RenderFieldValue(Response.Output,sz.SummaField);%>
						<span><%RenderResourceValue(Response.Output,sz._Valyuta, null);%></span>
					</TD>
				</TR>
				<TR>
					<TD class="F0 BT BL PT10 PB20 ">Валюта платежа</TD>
					<TD class="F1 BT BL BR PT10 PB20 ">рубль</TD>
				</TR>
				<TR>
					<TD class="F0 BT BL PT20 PB10">Плательщик</TD>
					<TD class="F2 BT BL BR PT20 PB10">
						<%RenderFieldValue(Response.Output,sz.PlatelschikField);%>
					</TD>
				</TR>
				<TR>
					<TD  class="F0 BT BL PT10 PB20">Получатель</TD>
					<TD  class="F2 BT BR BL PT10 PB20">
						<%RenderFieldValue(Response.Output,sz.PoluchatelField);%>
					</TD>
				</TR>
				<TR>
					<TD  class="F0 BT BL PT20">Договор</TD>
					<TD  class="F0 BT BR BL PT20">
						<%RenderFieldValue(Response.Output,sz.DogovorField);%>
					</TD>
				</TR>
				<TR>
					<TD  vAlign="top" width="170" class="F0 BT BL PB20" >Документ-основание (счет, приложение к 
						договору и т.п.)</TD>
					<TD  vAlign="top" class="F0 BT BL BR PB20">
						<%RenderFieldValue(Response.Output,sz.DokumentyOsnovaniyaField);%>
					</TD>
				</TR>
				<%RenderNdsRow(Response.Output);%>
				<%RenderBudgetRow(Response.Output);%>
				<TR>
					<TD class="F0 BT BL BB PB20">Описание</TD>
					<TD class="F0 BT BL BB BR PB20"><b><%=doc._Description%></b></TD>
				</TR>
			</TABLE>
			
			<%RenderBarCode(Response.Output);%>
	</body>
</HTML>
