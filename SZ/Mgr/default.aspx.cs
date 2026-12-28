using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using System.IO;
using System.Text;


namespace SZ.Mgr
{
	/// <summary>
	/// Summary description for Test.
	/// </summary>
	public partial class Default : V3.Page
	{
		static Column[] columns;
		static Column col1;
		static Column col2;
		static Column col3;
		static Column col4;
		static ColumnNumber colNumber;

		//фабрика для каждого параметра фильтра
		static DateOptionFactory optData;
		static NumberOptionFactory optSumma;
		static EntitiesOptionFactory optPlatelshik;
		static EntitiesOptionFactory optPoluchatel;
		static EntitiesOptionFactory optPoluchatelAccount;
		static EntitiesOptionFactory optContract;
		static EntitiesOptionFactory optEnclsure;
		static OptionFactory[] rootOptions;

		//фабрика для каждоц колонки

		class ColumnNumber:Column
		{
			Default page;
			public override void RenderCellInnerHtml(TextWriter w)
			{
				w.Write(page.row["КодДокумента"]);
			}
			public ColumnNumber(Default page)
			{
				this.page=page;
			}

			
		}
	

		static string[] litFounded = new string[]{"найдена","найдено","найдено"};
		static string[] litRows = new string[]{"запись","записи","записей"};
		static string[] litPages = new string[]{"страница","страницы","страниц"};
		static string GetLit(string[] arr, int n)
		{
			if(n<5||n>20)
			{
				int r = n % 10;
				if(r==1) return arr[0];
				else if (r<5&&r!=0) return arr[1];
			}
			return arr[2];
		}

		
		
		public enum SortTypes
		{
			Ascending,
			Descending
		}
		class SortItem
		{
			SortTypes sortType;
			Column column;

			public  Column Column{get{return column;}}
			public SortTypes SortType{get{return sortType;}set{sortType = value;}}

			public SortItem(Column column)
			{
				this.column=column;
				sortType= SortTypes.Ascending;
			}
		}
		class State
		{
			ArrayList displayOrder;	//выбранные колонки в порядке отображения в гриде
			ArrayList sortOrder;	//порядок сортировки записей, при отображении
			Hashtable optionValues; //значения опций поиска
			ArrayList optionsEnabled; 

			int pageSize;			//количество записей на странице
			int pageIndex;			//текущая страница
			
			DateTime lastChange;	//дата/время внесения изменений (для проверки актуальности выведенных данных) 
			DateTime lastQuery;		//дата/время последнего запроса к БД
			int	rowCount;			//количество записей возвращенных последним запросом
				

			public ArrayList DisplayOrder
			{
				get{return displayOrder;}
			}
			public ArrayList SortOrder
			{
				get{return sortOrder;}
			}

			public Hashtable OptionValues{get{return optionValues;}}
			public ArrayList OptionsEnabled{get{return optionsEnabled;}}

			public int PageSize
			{
				get{return pageSize;}
				set{pageSize=value;}
			}
			public int PageIndex
			{
				get{return pageIndex;}
				set{pageIndex = value;}
			}


			public int RowCount
			{
				get{return rowCount;}
				set
				{
					rowCount=value;
					lastQuery = DateTime.Now;
				}
			}

			public int PageCount
			{
				get
				{
					int pageCount=rowCount/pageSize;
					if(rowCount%pageSize>0) pageCount++;
					return pageCount;
				}
			}

			public DateTime LastChange {get{return lastChange;}}
			public DateTime LastQuery {get{return lastQuery;}}


			public State()
			{
				pageSize = 50;
				pageIndex = 0;
				
				rowCount = 0;
				lastChange = DateTime.Now;
				lastQuery = DateTime.MinValue;
				
				displayOrder=new ArrayList();
				displayOrder.Add(col1);
				displayOrder.Add(col2);


				
				sortOrder = new ArrayList();
				sortOrder.Add(new SortItem(col2));
				sortOrder.Add(new SortItem(col3));

				optionValues = new Hashtable();
				optionsEnabled = new ArrayList();
			}
		}

		State state;
		
		DataRow row;
		
		protected override void V3_Init()
		{
			base.V3_Init ();
			state=(State)Session["state"];
			if(state==null) Session["state"] = state = new State();

			EntitiesOption e=new EntitiesOption();
			e.List.Add(506);
			e.List.Add(1603);
			state.OptionValues.Add(optPlatelshik,e);
			state.OptionsEnabled.Add(optPlatelshik);

			state.OptionValues.Add(optData,new DateOption());
			state.OptionsEnabled.Add(optData);

			state.DisplayOrder.Insert(0,colNumber);

			//colNumber = new Column();

		}
		
		public void RenderFilter(TextWriter w)
		{

		}

		public void RenderOptionsList(TextWriter w)
		{
			bool b;
			w.Write("<table>");
			w.Write("<tr><td><b>Фильтр</b></td></tr>");
			foreach(OptionFactory opt in rootOptions)
			{
				b=state.DisplayOrder.Contains(opt);
				w.Write("<tr>");
				w.Write("<td>");
				if(b) w.Write("<u>");
				w.Write(opt.Name);
				if(b) w.Write("</u>");
				w.Write("</td>");

				w.Write("<td>");
				opt.RenderInputArea(w,(Option)state.OptionValues[opt]);
				w.Write("</td>");
				w.Write("</tr>");
			}
			w.Write("</table>");
		}
		public void RenderColumnsList(TextWriter w)
		{
			bool b;
			w.Write("<table>");
			w.Write("<tr><td><b>все колонки</b></td></tr>");
			foreach(Column col in columns)
			{
				b=state.DisplayOrder.Contains(col);
				w.Write("<tr>");
				w.Write("<td>");
				if(b) w.Write("<u>");
				w.Write(col.Name);
				if(b) w.Write("</u>");
				w.Write("</td>");
				w.Write("</tr>");
			}
			w.Write("</table>");
		}
		public void RenderSortOrderList(TextWriter w)
		{
			w.Write("<table>");
			w.Write("<tr><td colspan=\"2\"><b>порядок сортировки</b></td></tr>");

			foreach(SortItem si in state.SortOrder)
			{
				w.Write("<tr>");
				w.Write("<td>");
				w.Write(si.Column.Name);
				w.Write("</td>");
				w.Write("<td>");
				w.Write(si.SortType==SortTypes.Ascending?"ASC":"DESC");
				w.Write("</td>");
				w.Write("</tr>");
			}
			

			w.Write("</table>");
		}

		public void RenderOptionsEnabled(TextWriter w)
		{
			if(state.OptionsEnabled.Count==0)
			{
				w.Write("без фильтрации");
				return; 
			}
			w.Write("установлен фильтр: ");
			int n=0;
			foreach(OptionFactory opt in state.OptionsEnabled)
			{
				if(n>0) w.Write("; ");
				opt.RenderDescription(w,(Option)state.OptionValues[opt]);
				n++;
			}
		}
		public void RenderGrid(TextWriter w)
		{
			w.Write("<table>");
	
		

			StringBuilder b = new StringBuilder();
			b.Append("SELECT * FROM vwДокументы");

			b.Append(" WHERE");

			b.Append(" КодТипаДокумента IN (2294,2295)");






			b.Append("\n SELECT @@rowcount");
			DataSet ds = new DataSet();

			SqlDataAdapter da = new SqlDataAdapter(b.ToString(),Kesco.Lib.Web.DataObjectModel.Env.Docs.ConnectionString);
			da.Fill(ds,state.PageIndex*state.PageSize,state.PageSize,"docs");
			DataTable dt = ds.Tables[0];
			
			state.RowCount=(int)ds.Tables[1].Rows[0][0];



			w.Write("<tr>");
			w.Write("<td></td>");
			foreach(Column col in state.DisplayOrder)
			{
				w.Write("<td>");
				w.Write(col.Name);
				w.Write("</td>");
			}
			w.Write("</tr>");








			int n=state.PageIndex*state.PageSize;
			for(int i=0;i< dt.Rows.Count;i++)
			{
				row=dt.Rows[i];
				n++;
				w.Write("<tr>");

				w.Write("<td align=\"middle\">{0}</td>",n);
				
				w.Write("<td>");
				w.Write(row["КодДокумента"]);
				w.Write("</td>");
				
				w.Write("</tr>");
			}



			w.Write("</table>");
		}

		
		
		
		

		
		static Default()
		{
			
			
			//colNumber = new ColumnNumber();
			//colNumber.Name="Номер";
			
			
			col1=new Column();
			col1.Name="Плательщик";
			col2=new Column();
			col2.Name="Получатель";
			col3=new Column();
			col3.Name="Счет получателя";
			col4=new Column();
			col4.Name="Банк получателя";
			
			columns = new Column[]{colNumber,col1,col2,col3,col4};


			optPlatelshik = new EntitiesOptionFactory();
			optPlatelshik.Name = "Плательщик";
			optPlatelshik.renderer = new Kesco.Lib.Web.DataObjectModel.Web.V3.PersonRenderer();
			


			optPoluchatel = new EntitiesOptionFactory();
			optPoluchatel.Name = "Получатель";
			
			optPoluchatelAccount = new EntitiesOptionFactory();
			optPoluchatelAccount.Name = "Счет получателя";
			
			
			optContract = new EntitiesOptionFactory();
			optContract.Name = "Договор";
			optEnclsure = new EntitiesOptionFactory();
			optEnclsure.Name = "Приложение";
			optSumma = new NumberOptionFactory();
			optSumma.Name = "Сумма";
			optData = new DateOptionFactory();
			optData.Name="Дата";

			rootOptions= new OptionFactory[]{optData,optSumma,optPlatelshik,optPoluchatel,optContract};


		}
		
		
	}
}
