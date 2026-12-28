using System;
using System.Collections;
using System.Web;
namespace docs.SZ
{
	/// <summary>
	/// Корень приложения
	/// </summary>
	public class Root
	{
		
		
		public class OsnDoc
		{
			int id;
			string name; //так как отображается на клиенте
		}
		public class Sale
		{
			decimal sum;
			decimal sumNds;
			int Nds;
			decimal vsego;
		}
		
		Guid id;
		//список документов Договор, Приложение, Счет, СчеФактура, АктВыработки, ТТН ....
		public Guid ID{get{return id;}}
		public static Root Create(HttpContext context)
		{
			Root root=(Root)context.Session["root"];
			if(root==null) context.Session["root"]=root=new Root();
			return root;
		}
		
		

		ArrayList osnDocs;			//явно заданные документы (сохраняется)
		ArrayList osnDocsAll;		//все документы влияющие на состояние служебки (не сохраняется)
		ArrayList sales;	//движения по складам и услуги (не сохраняется)
		ArrayList ndsPositions;		//позиции служебки на оплату с разными НДС (сохраняются)
		


		public OsnDoc[] OsnDocs
		{
			get { return (OsnDoc[])osnDocs.ToArray(typeof(OsnDoc[]));}
		}
		public OsnDoc[] OsnDocsAll
		{
			get { return (OsnDoc[])osnDocsAll.ToArray(typeof(OsnDoc[]));}
		}


		public void AddOsnDoc(int docID)
		{
			//загружаем документ-основание из БД

		}
		public void RemoveOsnDoc(int index)
		{
			osnDocs.RemoveAt(index);
			ReloadOsnDocsAll();
		}
	

		public void ReloadOsnDocsAll()
		{
			
			ReloadSales();
		}
		public void ReloadSales()
		{
			RecalcNdsPositions();
		}
		public void RecalcNdsPositions()
		{
			
		}
		

		

		public Root()
		{
			id=Guid.NewGuid();

			osnDocs = new ArrayList();
			osnDocsAll = new ArrayList();
			sales = new ArrayList();
			ndsPositions = new ArrayList();
		}
	}
}
