using System;
using System.Collections.Specialized;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace SZ
{
	public partial class SzZdPlanPage : V3.DocPage
	{
		protected V3.Date DateDoc;
		public V2.Docs.SZ.SzZdPlan sz;

		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc =sz=new V2.Docs.SZ.SzZdPlan(EntityID.ToString());
		}

		protected override bool CopyDataFrom(string _doc)
		{
			sz.FillFromDoc(_doc);
			return true;
		}

		protected override void V3_Init()
		{
			base.V3_Init ();

			if(!postRequest )
			{
//				if(Request.QueryString["docid"]!=null && Request.QueryString["docid"].Length>0)
//					sz.FillFromDoc(Request.QueryString["docid"]);

				if(!IsInDocView)
					V3CS_SetFocus("MonthShip");
				if(doc.New)
					sz._Date=Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Today);

				MonthShip.ReadOnly=
				Prodavets.ReadOnly=
				Pokupatel.ReadOnly=
				Dogovor.ReadOnly=
				Resource.ReadOnly=
				Kolichestvo.ReadOnly=
				Unit.ReadOnly=
				Country.ReadOnly=
				GP.ReadOnly=
				GPWesel.ReadOnly=
				GPOkpo.ReadOnly=
				GPPostAddress.ReadOnly=
				GPNote.ReadOnly=
				AgentRF.ReadOnly=
				AgentOutBorder.ReadOnly=
				GPBorderWesel.ReadOnly=
				AdvNote.ReadOnly=	!DocEditable;

				if (sz._Resource.Length>0)
					sz.Resource.FillUnitsItems(Unit.Items);
			}

			DateDoc.V3EV_Changed += new ChangedEventHandler(DateDoc_V3EV_Changed);

			//3 Месяц отгрузки
			MonthShip.Binder = new V3.Binder(sz, "_MonthShip");
			MonthShip.Validator = new V3.RequiredValidator();
			MonthShip.NextControl=Prodavets;
			MonthShip.V3EV_Changed+=new V3.ChangedEventHandler(MonthShip_V3EV_Changed);

			//4 Продавец
			Prodavets.Binder = new V3.Binder(sz, "_Prodavets");
			Prodavets.V3EV_Changed+=new V3.ChangedEventHandler(Prodavets_V3EV_Changed);
			Prodavets.V3EV_BeforeSearch+=new EventHandler(Prodavets_V3EV_BeforeSearch);
			Prodavets.PreRender+=new EventHandler(Prodavets_PreRender);
			//Prodavets.DataSource.AllBProject.Enabled=Prodavets.DataSource.AllBProject.Fixed=true;
			Prodavets.NextControl=Pokupatel;

			//5 Покупатель
			Pokupatel.Binder = new V3.Binder(sz, "_Pokupatel");
			Pokupatel.V3EV_Changed+=new V3.ChangedEventHandler(Pokupatel_V3EV_Changed);
			Pokupatel.V3EV_BeforeSearch+=new EventHandler(Pokupatel_V3EV_BeforeSearch);
			Pokupatel.PreRender+=new EventHandler(Pokupatel_PreRender);
			Pokupatel.NextControl=Dogovor;

			//6 Договор
			Dogovor.Binder = new V3.Binder(sz, "_Dogovor");
			SetBaseDocTypes( Dogovor, sz.DogovorField._ID );
			Dogovor.V3EV_Changed+=new V3.ChangedEventHandler(Dogovor_V3EV_Changed);
			Dogovor.V3EV_BeforeSearch+=new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.NextControl=Resource;

			//7 Продукт
			Resource.Binder = new V3.Binder(sz, "_Resource");
			Resource.Validator = new V3.RequiredValidator();
			Resource.DataSource.Root.Add(2);
			Resource.V3EV_Changed+=new V3.ChangedEventHandler(Resource_V3EV_Changed);
			Resource.NextControl=Kolichestvo;
//			Resource.PreRender+=new EventHandler(Resource_PreRender);
//			Resource.DataSource.Root.Enabled=Resource.DataSource.Root.Fixed=true;

			//8 Единица измерения
			Unit.Binder = new V3.Binder(sz, "_Unit");
			Unit.Validator = new V3.RequiredValidator();
			Unit.V3EV_Changed+=new V3.ChangedEventHandler(Unit_V3EV_Changed);
			Unit.NextControl=Kolichestvo;

			//9 Количество
			Kolichestvo.Binder = new V3.Binder(sz, "_Kolichestvo");
			Kolichestvo.Validator = new V3.RequiredValidator();
			Kolichestvo.MinValue="0";
			Kolichestvo.MinScale=(sz._Resource.Length>0&&sz._Unit.Length>0)?sz.Resource.GetScale4Unit(sz._Unit,3):3;
			Kolichestvo.V3EV_Changed+=new V3.ChangedEventHandler(Kolichestvo_V3EV_Changed);
			//Kolichestvo.NextControl=GP;

			//10 Страна назначения
			Country.Binder = new V3.Binder(sz, "_Country");
			Country.Validator = new V3.RequiredValidator();
			Country.DataSource.CountriesOnly.Enabled=Country.DataSource.CountriesOnly.Fixed=true;
			Country.V3EV_Changed+=new V3.ChangedEventHandler(Country_V3EV_Changed);
			Country.NextControl=AdvNote;

			//11 Грузополучатель
			GP.Binder = new V3.Binder(sz, "_GP");
			GP.Validator = new V3.RequiredValidator();
			GP.PreRender+=new EventHandler(GP_PreRender);
			GP.V3EV_Changed+=new V3.ChangedEventHandler(GP_V3EV_Changed);
			GP.V3EV_BeforeSearch+=new EventHandler(GP_V3EV_BeforeSearch);
			GP.NextControl=GPPostAddress;

			//12 Код получателя
			GPRwId.Binder = new V3.Binder(sz, "_GPRwId");
			GPRwId.NextControl=GPWesel;

			//13 Станция назначения
			GPWesel.Binder = new V3.Binder(sz, "_GPWesel");
			GPWesel.Validator = new V3.RequiredValidator();
			GPWesel.DataSource=new V3.Dso4Select.TRWesel();
			GPWesel.V3EV_BeforeSearch+=new EventHandler(GPWesel_V3EV_BeforeSearch);
			GPWesel.V3EV_Changed+=new V3.ChangedEventHandler(GPWesel_V3EV_Changed);
			GPWesel.NextControl=GPBorderWesel;

			//14 Станция погранперехода
			GPBorderWesel.DataSource=new V3.Dso4Select.TRWesel();
			GPBorderWesel.V3EV_Changed+=new V3.ChangedEventHandler(GPBorderWesel_V3EV_Changed);
			((V3.Dso4Select.TRWesel)GPBorderWesel.DataSource).PogranPerehod.Enabled=((V3.Dso4Select.TRWesel)GPBorderWesel.DataSource).PogranPerehod.Fixed=true;
			GPBorderWesel.NextControl=GPNote;

			//15 Код ОКПО
			GPOkpo.Binder = new V3.Binder(sz, "_GPOkpo");
			GPOkpo.NextControl=GPPostAddress;

			//16 Почтовый адрес
			GPPostAddress.Binder = new V3.Binder(sz, "_GPPostAddress");
			GPPostAddress.Validator = new V3.RequiredValidator();
			GPPostAddress.V3EV_BeforeSearch+=new EventHandler(GPPostAddress_V3EV_BeforeSearch);
			GPPostAddress.DataSource.Type.Add(13);
			GPPostAddress.DataSource.Type.Enabled=GPPostAddress.DataSource.Type.Fixed=true;
			GPPostAddress.V3EV_Changed+=new V3.ChangedEventHandler(GPPostAddress_V3EV_Changed);
			GPPostAddress.NextControl=GPWesel;

			//17 Особые отметки
			GPNote.Binder = new V3.Binder(sz, "_GPNote");
			GPNote.NextControl=AgentRF;

			//18 Экспедитор по РЖД
			AgentRF.Binder = new V3.Binder(sz, "_AgentRF");
			AgentRF.Validator = new V3.RequiredValidator();
			AgentRF.PreRender+=new EventHandler(AgentRF_PreRender);
			AgentRF.V3EV_BeforeSearch+=new EventHandler(AgentRF_V3EV_BeforeSearch);
			AgentRF.NextControl=AgentOutBorder;

			//19 Экспедиторы за территорией РФ
			AgentOutBorder.Binder = new V3.Binder(sz, "_AgentOutBorder");
			AgentOutBorder.NextControl=Country;

			//20 Дополнительные сведения
			AdvNote.Binder = new V3.Binder(sz, "_AdvNote");
		}


		private void DateDoc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			Prodavets.RefreshRequired = Pokupatel.RefreshRequired = GP.RefreshRequired = AgentRF.RefreshRequired = true;
		}

		private void Prodavets_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sz._Prodavets=e.NewValue;

//			if (sz._Persons.Length>0&&sz._Pokupatel.Length==0)
//			{
//				System.Collections.Specialized.StringCollection personDocs=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._Persons);
//				if 	(personDocs.Count==2) {ChangeWeakSwap(0, personDocs);Prodavets_Changed();return;}
//			} //проставляем второе лицо по документу
			//if (sz._Prodavets.Equals(sz._Pokupatel) && sz._Prodavets.Length>0){SwapFullInfo(0,e.OldValue); return;} // меняем местами лиц

			//Prodavets_Changed();
			if (sz._Dogovor.Length==0) Dogovor.TryFindSingleValue();
		}

		private void Pokupatel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			sz._Pokupatel=e.NewValue;

//			if (sz._Persons.Length>0&&sz._Prodavets.Length==0)
//			{
//				System.Collections.Specialized.StringCollection personDocs=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._Persons);
//				if 	(personDocs.Count==2) {ChangeWeakSwap(1, personDocs); Pokupatel_Changed(); return;}
//			}  //проставляем второе лицо по документу


			//if (sz._Prodavets.Equals(sz._Pokupatel) && sz._Pokupatel.Length>0){SwapFullInfo(1,e.OldValue); return;} // меняем местами лиц
			//Pokupatel_Changed();

			if (sz._Dogovor.Length==0) Dogovor.TryFindSingleValue();
		}

		private void Dogovor_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if(sz._Dogovor.Length>0)
			{
				//заполним продавца
				if(!sz._Prodavets.Equals(sz.Dogovor._Person1))
					sz._Prodavets=sz.Dogovor._Person1;

				//заполним покупателя
				if(!sz._Pokupatel.Equals(sz.Dogovor._Person2))
					sz._Pokupatel=sz.Dogovor._Person2;
			}
		}


		protected override void RemoveListItem(string listID, string item)
		{
			switch(listID)
			{
				case "zdfgsdf":

					StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._GPBorderWesel);
					if(col.Contains(item))
					{
						col.Remove(item);
						sz._GPBorderWesel = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
						Refresh("GPBorderWeselData", new V3.RenderDelegate(RenderGPBorderWeselData));
					}
					break;
				default: base.RemoveListItem (listID, item); break;
			}
		}

		protected void RenderGPBorderWeselData(System.IO.TextWriter w)
		{
			RenderWeselHTML(w,sz._GPBorderWesel,"zdfgsdf",!DocEditable);
		}

		private void GPBorderWesel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (GPBorderWesel.Value.Length==0) return;
			GPBorderWesel.Value="";
			GPBorderWesel.ValueText="";

			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(sz._GPBorderWesel);
			if(col.Contains(e.NewValue)) return;
			col.Add(e.NewValue);
			sz._GPBorderWesel = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			Refresh("GPBorderWeselData", new V3.RenderDelegate(RenderGPBorderWeselData));
		}

		private void Resource_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			//нужно сменить единицу измерения
			Unit.Items.Clear();
			if (sz._Resource.Length>0)
			{
				sz.Resource.FillUnitsItems(Unit.Items);

				if (Unit.Items.Count==1)
				{
					Unit.ValueInt = int.Parse(Unit.Items.Keys[0]);
					Kolichestvo.NextControl=GP;
				}
				else
					Kolichestvo.NextControl=Unit;
			}
			Unit.RefreshRequired=true;

			if(sz._Resource.Length>0&&sz._Unit.Length>0)
			{
				Kolichestvo.MinScale=sz.Resource.GetScale4Unit(sz._Unit,3);
				Kolichestvo.RefreshRequired=true;
			}
		}

		private void Prodavets_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(Prodavets, sz._Date);
		}

		private void Pokupatel_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(Pokupatel, sz._Date);
		}

		private void GP_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(GP, sz._Date);
		}

		private void AgentRF_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			SetPersonRestrictions(AgentRF, sz._Date);
		}

		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(sz._Prodavets.Length>0)
			{
				Dogovor.DataSource.Person.Add(sz.Prodavets.ID);
				Dogovor.DataSource.Person.Enabled=Dogovor.DataSource.Person.Fixed=true;
			}

			if(sz._Pokupatel.Length>0)
			{
				Dogovor.DataSource.Person.Add(sz.Pokupatel.ID);
				Dogovor.DataSource.Person.Enabled=Dogovor.DataSource.Person.Fixed=true;
			}

		}

		private void Unit_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if(sz._Resource.Length>0&&sz._Unit.Length>0)
			{
				Kolichestvo.MinScale=sz.Resource.GetScale4Unit(sz._Unit,3);
				Kolichestvo.RefreshRequired=true;
			}
		}

		private void Prodavets_PreRender(object sender, EventArgs e)
		{
			if( sz._Prodavets.Length > 0 )
			{
				if( sz._Dogovor.Length > 0 && !sz.Dogovor.Unavailable )
					if( sz.Dogovor.GetPersonIndex( sz._Prodavets ) <= (sz.Dogovor.DataUnavailable ? -1 : 0) )
						Prodavets.Ntf.Add( NTF_SmthIsNotMatchDogovor );

				SetPersonValidAtNtf(Prodavets, sz._Prodavets, sz._Date);
			}
		}

		private void Pokupatel_PreRender(object sender, EventArgs e)
		{
			if( sz._Pokupatel.Length > 0 )
			{
				if( sz._Dogovor.Length > 0 && !sz.Dogovor.Unavailable )
					if( sz.Dogovor.GetPersonIndex( sz._Pokupatel ) <= (sz.Dogovor.DataUnavailable ? -1 : 0) )
						Pokupatel.Ntf.Add( NTF_SmthIsNotMatchDogovor );

				SetPersonValidAtNtf(Pokupatel, sz._Pokupatel, sz._Date);
			}
		}

		private void GP_PreRender( object sender, EventArgs e )
		{
			SetPersonValidAtNtf(GP, sz._GP, sz._Date);
		}

		private void AgentRF_PreRender( object sender, EventArgs e )
		{
			SetPersonValidAtNtf(AgentRF, sz._AgentRF, sz._Date);
		}

		private void GP_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			sz._GPRwId="";
			sz._GPAddress="";
			sz._GPOkpo="";
			GPOkpo.RefreshRequired=GPRwId.RefreshRequired=GPPostAddress.RefreshRequired=true;

			if(sz._GP.Length==0) return;
			V2.Person.Card crd=sz.GP.GetCard(sz._Date.Length==0?DateTime.Today:sz.Date);
			if(crd !=null)
				sz._GPRwId=crd._KodRW;
			sz._GPOkpo=sz.GP._Okpo;

			GPPostAddress.TryFindSingleValue();
		}

		private void GPPostAddress_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if(sz._GP.Length>0)
			{
				GPPostAddress.DataSource.Person.Add(sz.GP.ID);
				GPPostAddress.DataSource.Person.Enabled=GPPostAddress.DataSource.Person.Fixed=true;
			}
		}

		private void GPPostAddress_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//if(sz._GP.Length==0 && sz._GPPostAddress.Length>0)
			//	sz._GP=sz.GPPostAddress._PersonId;
		}

		private void Kolichestvo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			//GP.SetFocus();
		}

		private void GPWesel_V3EV_BeforeSearch(object sender, EventArgs e)
		{
		}

		private void GPWesel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if(sz._Country.Length==0 && sz._GPWesel.Length>0)
				sz._Country=sz.GPWesel._Area;
		}

		private void Country_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

		private void MonthShip_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

	}
}
