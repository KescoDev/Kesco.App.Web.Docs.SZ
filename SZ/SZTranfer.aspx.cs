using System;
using Kesco.Lib.Web.DBManager;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using System.Text.RegularExpressions;

namespace SZ
{
	public partial class SZTransfer : V3.DocPage
	{

		public V2.Docs.SZ.SZTransfer sz_prm;

		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc =sz_prm=new V2.Docs.SZ.SZTransfer(EntityID.ToString());
		}

		protected void RenderLabelText(System.IO.TextWriter w, string fieldName)
		{
			string labelText = ResourceAccessor.GetResourceString("label", fieldName, Request.Url.AbsolutePath);
			if (labelText != null)
				w.WriteLine(labelText);
		}

		protected override void V3_Init()
		{
			base.V3_Init ();

			if(!postRequest )
			{

				if(!IsInDocView)
					V3CS_SetFocus("DocNumber");
				if(doc.New)
					sz_prm._Date=Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);


				if(sz_prm.DataUnavailable && _currentperson.Length>0 && sz_prm._Firm.Length==0)
					sz_prm._Firm=_currentperson;

				Date.ReadOnly=
				Firm.ReadOnly=
				Month.ReadOnly=
				GOSklad.ReadOnly=
				GPSklad.ReadOnly=
				Resource.ReadOnly=
				Dostavka.ReadOnly=
				Unit.ReadOnly=
				Kolichestvo.ReadOnly=!DocEditable;
			}

//			NewPaymentDocuments.V3EV_Changed+=new V3.ChangedEventHandler(NewPaymentDocuments_V3EV_Changed);

			//Дата документа
			Date.Binder = new V3.Binder(sz_prm, "_Date");
			Date.Validator= new V3.RequiredValidator();
			Date.V3EV_Changed+=new V3.ChangedEventHandler(Date_V3EV_Changed);
			Date.NextControl=Firm;


			//Организация
			Firm.Binder = new V3.Binder(sz_prm, "_Firm");
			Firm.Validator=new V3.RequiredValidator();
			Firm.PreRender += new EventHandler( Firm_PreRender );
			Firm.V3EV_BeforeSearch += new EventHandler( Firm_V3EV_BeforeSearch );
			Firm.V3EV_Changed+=new V3.ChangedEventHandler(Firm_V3EV_Changed);
			Firm.NextControl=Month;

			//Месяц
			Month.Binder = new V3.Binder(sz_prm, "_Month");
			Month.Validator=new V3.RequiredValidator();
			Month.V3EV_Changed+=new V3.ChangedEventHandler(Month_V3EV_Changed);
			Month.NextControl=GOSklad;


			//Склад отправителя
			GOSklad.Binder = new V3.Binder(sz_prm, "_GOSklad");
			GOSklad.Validator=new V3.RequiredValidator();
			GOSklad.DataSource.Type.Add( V2.Persons.SkladType._Sklad );
			GOSklad.DataSource.Type.Add( V2.Persons.SkladType._SkladMaterials );
			GOSklad.DataSource.Type.Add( V2.Persons.SkladType._SkladProduced );
			GOSklad.DataSource.Type.Enabled = GOSklad.DataSource.Type.Fixed = true;
			GOSklad.V3EV_Changed+=new V3.ChangedEventHandler(Sklad_V3EV_Changed);
			GOSklad.V3EV_BeforeSearch+=new EventHandler(Sklad_V3EV_BeforeSearch);
			GOSklad.NextControl=GPSklad;


			//Склад получателя
			GPSklad.Binder = new V3.Binder(sz_prm, "_GPSklad");
			GPSklad.Validator=new V3.RequiredValidator();
			GPSklad.DataSource.Type.Add( V2.Persons.SkladType._Sklad );
			GPSklad.DataSource.Type.Add( V2.Persons.SkladType._SkladMaterials );
			GPSklad.DataSource.Type.Add( V2.Persons.SkladType._SkladProduced );
			GPSklad.DataSource.Type.Enabled = GPSklad.DataSource.Type.Fixed = true;
			GPSklad.V3EV_Changed+=new V3.ChangedEventHandler(Sklad_V3EV_Changed);
			GPSklad.V3EV_BeforeSearch+=new EventHandler(Sklad_V3EV_BeforeSearch);
			GPSklad.NextControl=Resource;


			//Ресурс
			Resource.Binder = new V3.Binder(sz_prm, "_Resource");
			Resource.Validator = new V3.RequiredValidator();
			Resource.V3EV_BeforeSearch+=new EventHandler(Resource_V3EV_BeforeSearch);
			Resource.V3EV_Changed+=new V3.ChangedEventHandler(Resource_V3EV_Changed);
			Resource.PreRender+=new EventHandler(Resource_PreRender);
			Resource.DataSource.Root.Enabled=Resource.DataSource.Root.Fixed=true;
			Resource.DataSource.Root.Add(2);
			Resource.NextControl=Kolichestvo;

			//Количество
			Kolichestvo.Binder = new V3.Binder(sz_prm, "_Kolichestvo");
			Kolichestvo.Validator = new V3.RequiredValidator();
			Kolichestvo.PreRender+=new EventHandler(Kolichestvo_PreRender);
			Kolichestvo.V3EV_Changed+=new V3.ChangedEventHandler(Kolichestvo_V3EV_Changed);
			Kolichestvo.NextControl=Unit;

			//Единица измерения
			Unit.Binder = new V3.Binder(sz_prm, "_Unit");
			Unit.Validator = new V3.RequiredValidator();
			if (!postRequest && sz_prm._Resource.Length>0) sz_prm.Resource.FillUnitsItems(Unit.Items);

			//Требуется доставка
			Dostavka.Binder = new V3.Binder(sz_prm, "_Dostavka");
			Dostavka.PreRender+=new EventHandler(Dostavka_PreRender);
			Dostavka.V3EV_Changed+=new V3.ChangedEventHandler(Dostavka_V3EV_Changed);
		}

		private void Resource_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			//нужно сменить единицу измерения
			Unit.Items.Clear();
			if (sz_prm._Resource.Length>0)
			{
				sz_prm.Resource.FillUnitsItems(Unit.Items);

				if (Unit.Items.Count==1)
					Unit.ValueInt = int.Parse(Unit.Items.Keys[0]);

				Kolichestvo.RefreshRequired=true;
			}
			Unit.RefreshRequired=true;
		}


		//ресурс
		private void Resource_PreRender(object sender, EventArgs e)
		{
			if(sz_prm._Resource.Length>0 && sz_prm._GPSklad.Length>0)
				if(!(sz_prm._Resource.Equals(sz_prm.GPSklad._Resource) || sz_prm.GPSklad.Resource.ParentOf(sz_prm._Resource)))
					Resource.Ntf.Add("Не соответствует складу получателя");
		}
		private void Resource_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(GPSklad.Value.Length>0)
			{
				V2.Persons.Sklad2 sklad=new V2.Persons.Sklad2(GPSklad.Value);
				Resource.DataSource.Root.Add(sklad._Resource,FOptItemFlags.ChildOf|FOptItemFlags.Equals);
				Resource.DataSource.Root.Enabled=Resource.DataSource.Root.Fixed=true;
			}
		}

		//количество
		private void Kolichestvo_PreRender(object sender, EventArgs e)
		{
			if (sz_prm._Resource.Length>0 && sz_prm._Unit.Length>0)
				Kolichestvo.MinScale=Kolichestvo.MaxScale=sz_prm.Resource.GetScale4Unit(sz_prm._Unit,0);//	Resource.GetScale4Unit(pos._Unit,3)
			else
				Kolichestvo.MinScale=Kolichestvo.MaxScale=0;
		}


		private void Sklad_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//Установим распорядителя склада если он еще не определен
			if(sz_prm._Firm.Length==0 && e.NewValue.Length>0)
			{
				V2.Persons.Sklad2 sklad=new V2.Persons.Sklad2(e.NewValue);
				sz_prm._Firm=sklad._Rasporyaditel;
			}
			//при смене склада обновим ресурс, т.к. может не соответствовать складу
			if(e.NewValue.Length>0)
				Resource.RefreshRequired=true;
		}


		private void Sklad_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			//перед выбором склада установим фильтр по распорядителю
			if(sz_prm._Firm.Length>0)
			{
				((V3.Sklad)sender).DataSource.Rasporyaditel.Add(sz_prm.Firm.ID);
				((V3.Sklad)sender).DataSource.Rasporyaditel.Enabled=((V3.Sklad)sender).DataSource.Rasporyaditel.Fixed=true;
			}
			//Действующие склады
            ((V3.Sklad)sender).DataSource.StoreActual.Value=(sz_prm._Date.Length == 0 ? DateTime.Today : sz_prm.Date);
            ((V3.Sklad)sender).DataSource.StoreActual.Enabled = ((V3.Sklad)sender).DataSource.StoreActual.Fixed = true;


			//Исеют имя
			((V3.Sklad)sender).DataSource.NoName.Enabled =
				((V3.Sklad)sender).DataSource.NoName.Inverse =
				((V3.Sklad)sender).DataSource.NoName.Fixed=true;
		}

		private void Date_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Firm.RefreshRequired = true;
		}


		private void Firm_PreRender( object sender, EventArgs e )
		{
			SetPersonValidAtNtf(Firm, sz_prm._Firm, sz_prm._Date);
		}


		protected void Firm_V3EV_BeforeSearch( object sender, EventArgs e )
		{
			SetPersonRestrictions(Firm, sz_prm._Date);
		}

		private void Firm_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			sz_prm._GPSklad="";
			sz_prm._GOSklad="";
		}

		private void Kolichestvo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

		private void Month_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}


		protected override bool CopyDataFrom(string _doc)
		{
			if(_doc!=null&&Regex.IsMatch(_doc,"^\\d+$"))
			{

				V2.Docs.SZ.SZTransfer doc = new V2.Docs.SZ.SZTransfer(_doc);
				if(!doc.Unavailable&&!doc.DataUnavailable)
				{
					sz_prm._Firm=doc._Firm;
					sz_prm._GOSklad=doc._GOSklad;
					sz_prm._GPSklad=doc._GPSklad;
					sz_prm._Resource=doc._Resource;
					sz_prm._Unit=doc._Unit;
					sz_prm._Kolichestvo=doc._Kolichestvo;
					sz_prm._Month=doc._Month;
					sz_prm._Description = doc._Description;
					sz_prm._Dostavka=doc._Dostavka;

				}
			}
			return true;
		}

		private void Dostavka_PreRender(object sender, EventArgs e)
		{
			if(sz_prm._GOSklad.Length>0 && sz_prm._GPSklad.Length>0)
			if(!sz_prm.GOSklad._Place.Equals(sz_prm.GPSklad._Place) && sz_prm.Dostavka==false)
				Dostavka.Ntf.Add("Склады расположены на разных местах хранения!");
			else if(sz_prm.GOSklad._Place.Equals(sz_prm.GPSklad._Place) && sz_prm.Dostavka==true)
				Dostavka.Ntf.Add("Склады расположены на одном месте хранения!");
		}

		private void Dostavka_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}
	}
}
