using System;
using System.IO;
using System.Globalization;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;

namespace docs.SZ
{
	/// <summary>
	/// Summary description for p1.
	/// </summary>
	public partial class sz3p1 : V3.DocPage
	{
		public V2.Docs.SZ.SZ3_ sz;
		
		protected override void V3_Init()
		{
			base.V3_Init ();
			sz = new V2.Docs.SZ.SZ3_(EntityID.ToString());
			IsPrintVersion=true;
		}

		protected void RenderBudgetPositions(System.IO.TextWriter w, BudgetPosition[] positions)
		{
			if (positions.Length == 1)
				w.Write(positions[0].Budget._Name);
			else
			{
				w.Write(
					@"<table class='grid8' width='100%' cellpadding=0 cellspacing=0 border=1 style='important;border-collapse:collapse;color:#91887A;border-color:#91887A;BORDER-TOP-WIDTH: 0px;BORDER-BOTTOM-WIDTH: 0px;");
				w.Write(@"BORDER-LEFT-WIDTH: 0px;'>");	
				w.Write("<tr style='height:20px;'>");

				string sumLabelText = ResourceAccessor.GetResourceString("NTF", "Sum", string.Empty);
				string budgetLabelText = ResourceAccessor.GetResourceString("NTF", "Budget", string.Empty);

				w.Write(
					string.Format(@"<td align=""center"" style=""width:180px"">{0}</td>", sumLabelText));
				w.Write(
					string.Format(@"<td align=""center"">{0}</td>", budgetLabelText));
				w.Write("</tr>");

				// рендерим позиции таблицы
				System.Collections.SortedList list = new SortedList();
				foreach (BudgetPosition pos in positions)
					list.Add(pos._Order, pos);
				for(int i = 0; i < list.Count; i++)
				{
					BudgetPosition pos = list.GetByIndex(i) as BudgetPosition;
					w.Write("<tr style='height:24px;'>");
					// столбец "Сумма"
					w.Write("<td align='center' nowrap>");
					if (pos._Sum.Length > 0)
						RenderNumber(w, pos._Sum, (sz._Valyuta.Length > 0) ? sz.SummaField.DecimalScale : 2, 4, " ");
					w.Write("</td>");

					// столбец "Статья бюджета"
					w.Write("<td align='left' nowrap>");
					if (pos._Budget.Length > 0 && !pos.Budget.Unavailable)
						w.Write(pos.Budget._Name);
					w.Write("</td>");
					w.Write("</tr>");
				}
				w.Write(@"</table>");
			}
		}

		protected void RenderBudgetRow(System.IO.TextWriter w)
		{
			BudgetPosition[] positions = (BudgetPosition[]) sz.BudgetPositions.ToArray(typeof (BudgetPosition));

			if (positions == null || positions.Length == 0)
				return;

			w.Write("<TR>");
			w.Write("<TD class=\"F0 BT BL PB10\">{0}</TD>", (positions.Length == 1 ? "Статья бюджета" : "Позиции по бюджету"));
			w.Write("<TD class=\"F0 BT BL BR PB10\">");
			RenderBudgetPositions(w, positions);
			w.Write("</TD>");
			w.Write("</TR>");
		}

		
	}
}
