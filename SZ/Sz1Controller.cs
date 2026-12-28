using System;
using System.Collections;
using System.IO;
using System.Text;
using Kesco.Lib.Web.DBManager;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using System.Data;


namespace docs.SZ
{
	public class Sz1Controller:Controller
	{
		public class QueryTable
		{
			public string name;
			public string alias;

		}
		public class QueryBuilder
		{
			int top=int.MaxValue;
			StringBuilder b;
			
			public void SetTop(int top)
			{
				this.top=top;
			}
			
			
			public void AddField(string filed, string alias)
			{
			}

			public void RenderSelect()
			{
				b.Append("SELECT");


			}
			public override string ToString()
			{
				return b.ToString();
			}

			public QueryBuilder():this(new StringBuilder()){}
			public QueryBuilder(StringBuilder b)
			{
				this.b=b;
			}
		}
		
		public class DocsQueryBuilder:V2.Docs.DsoDoc
		{
			protected override void RenderSqlSelectClause()
			{
				w.Write("SELECT");
				if(maxRecords>0) w.Write(" TOP {0}",startRecord+maxRecords);
				w.Write(@"
КодДокумента, Т.ТипДокумента Тип, НомерДокумента, ДатаДокумента, Т.ТипДокумента
FROM vwДокументы T0 (nolock) INNER JOIN ТипыДокументов  Т ON T0.КодТипаДокумента = Т.КодТипаДокумента");
			}
			
		
		}
		
		public class LinkedDoc
		{
			protected Sz1Controller controller;
			protected int id;
			
			
			protected LinkedDoc dogovor;	 //
			protected ArrayList prilozhenia = new ArrayList(); //
		
			
			public void AddPrilozhenie(LinkedDoc prilozhenie)
			{
				prilozhenia.Add(prilozhenie);
				prilozhenie.dogovor=this;
			}
			
			
			
			string name;
			protected bool unavailable=false;		//недоступен
			protected bool dataUnavailable=false;	//не имеет электронной формы
			protected bool notSigned=false;		//не подписан
			protected bool notFinished=false;		//не выполнен

			public virtual void Remove()
			{
				controller.linkedDocs.Remove(this);
			}
			protected virtual void Init(DataRow row)
			{
				name=(string)row["ТипДокумента"];
				string s = (string)row["НомерДокумента"];
				if(s.Length>0) name+=" №"+s;
				if(!row.IsNull("ДатаДокумента"))
					name+=" от "+((DateTime)row["ДатаДокумента"]).ToString("dd.MM.yyyy");
				if(row.IsNull("КодДокумента")) dataUnavailable=true;
				if(row.IsNull("Подпись")) {notSigned=true; notFinished=true;}
				else if(Sz1Controller.byte0.Equals(row["Подпись"])) {notFinished=true;}
			}
			public string GetName()
			{
				return name;
			}
			
			public int GetID(){return id;}
			public string GetForeColor()
			{
				return controller.linkedDocs.Contains(this)?"black":"gray";
			}
			public virtual void BuildLinkedDocsGraph()
			{
				
			}

			public static LinkedDoc Create(Sz1Controller controller, int id)
			{
				DataRow row = null;
				LinkedDoc doc;
				DataTable dt = new DataTable();
				StringBuilder b = new StringBuilder();
				b.Append(@"
SELECT 

Т.КодТипаДокумента,
Т.ТипДокумента,
Д.НомерДокумента,
Д.ДатаДокумента,
Д.КодДокумента Данные,	--null, если нет данных
(SELECT MAX(ТипПодписи)  FROM ПодписиДокументов П WHERE Д.КодДокумента=П.КодДокумента) Подпись,
(SELECT 1 FROM ТипыДокументов WHERE КодТипаДокумента=2039 AND L<=Т.L AND Т.R<=R) Договор,
*

FROM vwДокументыДокументыДанные Д (nolock) INNER JOIN
ТипыДокументов Т ON Д.КодТипаДокумента = Т.КодТипаДокумента 
WHERE Д._КодДокумента="+id);
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(b.ToString(),dt);
				
				if(dt.Rows.Count==1) row = dt.Rows[0];

				
				
				if(row==null) doc = new LinkedDoc();
				else
				{
					int t=(int)row["КодТипаДокумента"];
					if(!row.IsNull("Договор")) doc=new LinkedDogovor(); //Договор (2039 и все потомки)
					else if(t==2324) doc=new LinkedPrilozhenie();	//Приложение к договору (2324)
					else if(t==2078||t==2145) doc=new LinkedRealization();  //Реализация (акт усл 2078,ттн 2145)
					else if(t==2070||t==2071) doc=new LinkedSchet4Realization(); //Счет-фактура, инвойс
					else if(t==2283||t==2284) doc=new LinkedSchet(); //Счет-предоплата, инвойс-пформа
					else if(t==2166) doc=new LinkedPasportSdelki();													 //Паспорт-сделки
					else doc = new LinkedDoc();
				}
				
				doc.id=id;
				doc.controller=controller;
				
				if(row!=null)
				{
					doc.Init(row);
				}
				else
				{
					doc.name="#"+id;
					doc.unavailable=true;
				}
				return doc;
			}
			protected LinkedDoc()
			{
			}
		}
		
		public class LinkedDogovor:LinkedDoc
		{
			protected bool notValid=false; //не действует на дату оплаты
		
			public override void Remove()
			{
				foreach(LinkedDoc lnk in prilozhenia) lnk.Remove();
				base.Remove();
			}
			public override void BuildLinkedDocsGraph()
			{
				controller.dogovor=this;
				

				//находим договор
				StringBuilder b = new StringBuilder();
				b.AppendFormat(@"
SELECT КодДокументаОснования 
FROM vwСвязиДокументов (nolock)
WHERE КодДокументаВытекающего={0} AND КодПоляДокумента=677
",id);
				
				using(IDataReader r = Kesco.Lib.Web.DataObjectModel.Env.Docs.GetReader(b.ToString()))
					while(r.Read())
						controller.AddLinkedDocsAll(r.GetInt32(0)).AddPrilozhenie(this);
					
			}
		}
		public class LinkedPrilozhenie:LinkedDogovor
		{
			public override void BuildLinkedDocsGraph()
			{
				
				//находим договор
				StringBuilder b = new StringBuilder();
				b.AppendFormat(@"
SELECT КодДокументаОснования 
FROM vwСвязиДокументов
WHERE КодДокументаВытекающего={0} AND КодПоляДокумента=677
",id);
				
				using(IDataReader r = Kesco.Lib.Web.DataObjectModel.Env.Docs.GetReader(b.ToString()))
					while(r.Read())
					{
						controller.AddLinkedDocsAll(r.GetInt32(0)).AddPrilozhenie(this);
					}
					
			}

		}
		public class LinkedRealization:LinkedDoc
		{
			public override void BuildLinkedDocsGraph()
			{
				//находим счет-фактуру
				StringBuilder b = new StringBuilder();
				b.AppendFormat(@"
SELECT КодДокументаОснования 
FROM vwСвязиДокументов
WHERE КодДокументаВытекающего={0} AND КодПоляДокумента=677
",id);
			
				using(IDataReader r = Kesco.Lib.Web.DataObjectModel.Env.Docs.GetReader(b.ToString()))
					while(r.Read())
						controller.AddLinkedDocsAll(r.GetInt32(0)).AddPrilozhenie(this);

				//находим договор
			}

		}
		public class LinkedSchet4Realization:LinkedDoc
		{
			public override void BuildLinkedDocsGraph()
			{
				//находим реали
				StringBuilder b = new StringBuilder();
				b.AppendFormat(@"
SELECT КодДокументаОснования 
FROM vwСвязиДокументов
WHERE КодДокументаВытекающего={0} AND КодПоляДокумента=677
",id);
			
				using(IDataReader r = Kesco.Lib.Web.DataObjectModel.Env.Docs.GetReader(b.ToString()))
					while(r.Read())
						controller.AddLinkedDocsAll(r.GetInt32(0)).AddPrilozhenie(this);

				//находим договор	
			}

		}
		public class LinkedSchet:LinkedDoc
		{
			public override void BuildLinkedDocsGraph()
			{
				//находим реали
				StringBuilder b = new StringBuilder();
				b.AppendFormat(@"
SELECT КодДокументаОснования 
FROM vwСвязиДокументов
WHERE КодДокументаВытекающего={0} AND КодПоляДокумента=677
",id);
			
				using(IDataReader r = Kesco.Lib.Web.DataObjectModel.Env.Docs.GetReader(b.ToString()))
					while(r.Read())
						controller.AddLinkedDocsAll(r.GetInt32(0)).AddPrilozhenie(this);

				//находим договор	
			}
		}
		public class LinkedPasportSdelki:LinkedDoc
		{
			public override void BuildLinkedDocsGraph()
			{
				controller.pasportSdelki=this;
			}
		}

		
		DataTable dtFields;
		DataTable dtConvertTypes;

		
		//список контролов
		//выбор следующего незаполненного контрола - по списку
		public abstract class ControlAdapterClass
		{
			public abstract bool IsRequired();
			
			public abstract bool IsEmpty();

		}
		
		public abstract class Sz1Control:ControlAdapterClass
		{
		
			protected Sz1Controller controller;
			public Sz1Control(Sz1Controller controller){	this.controller=controller;	}
		}

		public class DataPlatezhaAdapterClass:Sz1Control
		{
			
			
			public override bool IsEmpty()		{return controller.dataPlatezha==DateTime.MaxValue;}
			public override bool IsRequired()	{return true;}

			public DataPlatezhaAdapterClass(Sz1Controller controller):base(controller){}
		}
		
		
		#region Dso
		
		
		public class CurrencyDsoClass:Kesco.Lib.Web.DataObjectModel.Web.V3.IDso4Select
		{
			Sz1Controller controller;
			public void GetSettings(out string detailsUrl, out string advSearchUrl)
			{
				detailsUrl="";
				advSearchUrl="";
			}
			public DataTable GetData(string searchText, int maxRecords)
			{
				
				return controller.GetListSummaCurrency(searchText);
				
			}
			public DataTable GetData(string id)
			{
				DataTable dt = new DataTable();
				dt.Columns.Add();
				dt.Columns.Add();
				dt.Rows.Add(new object[]{controller.summaCurrencyID,controller.summaCurrencyName});
				return dt;
			}
			public string GetID(DataRow row)
			{
				return row[0].ToString();
			}
			public string GetName(DataRow row)
			{
				return (string)row[1];
			}
			public void RenderHeader(System.IO.TextWriter w, ref int h)
			{
			}
			public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
			{
				w.Write("<td>{0}</td><td>{1}</td>",row[1],row[2]);
			}
			public bool HasEnabledNotFixedOptions()
			{
				return false;
			}
			public void SaveToUrl(ref string url)
			{
			}

			public void UseOrderBy( bool use )
			{
			}

            public void SetSearchText(string searchText)
            {
               
            }

            public CurrencyDsoClass(Sz1Controller controller)
			{
				this.controller=controller;
			}
		}
		public class ConvertTypeDsoClass:Kesco.Lib.Web.DataObjectModel.Web.V3.IDso4Select
		{
			Sz1Controller controller;
			public void GetSettings(out string detailsUrl, out string advSearchUrl)
			{
				detailsUrl="";
				advSearchUrl="";
			}
			public DataTable GetData(string searchText, int maxRecords)
			{
				return controller.dtConvertTypes;
			}
			public DataTable GetData(string id)
			{
				DataTable dt = new DataTable();
				dt.Columns.Add();
				dt.Columns.Add();
				dt.Rows.Add(new object[]{controller.convertTypeID,controller.convertTypeName});
				return dt;
			}
			public string GetID(DataRow row)
			{
				return row[0].ToString();
			}
			public string GetName(DataRow row)
			{
				return (string)row[1];
			}
			public void RenderHeader(System.IO.TextWriter w, ref int h)
			{
			}
			public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
			{
				object[] arr = row.ItemArray;
				for(int i=1;i<arr.Length;i++)
					w.Write("<td>{0}</td>",arr[i]);
			}
			public bool HasEnabledNotFixedOptions()
			{
				return false;
			}
			public void SaveToUrl(ref string url)
			{
			}

			public void UseOrderBy( bool use )
			{
			}

            public void SetSearchText(string searchText)
            {
               
            }

            public ConvertTypeDsoClass(Sz1Controller controller)
			{
				this.controller=controller;
			}
		}
		public abstract class PersonDsoClass:Kesco.Lib.Web.DataObjectModel.Web.V3.IDso4Select
		{
			protected Sz1Controller controller;

			public void GetSettings(out string detailsUrl, out string advSearchUrl)
			{
				detailsUrl="";
				advSearchUrl="";
			}
			public DataTable GetData(string searchText, int maxRecords)
			{
				return GetList(searchText);
			}
			
			protected abstract DataTable GetList(string filter);
			protected abstract int GetCurrentID();
			protected abstract string GetCurrentName();
			
			public DataTable GetData(string id)
			{
				DataTable dt = new DataTable();
				dt.Columns.Add("id",typeof(int));
				dt.Columns.Add("name",typeof(string));
				dt.Rows.Add(new object[]{GetCurrentID(),GetCurrentName()});
				return dt;
			}
			public string GetID(DataRow row)
			{
				return row[0].ToString();
			}
			public string GetName(DataRow row)
			{
				return (string)row[1];
			}
			public void RenderHeader(System.IO.TextWriter w, ref int h)
			{
			}
			public void RenderCurrentItem(System.IO.TextWriter w, DataRow row, ref int h)
			{
				object[] arr = row.ItemArray;
				for(int i=1;i<arr.Length;i++)
					w.Write("<td>{0}</td>",arr[i]);
			}
			public bool HasEnabledNotFixedOptions()
			{
				return false;
			}
			public void SaveToUrl(ref string url)
			{
			}

			public void UseOrderBy( bool use )
			{
			}

            public void SetSearchText(string searchText)
            {
         
            }

            public PersonDsoClass(Sz1Controller controller)
			{
				this.controller=controller;
			}
		}
		public class PlatelshikDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPlatelshik(searchText);}
			protected override int GetCurrentID()				{return controller.platelshikID;}
			protected override string GetCurrentName()			{return controller.platelshikName;}
			public PlatelshikDsoClass(Sz1Controller controller):base(controller){}
		}

		public class PoluchatelNameDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPoluchatelByName(searchText);}
			protected override int GetCurrentID()				{return controller.poluchatelID;}
			protected override string GetCurrentName()			{return controller.poluchatelName;}
			public PoluchatelNameDsoClass(Sz1Controller controller):base(controller){}
		}
		public class PoluchatelINNDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPoluchatelByINN(searchText);}
			protected override int GetCurrentID()				{return controller.poluchatelID;}
			protected override string GetCurrentName()			{return controller.poluchatelINN;}
			public PoluchatelINNDsoClass(Sz1Controller controller):base(controller){}
		}
		public class PoluchatelBankNameDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPoluchatelBankByName(searchText);}
			protected override int GetCurrentID()				{return controller.poluchatelBankID;}
			protected override string GetCurrentName()			{return controller.poluchatelBankName;}
			public PoluchatelBankNameDsoClass(Sz1Controller controller):base(controller){}
		}
		public class PoluchatelBankKorAccountDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPoluchatelBankByKorAccount(searchText);}
			protected override int GetCurrentID()				{return controller.poluchatelBankID;}
			protected override string GetCurrentName()			{return controller.poluchatelBankKorAccount;}
			public PoluchatelBankKorAccountDsoClass(Sz1Controller controller):base(controller){}
		}
		public class PoluchatelBankBicDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPoluchatelBankByBIK(searchText);}
			protected override int GetCurrentID()				{return controller.poluchatelBankID;}
			protected override string GetCurrentName()			{return controller.poluchatelBankBic;}
			public PoluchatelBankBicDsoClass(Sz1Controller controller):base(controller){}
		}
		public class PoluchatelAccountDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPoluchatelAccount(searchText);}
			protected override int GetCurrentID()				{return controller.poluchatelAccountID;}
			protected override string GetCurrentName()			{return controller.poluchatelAccountName;}
			public PoluchatelAccountDsoClass(Sz1Controller controller):base(controller){}
		}


		public class DogovorDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListDogovor(searchText);}
			protected override int GetCurrentID()				{return controller.dogovor==null?0:controller.dogovor.GetID();}
			protected override string GetCurrentName()			{return controller.dogovor==null?"":controller.dogovor.GetName();}
			public DogovorDsoClass(Sz1Controller controller):base(controller){}
		}
		public class DokumentOsnovanieDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListOsnovanie(searchText);}
			protected override int GetCurrentID()				{return 1;}
			protected override string GetCurrentName()			{return "";}
			public DokumentOsnovanieDsoClass(Sz1Controller controller):base(controller){}
		}
		public class PasportSdelkiDsoClass:PersonDsoClass
		{
			protected override DataTable GetList(string searchText){return controller.GetListPasportSdelki(searchText);}
			protected override int GetCurrentID()				{return controller.pasportSdelki==null?0:controller.pasportSdelki.GetID();}
			protected override string GetCurrentName()			{return controller.pasportSdelki==null?"":controller.pasportSdelki.GetName();}
			public PasportSdelkiDsoClass(Sz1Controller controller):base(controller){}
		}
		#endregion

		DataTable convertTypes = new DataTable();
		
		const byte byte0 = 0;
		
		public CurrencyDsoClass CurrencyDso;
		public ConvertTypeDsoClass ConvertTypeDso;

		public PlatelshikDsoClass PlatelshikDso;
		public PoluchatelNameDsoClass PoluchatelNameDso;
		public PoluchatelINNDsoClass PoluchatelINNDso;
		public PoluchatelBankNameDsoClass PoluchatelBankNameDso;
		public PoluchatelBankKorAccountDsoClass PoluchatelBankKorAccountDso;
		public PoluchatelBankBicDsoClass PoluchatelBankBicDso;
		public PoluchatelAccountDsoClass PoluchatelAccountDso;


		public DogovorDsoClass DogovorDso;
		public DokumentOsnovanieDsoClass DokumentOsnovanieDso;
		public PasportSdelkiDsoClass PasportSdelkiDso;




		int docID = 0;			//serializable
		bool docNew=true;		//serializable
		bool dataNew=true;		//serializable
		bool signed=false;
		bool finished=false;
		bool printMode = false;
		
		
		DateTime dataPlatezha=DateTime.MaxValue;	//serializable

		decimal summa =  decimal.MaxValue;			//serializable
		int summaCurrencyID = int.MaxValue;			//serializable
		string summaCurrencyName = "";				//serializable
	
		int paymentCurrencyID = int.MaxValue;		//serializable
		string paymentCurrencyName = "";			//serializable

		int convertTypeID = int.MaxValue;			//serializable
		string convertTypeName = "";		
		decimal convertKurs = decimal.MaxValue;		//serializable

		int platelshikID = int.MaxValue;			//serializable
		string platelshikName="";
		bool platelshikUnavailable = false;
		bool platelshikUnchecked = false;
		bool platelshikCardUndefined = false;	
		bool platelshikNotChecked = false;	
		bool platelshikShortNameUndefined = false;			
	
		int poluchatelID = int.MaxValue;			//serializable
		string poluchatelName = "";
		string poluchatelINN = "";
		bool poluchatelUnavailable = false;
		bool poluchatelUnchecked = false;
		bool poluchatelCardUndefined=false;
		bool poluchatelShortNameUndefined = false;
		bool poluchatelINNUndefined = false;

		int poluchatelAccountID=int.MaxValue;		//serializable
		string poluchatelAccountName="";
		string poluchatelAccountFilial="";
		int poluchatelAccountOrgID=int.MaxValue;	
		int poluchatelAccountBankID=int.MaxValue;
		int poluchatelAccountCurrencyID=int.MaxValue;
		bool poluchatelAccountUnavailable=false;
		bool poluchatelAccountNotValid=false;
		
		int poluchatelBankID = int.MaxValue;		//serializable
		string poluchatelBankName = "";
		string poluchatelBankKorAccount = "";
		string poluchatelBankBic = "";
		bool poluchatelBankUnavailable = false;
		bool poluchatelBankCardUndefined=false;
		bool poluchatelBankShortNameUndefined = false;
		bool poluchatelBankKorAccountUndefined = false;
		bool poluchatelBankBicUndefined = false;

		LinkedDoc dogovor = null;
		LinkedDoc pasportSdelki = null;
		

		string description="";						//serializable
		string naznachenie="";						//serializable

		ArrayList signs = new ArrayList();			//подписи
		ArrayList nds = new ArrayList();			//табличная часть с ндс (сохраняемая)
		ArrayList linkedDocs = new ArrayList();
		ArrayList linkedDocsAll = new ArrayList();
		//договор
		//приложение
		//счет-фактура / ттн 
		//счет-фактура / ттн
		//счет-фактура / ттн
		//счет на предоплату, другое
		//паспорт сделки
		
		

	
		
		
		public string GetDataPlatezha()
		{
			return dataPlatezha==DateTime.MaxValue?"":Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(dataPlatezha);
		}

		public DateTime GetActualDate(){return  dataPlatezha==DateTime.MaxValue?DateTime.Today:dataPlatezha; }
		public string GetSumma()
		{
			return summa==decimal.MaxValue?"":Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(summa, 0);
		}
		
		public string GetSummaCurrency(){ return summaCurrencyID==int.MaxValue?"":summaCurrencyID.ToString();}
		public bool ConvertionRequired()
		{
			return !(summaCurrencyID==183||summaCurrencyID==int.MaxValue);
		}
		public string GetConvertTypeID(){return convertTypeID==int.MaxValue?"":convertTypeID.ToString();}
		public string GetConvertTypeLabel0()
		{
			
			if(signed||printMode)
				if (convertKurs==decimal.MaxValue)
					return "";
				
			return convertTypeID==2?"=":"+";
		}
		public string GetConvertTypeLabel1()
		{
			if(signed||printMode)
				if (convertKurs==decimal.MaxValue)
					return "";
			
			return convertTypeID==2?"р.":"%";
		}

		public string GetConvertKurs()
		{
			return convertKurs==decimal.MaxValue?"":Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(convertKurs, 0);
		}
	

		public string GetPlatelshik(){return platelshikID==int.MaxValue?"":platelshikID.ToString();}
		public string GetPoluchatel(){return poluchatelID==int.MaxValue?"":poluchatelID.ToString();}
		public string GetPoluchatelBank(){return poluchatelBankID==int.MaxValue?"":poluchatelBankID.ToString();}
		public string GetPoluchatelBankFilial()
		{
			if(poluchatelAccountFilial.Length==0) return "";
			return "в "+poluchatelAccountFilial+"<br>";
		}
		
		public string GetPoluchatelAccount(){return poluchatelAccountID==int.MaxValue?"":poluchatelAccountID.ToString();}
		public string GetDescription(){return description;}
		public string GetNaznachenie(){return naznachenie;}

		public string GetDogovor()
		{
			return dogovor==null?"":dogovor.GetID().ToString();
		}
		public string GetPasportSdelki()
		{
			return pasportSdelki==null?"":pasportSdelki.GetID().ToString();
		}

		public ArrayList GetLinkedDocsAll()
		{
			return (ArrayList)linkedDocsAll.Clone();
		}

	
	
		#region Logic
		

		public void SetDocID(int id)
		{
			docID = id;
			if(docID>0)
			{
				LoadDoc();
				LoadData();
				LoadSigns();
			}
		}
		
		public void SetDataPlatezha(DateTime dt)
		{
			if(dataPlatezha==dt) return;
		
			dataPlatezha = dt;

			
			Trace("Date of payment changed");
			//обновляем все лица, все описания, курсы, комментарии и т.п.
		}
		
		public void SetSumma(decimal d)
		{
			if(summa==d) return;
			
			summa = d;
			Trace("Summa of payment changed");
		}
		public void SetSummaCurrencyID(int id)
		{
			if(summaCurrencyID == id) return;
			
			summaCurrencyID = id;
			
			LoadSummaCurrency();
			
			Trace("Summa currency changed");
		}
		
		public void SetConvertTypeID(int id)
		{
			if(convertTypeID == id) return;

			convertTypeID=id;

			LoadConvertType();
			


			Trace("currency convertion type was changed");
		}

		public void SetConvertKurs(decimal d)
		{
			if(convertKurs==d) return;

			convertKurs = d;

			Trace("currency convertion kurs was changed");
		}
		public void SetPlatelshikID(int id)
		{
			if(platelshikID == id) return;

			platelshikID = id;
		
			LoadPlatelshik();

						

			Trace("Platelshik changed");
		}
		public void SetPoluchatelID(int id)
		{
			if(poluchatelID == id) return;
			
			poluchatelID = id;

			LoadPoluchatel();

			if(poluchatelID==int.MaxValue)
				if(poluchatelBankID!=int.MaxValue)
					SetPoluchatelBankID(int.MaxValue);

			Trace("Poluchatel changed");
		}
		public void SetPoluchatelBankID(int id)
		{
			if(poluchatelBankID == id) return;

			poluchatelBankID = id;

			LoadPoluchatelBank();

			if(poluchatelBankID==int.MaxValue)
				if(poluchatelAccountID!=int.MaxValue)
					SetPoluchatelAccountID(int.MaxValue);

			Trace("Poluchatel bank changed");
		}

		public void SetPoluchatelAccountID(int id)
		{
			if(poluchatelAccountID==id) return;

			poluchatelAccountID=id;

			LoadPoluchatelAccount();
			Trace("Poluchatel account changed");

			if(poluchatelID==int.MaxValue&&poluchatelAccountID!=int.MaxValue)
				SetPoluchatelID(poluchatelAccountID);
			if(poluchatelBankID==int.MaxValue&&poluchatelAccountBankID!=int.MaxValue)
				SetPoluchatelBankID(poluchatelAccountBankID);
		}
		
		public void SetDescription(string s)
		{
			s=s.Trim();
			if(description==s) return;

			description=s;

			
			Trace("Description changed");
		}
		public void SetNaznachenie(string s)
		{
			s=s.Trim();
			if(naznachenie==s) return;

			naznachenie=s;

			
			Trace("Naznachenie changed");
		}


		


		public void AddLinkedDoc(int docID)
		{
			foreach(LinkedDoc lnk in linkedDocs) if(lnk.GetID()==docID) return;
			
			LinkedDoc doc = LinkedDoc.Create(this, docID);
			

			if(dogovor!=null&& (doc as LinkedDogovor)!=null) dogovor.Remove();
			if(pasportSdelki!=null&& (doc as LinkedPasportSdelki)!=null) pasportSdelki.Remove();
			
			linkedDocs.Add(doc);
			Trace("doc #"+docID+" was added as basement");
			
			//имеет электронную форму
			//договор
			//приложение
			
			BuildLinkedDocsGraph();
			

			
		}
		
		public void RemoveDogovor()
		{
			if(dogovor==null) return;
			
			dogovor.Remove();
			
			BuildLinkedDocsGraph();

			Trace("dogovor removed");
			
		}
		public void RemovePasportSdelki()
		{
			if(pasportSdelki==null) return;

			pasportSdelki.Remove();
			BuildLinkedDocsGraph();
			
			Trace("pasport sdelki removed");
		}
		
		
		// функция строит граф документов, отражающих состояние служебной записки,
		// по явно указанным в записке документам
		void BuildLinkedDocsGraph()
		{
			dogovor = null;
			pasportSdelki = null;
		
			
			
			linkedDocsAll.Clear();
			if(linkedDocs.Count==0) return;

			
			foreach(LinkedDoc lnk0 in linkedDocs)
				linkedDocsAll.Add(lnk0);
			
			LinkedDoc lnk;
			for(int i=0;i<linkedDocsAll.Count;i++)
			{
				lnk=(LinkedDoc)linkedDocsAll[i];
				lnk.BuildLinkedDocsGraph();

			}
		}
		
		LinkedDoc AddLinkedDocsAll(int id)
		{
			foreach(LinkedDoc lnk in linkedDocsAll)
				if(lnk.GetID()==id)
					return lnk;
			
			LinkedDoc lnk1=LinkedDoc.Create(this,id);
			linkedDocsAll.Add(lnk1);
			return lnk1;
		}
		



		void LoadSummaCurrency()
		{
			summaCurrencyName = "";

			if(summaCurrencyID!=int.MaxValue)
				using(Kesco.Lib.Web.DBManager.ReaderHelper h = Kesco.Lib.Web.DataObjectModel.Env.Persons.GetReaderHelper("SELECT РесурсРус FROM Ресурсы WHERE КодРесурса="+summaCurrencyID))
					if(h.Reader.Read())
					{
						summaCurrencyName = h.GetString("РесурсРус");
					}
		}
		void LoadConvertType()
		{
			convertTypeName = "";
			
			if(convertTypeID!=int.MaxValue)
				foreach(DataRow row in dtConvertTypes.Rows)
					if(row[0].Equals(convertTypeID)) 
						convertTypeName=row[1].ToString();
		}
		void LoadPlatelshik()
		{
			platelshikName = "";
			platelshikUnavailable = false;
			platelshikUnchecked = false;
			platelshikCardUndefined = false;
			platelshikShortNameUndefined = false;
			
			if(platelshikID==int.MaxValue) return;
			
string s = string.Format(@"
SELECT 
л.Кличка Псевдоним,
ISNULL(ю.КраткоеНазваниеРус, ф.ФИОРус) КраткоеНаименованиеРус,
л.КодТерритории,
л.Проверено,
ISNULL(ю_опф.КодОргПравФормы, ф_опф.КодОргПравФормы) КодОргПравФормы,
ISNULL(ю_опф.КраткоеНазвание, ф_опф.КраткоеНазвание) ОргПравФорма,
ISNULL(ю.КодКарточкиЮрЛица, ф.КодКарточкиФизЛица) КодКарточки

FROM
	vwЛица л LEFT OUTER JOIN 
	vwКарточкиФизЛиц ф ON ф.КодЛица = л.КодЛица AND ф.От<'{1}' AND '{1}'<ф.До LEFT OUTER JOIN
	vwКарточкиЮрЛиц ю ON ю.КодЛица = л.КодЛица AND ю.От<'{1}' AND '{1}'<ю.До LEFT OUTER JOIN
	ОргПравФормы ф_опф ON ф.КодОргПравФормы = ф_опф.КодОргПравФормы LEFT OUTER JOIN
	ОргПравФормы ю_опф ON ю.КодОргПравФормы = ю_опф.КодОргПравФормы

WHERE л.КодЛица={0}
",platelshikID,GetActualDate().ToString("yyyyMMdd"));
	
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(s,dt);

			if(dt.Rows.Count==0)
			{
				platelshikName = "#"+platelshikID;
				platelshikUnavailable = true;
				return;
			}
			
			DataRow row = dt.Rows[0];
			
			platelshikName = (string)row["Псевдоним"];
			if(byte0.Equals(row["Проверено"]))platelshikUnchecked = true;
			//карточка
			platelshikCardUndefined = row.IsNull("КодКарточки");
			if(!platelshikCardUndefined)
			{
				platelshikName = (string)row["КраткоеНаименованиеРус"];
				if(platelshikName.Length==0)
				{
					platelshikShortNameUndefined = true;
					platelshikName = (string)row["Псевдоним"];
				}
				if(row["КодОргПравФормы"].Equals(95))
					platelshikName = row["ОргПравФорма"]+" "+platelshikName;
			}
		}
		void LoadPoluchatel()
		{
			poluchatelName = "";
			poluchatelINN = "";
			poluchatelUnavailable = false;
			platelshikUnchecked = false;
			poluchatelCardUndefined=false;
			poluchatelShortNameUndefined = false;
			poluchatelINNUndefined = false;


			if(poluchatelID==int.MaxValue) return;
		
	

			string s = string.Format(@"
SELECT 
л.Кличка Псевдоним,
ISNULL(ю.КраткоеНазваниеРус, ф.ФИОРус) КраткоеНаименованиеРус,
л.КодТерритории,
л.Проверено,
л.ИНН,
ISNULL(ю_опф.КодОргПравФормы, ф_опф.КодОргПравФормы) КодОргПравФормы,
ISNULL(ю_опф.КраткоеНазвание, ф_опф.КраткоеНазвание) ОргПравФорма,
ISNULL(ю.КодКарточкиЮрЛица, ф.КодКарточкиФизЛица) КодКарточки

FROM
	vwЛица л LEFT OUTER JOIN 
	vwКарточкиФизЛиц ф ON ф.КодЛица = л.КодЛица AND ф.От<'{1}' AND '{1}'<ф.До LEFT OUTER JOIN
	vwКарточкиЮрЛиц ю ON ю.КодЛица = л.КодЛица AND ю.От<'{1}' AND '{1}'<ю.До LEFT OUTER JOIN
	ОргПравФормы ф_опф ON ф.КодОргПравФормы = ф_опф.КодОргПравФормы LEFT OUTER JOIN
	ОргПравФормы ю_опф ON ю.КодОргПравФормы = ю_опф.КодОргПравФормы

WHERE л.КодЛица={0}
",poluchatelID,GetActualDate().ToString("yyyyMMdd"));
	
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(s,dt);

			if(dt.Rows.Count==0)
			{
				poluchatelName = "#"+poluchatelID;
				poluchatelUnavailable = true;
				return;

			}
			
			DataRow row = dt.Rows[0];
			
			poluchatelName = (string)row["Псевдоним"];
			if(byte0.Equals(row["Проверено"]))	poluchatelUnchecked = true;

			poluchatelINN = (string)row["ИНН"];
			if(poluchatelINN.Length==0) poluchatelINNUndefined=true;

			//карточка
			poluchatelCardUndefined = row.IsNull("КодКарточки");
			if(!poluchatelCardUndefined)
			{
				poluchatelName = (string)row["КраткоеНаименованиеРус"];
				if(poluchatelName.Length==0)
				{
					poluchatelShortNameUndefined = true;
					poluchatelName = (string)row["Псевдоним"];
				}
				if(row["КодОргПравФормы"].Equals(95))
					poluchatelName = row["ОргПравФорма"]+" "+poluchatelName;
			}
			

		}

		void LoadPoluchatelBank()
		{
			poluchatelBankName = "";
			poluchatelBankKorAccount = "";
			poluchatelBankBic = "";
			poluchatelBankUnavailable = false;
			poluchatelBankCardUndefined=false;
			poluchatelBankShortNameUndefined = false;
			poluchatelBankKorAccountUndefined = false;
			poluchatelBankBicUndefined = false;


			if(poluchatelBankID==int.MaxValue) return;
			

			string s = string.Format(@"
SELECT 
л.Кличка Псевдоним,
ISNULL(ю.КраткоеНазваниеРус, ф.ФИОРус) КраткоеНаименованиеРус,
л.КодТерритории,
л.Проверено,
л.БИК,
л.КорСчет,
ISNULL(ю_опф.КодОргПравФормы, ф_опф.КодОргПравФормы) КодОргПравФормы,
ISNULL(ю_опф.КраткоеНазвание, ф_опф.КраткоеНазвание) ОргПравФорма,
ISNULL(ю.КодКарточкиЮрЛица, ф.КодКарточкиФизЛица) КодКарточки

FROM
	vwЛица л LEFT OUTER JOIN 
	vwКарточкиФизЛиц ф ON ф.КодЛица = л.КодЛица AND ф.От<'{1}' AND '{1}'<ф.До LEFT OUTER JOIN
	vwКарточкиЮрЛиц ю ON ю.КодЛица = л.КодЛица AND ю.От<'{1}' AND '{1}'<ю.До LEFT OUTER JOIN
	ОргПравФормы ф_опф ON ф.КодОргПравФормы = ф_опф.КодОргПравФормы LEFT OUTER JOIN
	ОргПравФормы ю_опф ON ю.КодОргПравФормы = ю_опф.КодОргПравФормы

WHERE л.КодЛица={0}
",poluchatelBankID,GetActualDate().ToString("yyyyMMdd"));
	
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(s,dt);

			if(dt.Rows.Count==0)
			{
				poluchatelBankName = "#"+poluchatelBankID;
				poluchatelBankUnavailable = true;
				return;
			}
			
			DataRow row = dt.Rows[0];
			
			poluchatelBankName = (string)row["Псевдоним"];
			poluchatelBankBic = (string)row["БИК"];
			if(poluchatelINN.Length==0) poluchatelINNUndefined=true;

			poluchatelBankKorAccount = (string)row["КорСчет"];
			if(poluchatelBankKorAccount.Length==0) poluchatelBankKorAccountUndefined=true;
			
			
			//Карточка лица
			poluchatelBankCardUndefined = row.IsNull("КодКарточки");
			if(!poluchatelBankCardUndefined)
			{
				poluchatelBankName = (string)row["КраткоеНаименованиеРус"];
				if(poluchatelBankName.Length==0)
				{
					poluchatelBankShortNameUndefined = true;
					poluchatelBankName = (string)row["Псевдоним"];
				}
			}
		}

		void LoadPoluchatelAccount()
		{
			poluchatelAccountName="";
			poluchatelAccountFilial="";
			poluchatelAccountOrgID=int.MaxValue;
			poluchatelAccountBankID=int.MaxValue;
			poluchatelAccountCurrencyID=int.MaxValue;
			poluchatelAccountUnavailable=false;
			poluchatelAccountNotValid=false;

			
			if(poluchatelAccountID==int.MaxValue) return;

			string s = string.Format(@"
SELECT 
	Склад,
	IBAN,
	От,
    До-1 До,
	КодТипаСклада,
	КодРесурса,
	КодХранителя,
	КодРаспорядителя,
	Филиал
FROM
	vwСклады
WHERE
	vwСклады.КодСклада={0}
", poluchatelAccountID);
	
			DataTable dt = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(s,dt);

			if(dt.Rows.Count==0)
			{
				poluchatelAccountName = "#"+poluchatelAccountID;
				poluchatelAccountUnavailable = true;
				return;
			}
			
			DataRow row = dt.Rows[0];
			
			poluchatelAccountName = (string)row["IBAN"];
			if(poluchatelAccountName.Length==0)poluchatelAccountName = (string)row["Склад"];
			
			poluchatelAccountFilial = (string)row["Филиал"];

            DateTime dNow = DateTime.Today;
            var from = row["От"].Equals(DBNull.Value)
                ? ""
                : Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)row["От"]);
            var to = row["До"].Equals(DBNull.Value)
                ? ""
                : Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str((DateTime)row["До"]);

		    if (from.Length > 0 && dNow < Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(from))
                poluchatelAccountNotValid = false;
            else
                poluchatelAccountNotValid = to.Length == 0 || !(dNow >= Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(to));


			poluchatelAccountCurrencyID = row.IsNull("КодРесурса")?int.MaxValue:(int)row["КодРесурса"];
			poluchatelAccountBankID = row.IsNull("КодХранителя")?int.MaxValue:(int)row["КодХранителя"];
			poluchatelAccountOrgID = row.IsNull("КодРаспорядителя")?int.MaxValue:(int)row["КодРаспорядителя"];
		}

		
		public void SwitchPrintMode()
		{
			printMode=!printMode;

			if(printMode) Trace("document was switched to print mode");
			else Trace("document was switched to normal mode");
		}
		
		#endregion

		#region Lists
	
		public DataTable GetListSummaCurrency(string filter)
		{
			DataTable dt = new DataTable();
			StringBuilder b = new StringBuilder();
			
			
				
			b.Append(@"
SELECT КодВалюты, КодКлассификатораБукв, РесурсРус FROM Валюты
INNER JOIN Ресурсы ON Валюты.КодВалюты = Ресурсы.КодРесурса
");

			if(filter.Length>0)
				b.AppendFormat("\nWHERE РесурсРус like '%{0}%' or КодКлассификатораБукв like '%{0}%'",filter);
			
			

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		}
		
		public DataTable GetListConvertType(string filter)
		{
			return convertTypes;
		}
		
		
		public DataTable GetListPlatelshik(string filter)
		{
			DataTable dt = new DataTable();

			StringBuilder b = new StringBuilder();

			b.AppendFormat("SELECT TOP 8 КодЛица, Кличка FROM vwЛица");

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		}
		public DataTable GetListPoluchatelByName(string filter)
		{
			DataTable dt = new DataTable();
			StringBuilder b = new StringBuilder();	
			b.AppendFormat("SELECT TOP 8 КодЛица, Кличка FROM vwЛица");

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		}
		public DataTable GetListPoluchatelByINN(string filter)
		{
		
			DataTable dt = new DataTable();
			StringBuilder b = new StringBuilder();	
			b.AppendFormat("SELECT TOP 8 КодЛица, ИНН, Кличка FROM vwЛица");

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		
		}
		public DataTable GetListPoluchatelBankByName(string filter)
		{
			DataTable dt = new DataTable();

			//лица с активными счетами указанных организаций в указанной валюте
			//с добавлением фильтрации по имени банка
			StringBuilder b = new StringBuilder();
			b.Append("SELECT TOP 8 КодЛица,Кличка FROM vwЛица");

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		}
		public DataTable GetListPoluchatelBankByKorAccount(string filler)
		{
			DataTable dt = new DataTable();

			//лица с активными счетами указанных организаций в указанной валюте
			//с добавлением фильтрации по имени банка
			StringBuilder b = new StringBuilder();
			b.Append("SELECT TOP 8 КодЛица, КорСчет, Кличка FROM vwЛица");

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		}
		public DataTable GetListPoluchatelBankByBIK(string filler)
		{
			DataTable dt = new DataTable();

			//лица с активными счетами указанных организаций в указанной валюте
			//с добавлением фильтрации по имени банка
			StringBuilder b = new StringBuilder();
			b.Append("SELECT TOP 8 КодЛица,БИК, Кличка FROM vwЛица");

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		}
		public DataTable GetListPoluchatelAccount(string filter)
		{
			DataTable dt = new DataTable();
			StringBuilder b = new StringBuilder();
			b.Append("SELECT TOP 8 КодСклада, Склад FROM vwСклады");

			Kesco.Lib.Web.DataObjectModel.Env.Persons.Find(b.ToString(),dt);
			return dt;
		}
		
		
		public DataTable GetListDogovor(string filter)
		{
			DataTable dt = new DataTable();

			
			DocsQueryBuilder dso = new DocsQueryBuilder();
			dso.Type.Add(2039,FOptItemFlags.Equals|FOptItemFlags.ChildOf);
			dso.Type.Enabled=true;

			dso.SearchText.Text=filter;
			dso.SearchText.Enabled=filter.Length>0;

			dso.MaxRecords=8;
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(dso.CmdText,dt);


			//надо список договоров,

			// - добавить




			return dt;
		}
		public DataTable GetListOsnovanie(string filter)
		{
			
			DataTable dt = new DataTable();

			
			DocsQueryBuilder dso = new DocsQueryBuilder();
			dso.Type.Add(2039,FOptItemFlags.Equals|FOptItemFlags.ChildOf);
			dso.Type.Enabled=true;

			dso.SearchText.Text=filter;
			dso.SearchText.Enabled=filter.Length>0;

			if(dogovor!=null)
			{
				dso.LinkedDoc.Add(dogovor.GetID(),FOptItemFlags.ChildOf);
				dso.LinkedDoc.Enabled=true;
			}



			dso.MaxRecords=8;
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(dso.CmdText,dt);



			return dt;
		}
		public DataTable GetListPasportSdelki(string filter)
		{
			DataTable dt = new DataTable();
			StringBuilder b = new StringBuilder();
			b.Append(@"SELECT TOP 8 КодДокумента, НомерДокумента, ДатаДокумента
FROM vwДокументы WHERE КодТипаДокумента=2166");








			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find(b.ToString(),dt);

			dt.Columns.Add("FullName",typeof(string));
			foreach(DataRow row in dt.Rows)
			{
				
				row[3]="Паспорт сделки"+
				" №"+row[1]+" от "+row[2];
			}
			dt.Columns.RemoveAt(1);
			dt.Columns.RemoveAt(1);


			return dt;
		}

		

		//mapping control actions to logic
		public void SetDataPlatezha(string val)
		{
			SetDataPlatezha(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(val,DateTime.MaxValue));
		}
		public void SetSumma(string val)
		{
			SetSumma(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(val,decimal.MaxValue));
		}
		public void SetConvertTypeID(string val)
		{
			SetConvertTypeID(val!=null&&val.Length>0?int.Parse(val):int.MaxValue);
		}
		public void SetConvertKurs(string val)
		{
			SetConvertKurs(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(val,decimal.MaxValue));
		}

		public void SetPlatelshikID(string val)
		{
			SetPlatelshikID(val!=null&&val.Length>0?int.Parse(val):int.MaxValue);
		}
		public void SetPoluchatelID(string val)
		{
			SetPoluchatelID(val!=null&&val.Length>0?int.Parse(val):int.MaxValue);
		}
		public void SetPoluchatelBankID(string val)
		{
			SetPoluchatelBankID(val!=null&&val.Length>0?int.Parse(val):int.MaxValue);
		}

		public void SetPoluchatelAccountID(string val)
		{
			SetPoluchatelAccountID(val!=null&&val.Length>0?int.Parse(val):int.MaxValue);
		}



		#endregion
		

		public ArrayList Signs {get{return (ArrayList)signs.Clone();}}

		public bool Signed {get{return signed;}}
		public bool Finished {get{return finished;}}
		
		
		
		
		
		void LoadDoc()
		{
			
		}
		void LoadData()
		{
		
		}
		void LoadSigns()
		{
			using(Kesco.Lib.Web.DBManager.ReaderHelper h = Kesco.Lib.Web.DataObjectModel.Env.Docs.GetReaderHelper("SELECT * FROM ПодписиДокументов WHERE КодДокумента="+docID+" ORDER BY Дата"))
				while(h.Reader.Read())
				{
					//h.GetDateTime("");
				}
		}


		public string Serialize()
		{
			StringWriter w = new StringWriter();
			w.WriteLine(docID);
			return w.ToString();
		}
		public void Deserialize(string data)
		{
			StringReader r = new StringReader(data);
			docID = int.Parse(r.ReadLine());
			
			Trace("state was restored after session expiration");
		}
	
	


		public void FillTableFromString(DataTable dt, string source)
		{
			
			string[] arr = source.Split(';');
			int i=0;
			while(i+1<arr.Length)
				dt.Rows.Add(new object[]{int.Parse(arr[i++]),arr[i++]});
		}


		public Sz1Controller(string id):base(id)
		{
			CurrencyDso = new CurrencyDsoClass(this);
			ConvertTypeDso = new ConvertTypeDsoClass(this);
			PlatelshikDso = new PlatelshikDsoClass(this);
			PoluchatelNameDso = new PoluchatelNameDsoClass(this);
			PoluchatelINNDso = new PoluchatelINNDsoClass(this);
			PoluchatelBankNameDso = new PoluchatelBankNameDsoClass(this);
			PoluchatelBankKorAccountDso = new PoluchatelBankKorAccountDsoClass(this);
			PoluchatelBankBicDso = new PoluchatelBankBicDsoClass(this);
			PoluchatelAccountDso = new PoluchatelAccountDsoClass(this);

			DogovorDso = new DogovorDsoClass(this);
			DokumentOsnovanieDso = new DokumentOsnovanieDsoClass(this);
			PasportSdelkiDso = new PasportSdelkiDsoClass(this);


			dtFields = new DataTable();
			Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("SELECT * FROM ПоляДокументов WHERE КодТипаДокумента =" + Kesco.Lib.Web.DocTypes.DocType._SZ1 , dtFields);
			

			dtConvertTypes = new DataTable();
			dtConvertTypes.Columns.Add("id",typeof(int));
			dtConvertTypes.Columns.Add("name",typeof(string));
			FillTableFromString(dtConvertTypes,dtFields.Select("КодПоляДокумента=70")[0]["SQLЗапрос"].ToString());
			
			

		}
		
	}
}
