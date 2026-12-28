using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

namespace SZ
{
	
	/// <summary>
	/// Summary description for sz.
	/// </summary>
	public partial class sz : System.Web.UI.Page
	{
		public class szdoc
		{
			int id;								//код документа в БД
		
			//номер, дата, описание документа
			string docNumber;					//номер документа
			DateTime docDate = DateTime.Today;	//дата документа
			string docDescription;				//описание документа
		
			//дата, назначение платежа
			bool paymentDateUndefined=true;
			DateTime paymentDate;
			string paymentDescription;			

			//сумма и валюта докумета
			decimal sum;
			bool sumUndefined=true;
			int sumCurrencyID;	
			string sumCurrencyName;
			string sumCurrencyShortName;

			//сумма и валюта платежа 
			decimal paymentSum;
			int paymentSumCurrencyID;	
			string paymentSumCurrencyName;
			string paymentSumCurrencyShortName;
		
			//стратегия перевода суммы докумета в сумму платежа
			ConversionStrategy conversation = new StrictConversionStrategy(1);
		
		
			//получатель
		
			//
			//
		
		
		
			//плательщик
			int plID;
			string plName;
			string plINN;
		
		
			//счет плательщика


			//банк плательщика
		

			//РЦ банка плательщика
		


		

			//паспорт сделки
		

			//НДС
		
		
			//налоговые
			NalogType type;	//
		
		
			string plRegNum;	

			string plStatus;	//статус составителя //Не помню что это :) у нас просто строчка для заполнения в надежде что бухгалтер перечисляющий налоги знает, что туда надо вбить

			//"01"
			//"02"
			//"03"

			string plKPP;		//КПП плательщика или 0
			string polKPP;		//КПП получателя или 0
			string KBK;
			string plOKATO;
		
			//показатель основания
			/*
			ТП; ТП - платежи текущего года;
			ЗД; ЗД - добровольное погашение задолженности по истекшим налоговым периодам;
			БФ; БФ - текущие платежи физических лиц - клиентов банка (владельцев счета), уплачиваемые со своего банковского счета;
			ТР; ТР - погашение задолженности по требованию об уплате налогов (сборов) от налогового органа;
			РС; РС - погашение рассроченной задолженности;
			ОТ; ОТ - погашение отсроченной задолженности;
			РТ; РТ - погашение реструктурируемой задолженности;
			ВУ; ВУ - погашение отсроченной задолженности в связи с введением внешнего управления;
			ПР; ПР - погашение задолженности, приостановленной к взысканию;
			АП; АП - погашение задолженности по акту проверки;
			АР; АР - погашение задолженности по исполнительному документу;
			0;0 - Невозможно указать конкретное значение показателя;
			*/
			string osn;

			//показатель периода (если undefined то 0)
			Kesco.Lib.Web.DataObjectModel.Types.NalogPeriod period;
            
		
			
			public int ID
			{
				get{return id;}
			}
			public string DocNumber{get{return docNumber;}}
			public DateTime DocDate{get{return docDate;}}
			public string DocDescription{get{return docDescription;}}
			
			//показатель номера
		
			//показатель даты

			//показатель типа
			/*
			НС;НС - уплата налога или сбора;
			ПЛ;ПЛ - уплата платежа;
			ГП;ГП - уплата пошлины;
			ВЗ;ВЗ - уплата взноса;
			АВ;АВ - уплата аванса или предоплата (в том числе декадные платежи);
			ПЕ;ПЕ - уплата пени;
			ПЦ;ПЦ - уплата процентов;
			СА;СА - налоговые санкции, установленные Налоговым кодексом РФ;
			АШ;АШ - административные штрафы;
			ИШ;ИШ - иные штрафы, установленные соответствующими нормативными актами;
			0;0 - Конкретное значение указать невозможно;
			*/

			public string X
			{
				get{return "";}
			}

			//логика
			public decimal Sum
			{
				get{return sum;}
				set
				{
				
					sum=value;
					paymentSum=conversation.Convert(sum);
				}
			}
			public DateTime PaymentDate
			{
				get{return paymentDate;}
				set
				{
					paymentDate=value;

					paymentSum=conversation.Convert(sum);

				}
			}



			public int Platelshik
			{
				get
				{
					return plID;
				}
				set
				{
					MyCommand cmd = new MyCommand();
					cmd.int1=value;
					cmd.Do+=new EventHandler(SetPlatelshik);
					todo.Add(cmd);
					DoCommands();
				}
			}
			private void SetPlatelshik(object sender, EventArgs e)
			{
				MyCommand cmd=(MyCommand)sender;
				cmd.undoCommand = new MyCommand();
				cmd.undoCommand.int1=plID;
				cmd.undoCommand.Do+=new EventHandler(SetPlatelshik);

				plID = cmd.int1;

				plName=plID+"-name";
				plINN=plID+"-inn";
			}
			public string PlatelshikName
			{
				get
				{
					return plName;
				}
			}
			public string PlatelshikINN
			{
				get
				{
					return plINN;
				}
			}

			ArrayList todo = new ArrayList();
			public ArrayList done = new ArrayList();
			ArrayList redo = new ArrayList();
			
			public void Undo()
			{
				MyCommand undoCommand=(MyCommand)done[done.Count-1];
				undoCommand.undoCommand.OnDo();
				done.Remove(undoCommand);
				redo.Add(undoCommand);
			}
			public void Redo()
			{
			
			}
			void DoCommands()
			{
				ArrayList t = new ArrayList();
				foreach(MyCommand cmd in todo)
				{
					cmd.OnDo();
					if(cmd.State==1) break;
					t.Add(cmd);
				}
				foreach(MyCommand cmd in t)
				{
					todo.Remove(cmd);
					done.Add(cmd);
				}

			}
			
			public void ProcessCommand(NameValueCollection args)
			{
				switch(args["cmd"])
				{
					case "Undo": Undo(); break;
					//case "Redo": Redo(); break;
					case "SetPlatelshik": Platelshik=int.Parse(args["arg1"]); break;
					case "SetDocDate": docDate = DateTime.ParseExact(args["arg1"],"yyyyMMdd",null); break;
				}
			}
			//список документов

			//список премещений по складам и услуг со стоимостью, NDS и т.п.
		

		}
		sz.szdoc doc;
		
		protected override void Render(HtmlTextWriter w)
		{
			doc=(sz.szdoc)Session["doc"];
			if(doc==null)Session["doc"] = doc = new szdoc();
			
			
			doc.ProcessCommand(Request.Params);

			
			w.RenderBeginTag("html");
			w.RenderBeginTag("body");

			w.Write("ID:{0}<br>", doc.ID );
			w.Write("номер:{0}<br>", HttpUtility.HtmlEncode(doc.DocNumber) );
			w.Write("дата:{0}<br>",doc.DocDate.ToString("dd.MM.yyyy") );
			w.Write("описание:{0}<br>", HttpUtility.HtmlEncode(doc.DocDescription));
			w.Write("<b>плательшщик</b> ID:{0}<br>",doc.Platelshik );
			w.Write("name:{0}<br>", doc.PlatelshikName);
			w.Write("inn:{0}<br>", doc.PlatelshikINN);

						
			w.RenderEndTag();
			w.RenderEndTag();
		}

	}
	public abstract class ConversionStrategy
	{
		public abstract decimal Convert(decimal summ);
	}
	public class CbrfConversionStrategy:ConversionStrategy
	{
		DateTime date;
		decimal percent;

		public override decimal Convert(decimal summ)
		{
			return summ;
		}
		public CbrfConversionStrategy(DateTime date, decimal percent)
		{
			this.percent=percent;
		}
	}
	public class StrictConversionStrategy:ConversionStrategy
	{
		decimal curs;
		
		public override decimal Convert(decimal summ)
		{
			return summ*curs;
		}


		public StrictConversionStrategy(decimal curs)
		{
			this.curs=curs;
		}
	}

	
	
	
	
	public class MyCommand
	{
		int state; //0 не начиналась
				   //1 в работе, требуется взаимодействие с пользователем
				   //2 закончено

		public  int int1;
		public MyCommand undoCommand;

		public event EventHandler Do;
		public int State{get{return state;}}
		
		public void OnDo()
		{
			if(Do!=null) Do(this,EventArgs.Empty);
			state=0;
		}
	}
	
	public class NalogType
	{
		string kbk;
		string name;
		string fullName;
	}
}
