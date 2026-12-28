using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.IO;
using System.Collections.Specialized;
using Kesco.Lib.Web.Corporate;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Web.V4;

namespace sz.Controls
{
	/// <summary>
	/// Summary description for IntervalDatePicker.
	/// </summary>
	public class IntervalDatePicker :  Control, ICliendCommandProcessor
	{

		public const int CT_RANGE = 0;
		public const int CT_EQ = 1;
		public const int CT_LTE = 2;
		public const int CT_GTE = 3;
			
		#region Constants

		private const string idTag = "[CID]";
		private const string labelPeriodTag = "[L_PERIOD]";
		private const string labelFromTag = "[L_FROM]";
		private const string labelToTag = "[L_TO]";
		private const string ctrlDateFromTag = "[C_DATEFROM]";
		private const string ctrlDateToTag = "[C_DATETO]";
		private const string ctrlPeriodTag = "[C_PERIODSELECT]";
		private const string listenerTag = "[LISTENER]";

		#endregion

		#region Private Members

		protected V3.Page page = null;

		protected V3.List conditionType;
		protected V3.Date dateFrom;
		protected V3.Date dateTo;

		protected string lPeriod;
		protected string lFrom;
		protected string lTo;
		protected int listenerPos;

		private System.Resources.ResourceManager resx = new System.Resources.ResourceManager(
				"sz.Controls.Resources.Container", 
				System.Reflection.Assembly.GetExecutingAssembly()
			);

		#endregion

		public event EventHandler ValueChanged;

		public new V3.Page Page
		{
			get
			{
				if (page == null) 
					page = (V3.Page) System.Web.HttpContext.Current.Handler;

				return page;
			}
		}

		public V3.Date DateFrom 
		{
			get { return dateFrom; }
		}

		public V3.Date DateTo
		{
			get { return dateTo; }
		}

		public V3.List ConditionType
		{
			get { return conditionType; }
		}

		public IntervalDatePicker() : base()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		protected void InvokeValueChangedEvent()
		{
			AdjustConditionType();
			if (ValueChanged != null)
			{
				ValueChanged(this, null);
			}
		}


		protected virtual string RenderHtml()
		{
			System.Reflection.Assembly currentAsm = System.Reflection.Assembly.GetExecutingAssembly();
			StreamReader reader = new StreamReader(
					currentAsm.GetManifestResourceStream("sz.Controls.Resources.IntervalDatePickerTemplate.htm")
				);
			String sourceContent = reader.ReadToEnd();

			sourceContent = sourceContent.Replace(idTag, ID);
			sourceContent = sourceContent.Replace("[C_DateCell_Display]", conditionType.ValueIsUndefined?"none":"block");
			
			sourceContent = sourceContent.Replace(labelPeriodTag, resx.GetString("lPeriod"));
			sourceContent = sourceContent.Replace(labelFromTag, resx.GetString("Interval_From"));
			sourceContent = sourceContent.Replace(labelToTag, resx.GetString("Interval_To"));
			sourceContent = sourceContent.Replace(listenerTag, listenerPos.ToString());

			TextWriter stringPeriodTypeWriter = new StringWriter();
			HtmlTextWriter periodTypeWriter = new HtmlTextWriter(stringPeriodTypeWriter);
			conditionType.Render(periodTypeWriter);
			sourceContent = sourceContent.Replace(ctrlPeriodTag, stringPeriodTypeWriter.ToString());

			TextWriter stringDateToWriter = new StringWriter();
			HtmlTextWriter dateToWriter = new HtmlTextWriter(stringDateToWriter);
			dateTo.Render(dateToWriter);
			sourceContent = sourceContent.Replace(ctrlDateToTag, stringDateToWriter.ToString());

			TextWriter stringDateFromWriter = new StringWriter();
			HtmlTextWriter dateFromWriter = new HtmlTextWriter(stringDateFromWriter);
			dateFrom.Render(dateFromWriter);
			sourceContent = sourceContent.Replace(ctrlDateFromTag, stringDateFromWriter.ToString());

			sourceContent = sourceContent.Replace("\n", "").Replace("\r", "").Replace("\t", "");

			return sourceContent;
		}

		protected override void Render(HtmlTextWriter output)
		{
			output.Write(RenderHtml());
		}

		protected override void OnInit(EventArgs e)
		{
			#region Ћокализаци€ контрола

			// OnInit дл€ контрола срабатывает раньше аналогичного событи€ страницы. ѕоэтому культуру задаем здесь.
			ContextParams p = new ContextParams();

			if( p._CurrentEmployee.Length > 0 && !p.CurrentEmployee.Unavailable )
				Thread.CurrentThread.CurrentUICulture = new CultureInfo( p.CurrentEmployee._Language );

			#endregion

			if(!Page.listeners.Contains(this)) Page.listeners.Add(this);
			listenerPos = Page.listeners.IndexOf(this);

			base.OnInit(e);

			conditionType = new V3.List();
			conditionType.Page = page;
			conditionType.Width = new System.Web.UI.WebControls.Unit("180");
			conditionType.ID = "conditionType"+ID;
			Page.v3Controls.Add(conditionType.ID, conditionType);

			dateFrom = new V3.Date();
			dateFrom.Page = page;
			dateFrom.Width = new System.Web.UI.WebControls.Unit("100%");
			dateFrom.ID = "dateFrom"+ID;
			Page.v3Controls.Add(dateFrom.ID, dateFrom);

			dateTo = new V3.Date();
			dateTo.Page = page;
			dateTo.Width = new System.Web.UI.WebControls.Unit("100%");
			dateTo.ID = "dateTo"+ID;
			Page.v3Controls.Add(dateTo.ID, dateTo);

			dateFrom.V3EV_Changed += new V3.ChangedEventHandler(DateFrom_V3EV_Changed);
			dateTo.V3EV_Changed += new V3.ChangedEventHandler(DateTo_V3EV_Changed);
			conditionType.V3EV_Changed += new V3.ChangedEventHandler(conditionType_V3EV_Changed);

			if(!System.Web.HttpContext.Current.Request.HttpMethod.Equals( "POST" ))
				SetConditionTypes();
		}

		protected virtual void SetConditionTypes() 
		{
			if (conditionType.Items.Count == 0) 
			{
				conditionType.Items.Add(CT_EQ.ToString(), resx.GetString("IntervalCondition_Equals"));
				conditionType.Items.Add(CT_LTE.ToString(), resx.GetString("IntervalCondition_LessOrEquals"));
				conditionType.Items.Add(CT_GTE.ToString(), resx.GetString("IntervalCondition_GreaterOrEquals"));
				conditionType.Items.Add(CT_RANGE.ToString(), resx.GetString("IntervalCondition_Interval"));
				conditionType.Items.Add((-CT_EQ).ToString(), resx.GetString("IntervalCondition_EqualsToCurrentDate"));
				conditionType.Items.Add((-CT_LTE).ToString(), resx.GetString("IntervalCondition_LessOrEqualsToCurrentDate"));
				conditionType.Items.Add((-CT_GTE).ToString(), resx.GetString("IntervalCondition_GreaterOrEqualsToCurrentDate"));
			}
		}

		public void ProcessClientCommand(string name)
		{
			string nextCommand = ID+"_next";
			string prevCommand = ID+"_prev";

			if (name.Equals(nextCommand)) {
					DoDateNext();
			} else if (name.Equals(prevCommand)) {
					DoDatePrev();
			}
		}

		protected virtual void AdjustConditionType() 
		{
			int conditionTypeValue = Math.Abs(conditionType.ValueInt);
			DateTime today = DateTime.Today;
			if (conditionTypeValue != CT_RANGE)
			{
				if ((conditionTypeValue == CT_EQ || conditionTypeValue == CT_LTE) && !dateTo.ValueIsUndefined && dateTo.ValueDateTime == today)
					conditionType.ValueInt = -conditionTypeValue;
				else if (conditionTypeValue == CT_GTE && !dateFrom.ValueIsUndefined && dateFrom.ValueDateTime == today)
					conditionType.ValueInt = -conditionTypeValue;
				else conditionType.ValueInt = conditionTypeValue;
			}

		}

		protected virtual void DoDateNext()
		{

			int conditionTypeValue = Math.Abs(conditionType.ValueInt);

			if (conditionTypeValue == CT_EQ || conditionTypeValue == CT_LTE || conditionTypeValue == CT_RANGE) 
			{
				if (!dateTo.ValueIsUndefined)
					dateTo.ValueDateTime = dateTo.ValueDateTime.AddDays(1);
			} 
			else 
			{
				if (!dateFrom.ValueIsUndefined)
					dateFrom.ValueDateTime = dateFrom.ValueDateTime.AddDays(1);
			}

			InvokeValueChangedEvent();

		}

		protected virtual void DoDatePrev()
		{
			int conditionTypeValue = Math.Abs(conditionType.ValueInt);

			if (conditionTypeValue == CT_EQ || conditionTypeValue == CT_LTE) 
			{
				if (!dateTo.ValueIsUndefined)
					dateTo.ValueDateTime = dateTo.ValueDateTime.AddDays(-1);

			} 
			else 
			{
				if (!dateFrom.ValueIsUndefined)
					dateFrom.ValueDateTime = dateFrom.ValueDateTime.AddDays(-1);
			}

			InvokeValueChangedEvent();
		}

		private void conditionType_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			
			conditionTypeChange();

			if (!conditionType.ValueIsUndefined)
				InvokeValueChangedEvent();
		}

		private void conditionTypeChangeHTMLJS()
		{
			string displayDateFrom = "none";
			string displayDateFromLabel = "none";
			string displayDateTo = "none";
			string displayDateToLabel = "none";

			if (conditionType.ValueIsUndefined) {
				
				Page.JS.Write(@"
						document.getElementById('{0}_dateCell').style.display='none';
					", ID);

			} else {

				int conditionTypeValue = Math.Abs(conditionType.ValueInt);
				switch (conditionTypeValue) 
				{
					case 1: // equals
						displayDateTo = "block";
						break;
					case 2: // lte
						displayDateTo = "block";
						displayDateToLabel = "block";
						break;
					case 3: // gte
						displayDateFrom = "block";
						displayDateFromLabel = "block";
						break;
					default: // interval
						displayDateTo = "block";
						displayDateToLabel = "block";
						displayDateFrom = "block";
						displayDateFromLabel = "block";
						break;
				}
			} 

			Page.JS.Write(@"
						document.getElementById('{0}_DateFromLabel').style.display='{1}';
						document.getElementById('{0}_DateFrom').style.display='{2}';
						document.getElementById('{0}_DateToLabel').style.display='{3}';
						document.getElementById('{0}_DateTo').style.display='{4}';
						document.getElementById('{0}_dateCell').style.display='block';
					", ID, 
					displayDateFromLabel, 
					displayDateFrom, 
					displayDateToLabel, 
					displayDateTo 
				);

		}

		protected virtual void conditionTypeChange() 
		{
			conditionTypeChangeHTMLJS();

			int conditionTypeValue = conditionType.ValueInt;

			DateTime sourceDate = DateTime.Today;

			if (conditionTypeValue < CT_RANGE) {
				
				conditionTypeValue = Math.Abs(conditionTypeValue);

				if (conditionTypeValue == CT_EQ || conditionTypeValue == CT_LTE)
					dateTo.ValueDateTime = sourceDate;

				if (conditionTypeValue == CT_GTE)
					dateFrom.ValueDateTime = sourceDate;

			}
			
			switch (conditionTypeValue) 
			{
				case CT_EQ: // equals
					break;
				case CT_LTE: // less or equals
					dateFrom.ValueSetUndefined(); 
					break;
				case CT_GTE: // greater or equals
					dateTo.ValueSetUndefined(); 
					break;
				default: // интервал
					if (dateFrom.ValueIsUndefined) // начало мес€ца
					{
						sourceDate = (dateTo.ValueIsUndefined)?sourceDate:dateTo.ValueDateTime;
						dateFrom.ValueDateTime = sourceDate.AddDays(1 - sourceDate.Day);
					}
					if (dateTo.ValueIsUndefined) // конец мес€ца
					{
						sourceDate = (dateFrom.ValueIsUndefined)?sourceDate:dateFrom.ValueDateTime;
						dateTo.ValueDateTime = sourceDate.AddDays(1-sourceDate.Day).AddMonths(1).AddDays(-1);
					}
					break;
			}
		}

		#region Event Handlers

		private void DateFrom_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (!dateTo.ValueIsUndefined && !dateFrom.ValueIsUndefined)
				if (dateFrom.ValueDateTime > dateTo.ValueDateTime) dateTo.ValueDateTime = dateFrom.ValueDateTime;

			conditionTypeChangeHTMLJS();
			InvokeValueChangedEvent();
		}

		private void DateTo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			
			if (!dateTo.ValueIsUndefined && !dateFrom.ValueIsUndefined)
				if (dateFrom.ValueDateTime > dateTo.ValueDateTime) dateFrom.ValueDateTime = dateTo.ValueDateTime;

			conditionTypeChangeHTMLJS();
			InvokeValueChangedEvent();
		}

		#endregion
	}
}
