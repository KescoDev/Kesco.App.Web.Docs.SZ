using System.IO;
using System.Globalization;
using System.Collections;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.SZ;


namespace docs.SZ
{
	public partial class sz1p1 : DocPage
	{
		public SZ1_ sz;
		
		protected override void V3_Init()
		{
			base.V3_Init ();
			sz = new SZ1_(EntityID.ToString());
			IsPrintVersion=true;
		}

		protected void RenderPositions(TextWriter w, SZ_.Position[] positions)
		{
			if (positions.Length == 1 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(positions[0]._Sum) == sz.Summa)
				w.Write(positions[0].Nds._Name);
			else
			{
				w.Write(
					@"<table class='grid8' width='100%' cellpadding=0 cellspacing=0 border=1 style='important;border-collapse:collapse;color:#91887A;border-color:#91887A;BORDER-TOP-WIDTH: 0px;BORDER-BOTTOM-WIDTH: 0px;");
				w.Write(@"BORDER-LEFT-WIDTH: 0px;'>");
				w.Write("<tr style='height:20px;'>");
				
				string textSumWithVat = ResourceAccessor.GetResourceString("NTF", "SumWithVAT", string.Empty);
				string textVatSum = ResourceAccessor.GetResourceString("NTF", "VATSum", string.Empty);

			    w.Write(
				    string.Format(@"<td align=""center"">{0}</td>", ResourceAccessor.GetResourceString("NTF", "VAT", string.Empty)));

			    if (sz.Valyuta == null || sz.Valyuta._Oklt == "RUB")
				    w.Write(string.Format(@"<td align=""center"">{1}</td>
				    <td align=""center"">{0}</td>", textSumWithVat, textVatSum));
			    else
			    {
				    string textCurrency = ResourceAccessor.GetResourceString("NTF", "Currency", string.Empty);
				    string textRouble = ResourceAccessor.GetResourceString("NTF", "Ruble", string.Empty);
				    w.Write(string.Format(@"<td align=""center"">{0}({1})</td>
						    <td align=""center"">{0}({2})</td>", textSumWithVat, textCurrency, textRouble));
				    if (sz._ConvertType != "2")
					    w.Write(string.Format(@"<td align=""center"">{0}</td>", ResourceAccessor.GetResourceString("NTF", "PresumableVATSumValue", string.Empty)));

			    }

			    w.Write("</tr>");


			    NumberFormatInfo nfiDouble = (NumberFormatInfo) NumberFormatInfo.CurrentInfo.Clone();
			    nfiDouble.CurrencySymbol = "";
			    nfiDouble.CurrencyDecimalDigits = 0;

			    // рендерим позиции таблицы
			    SortedList list = new SortedList();
			    foreach (SZ_.Position pos in positions)
				    if (!list.Contains(pos._Order))
					    list.Add(pos._Order, pos);
			    for(int i = 0; i < list.Count; i++)
			    {
				    SZ_.Position pos = list.GetByIndex(i) as SZ_.Position;
				    w.Write("<tr style='height:24px;'>");
				    
				    // столбец "НДС"
				    w.Write("<td align='center' nowrap>");
				    if (pos._Nds.Length > 0 && !pos.Nds.Unavailable)
					    w.Write(pos.Nds._Name);
				    w.Write("</td>");

				    if (sz.Valyuta != null && sz.Valyuta._Oklt != "RUB")
				    {
					    // столбец "Сумма с НДС(валюта)"
					    w.Write("<td align='center'>");
					    RenderNumber(w, pos._Sum, (sz._Valyuta.Length > 0) ? sz.SummaField.DecimalScale : 2, 4, " ");
					    w.Write("</td>");
				    }

				    if (sz.Valyuta != null && sz.Valyuta._Oklt != "RUB")
				    {
					    RenderSumWithVATRub(w, pos);

					    if (sz._ConvertType != "2")
					    {
						    V2.StavkaNds stavka = new V2.StavkaNds(pos._Nds);
						    decimal ndsFromTotal =
							    Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(
							    stavka.GetNdsFromTotal(Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(sz.ConvertSummaToRUR(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum), sz.DataPlatezha), 0)));
						    // столбец "Предположительное значение НДС"
						    w.Write("<td align='center' nowrap>");
						    // да простят меня люди за хардкод
						    if (pos.Nds._Name != "не облагается" && pos.Nds._Name != "0 %" && ndsFromTotal == 0)
							    w.Write(string.Format("<span style='color:red'>{0}</span>", ResourceAccessor.GetResourceString("NTF", "CalculationImpossible", string.Empty)));
						    else
							    RenderNumber(w, ndsFromTotal.ToString("N"), (sz._Valyuta.Length > 0) ? sz.SummaField.DecimalScale : 2, 4, " ");
						    w.Write("</td>");
					    }
				    }
				    else
				    {
					    // столбец "Сумма НДС"
					    w.Write("<td align='center' nowrap>");
					    RenderNumber(w, pos._SumNds, (sz._Valyuta.Length > 0) ? sz.SummaField.DecimalScale : 2, 4, " ");
					    w.Write("</td>");

					    RenderSumWithVATRub(w, pos);
				    }
				    w.Write("</tr>");
			    }
			    w.Write(@"</table>");
			}
		}

		private void RenderSumWithVATRub(TextWriter w, SZ_.Position pos)
		{
			// столбец "Сумма с НДС(рубли)"
			w.Write("<td align='center' nowrap>");
			if (pos.Nds._Name != "не облагается" && pos.Nds._Name != "0 %" &&
				sz.ConvertSummaToRUR(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum), sz.DataPlatezha) == 0)
				w.Write(string.Format("<span style='color:red'>{0}</span>", ResourceAccessor.GetResourceString("NTF", "CalculationImpossible", string.Empty)));
			else
				RenderNumber(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(sz.ConvertSummaToRUR(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(pos._Sum), sz.DataPlatezha), 0),
					(sz._Valyuta.Length > 0) ? sz.SummaField.DecimalScale : 2, 4, " ");
		}

		/// <summary>
		/// Отрисовка таблицы "Детали НДС"
		/// </summary>
		protected void RenderNdsRow(TextWriter w)
		{
			SZ_.Position[] positions = (SZ_.Position[]) sz.Positions.ToArray(typeof (SZ_.Position));

			if (positions == null || positions.Length == 0)
				return;

			w.Write("<TR>");
			w.Write("<TD class=\"F0 BT BL PB10\">{0}</TD>", positions.Length == 1 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(positions[0]._Sum) == sz.Summa ? "Ставка НДС" : "Детали НДС");
			w.Write("<TD class=\"F0 BT BL BR PB10\">");
			RenderPositions(w, positions);
			w.Write("</TD>");
			w.Write("</TR>");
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
