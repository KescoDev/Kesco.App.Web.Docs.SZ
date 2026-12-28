using System;
using System.Collections;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
using System.Text.RegularExpressions;
using Kesco.Lib.Log;


namespace docs.SZ
{
	public partial class sz5 : SZPage
	{
		protected V2.Docs.SZ.SZ5_ sz;
		protected V3.Person PoluchatelName;
	    private int Date11;
        private int Date12;
        private int Date14;
        private int Date17;
        protected FieldsStateModel fieldsStateModel { get; set; }

        protected class FieldsStateModel
        {
            public string Summa1Name { get; set; }
            public string Summa2Name { get; set; }
            public string Summa4Name { get; set; }
            public string Summa6Name { get; set; }
            public string Summa7Name { get; set; }

            public bool Summa1Visible { get; set; }
            public bool Summa2Visible { get; set; }
            public bool Summa3Visible { get; set; }
            public bool Summa4Visible { get; set; }
            public bool Summa5Visible { get; set; }
            public bool Summa6Visible { get; set; }
            public bool Summa7Visible { get; set; }
        }

        private void SetFieldsStateModel()
        {

            fieldsStateModel = new FieldsStateModel();
            Date11 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date11"]);
            Date12 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date12"]);
            Date14 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date14"]);
            Date17 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date17"]);

            var _texPeriodDate = new DateTime();
            if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
            else
            {
                var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
            }

            var label = "KBK1";

            try
            {


                KBK1.Value = sz._Summa1.Length > 0
                    ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01)
                        ? V2.Docs.SZ.SZ5_.KBK8
                        : V2.Docs.SZ.SZ5_.KBK1
                    : "";
                label = "KBK2";
                KBK2.Value = sz._Summa2.Length > 0
                    ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01)
                        ? V2.Docs.SZ.SZ5_.KBK9
                        : V2.Docs.SZ.SZ5_.KBK2
                    : "";
                label = "KBK3";
                KBK4.Value = sz._Summa4.Length > 0
                    ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01)
                        ? V2.Docs.SZ.SZ5_.KBK10
                        : V2.Docs.SZ.SZ5_.KBK4
                    : "";
                label = "KBK4";
                KBK6.Value = sz._Summa6.Length > 0
                    ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01)
                        ? V2.Docs.SZ.SZ5_.KBK11
                        : V2.Docs.SZ.SZ5_.KBK6
                    : "";
                label = "KBK5";
                KBK7.Value = sz._Summa7.Length > 0
                    ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01)
                        ? V2.Docs.SZ.SZ5_.KBK12
                        : V2.Docs.SZ.SZ5_.KBK7
                    : "";

            }
            catch (Exception ex)
            {
                Kesco.Lib.Log.Logger.WriteEx(new DetailedException(ex.Message + "[label:" + label + "]", ex));
            }

            if (_texPeriodDate < new DateTime(Date17, 01, 01) && _texPeriodDate != DateTime.MinValue)
            {
                fieldsStateModel.Summa1Name = ResourceAccessor.GetResourceString("label",
                                            System.Configuration.ConfigurationSettings.
                                                AppSettings["Summa1_old"], Request.Url.AbsolutePath);

                fieldsStateModel.Summa2Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa2_old"], Request.Url.AbsolutePath);
                fieldsStateModel.Summa4Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa4_old"], Request.Url.AbsolutePath);
                fieldsStateModel.Summa6Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa6_old"], Request.Url.AbsolutePath);
                fieldsStateModel.Summa7Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa7_old"], Request.Url.AbsolutePath);
            }

            if (_texPeriodDate >= new DateTime(Date17, 01, 01) || _texPeriodDate == DateTime.MinValue)
            {
                
                fieldsStateModel.Summa2Visible = fieldsStateModel.Summa1Visible = fieldsStateModel.Summa7Visible = fieldsStateModel.Summa6Visible = fieldsStateModel.Summa4Visible = true;
                fieldsStateModel.Summa3Visible = fieldsStateModel.Summa5Visible = false;

               
                try
                {

                
                label = "Summa1";
                fieldsStateModel.Summa1Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa1"], Request.Url.AbsolutePath);

                label = "Summa2";
                fieldsStateModel.Summa2Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa2"], Request.Url.AbsolutePath);

                label = "Summa4";
                fieldsStateModel.Summa4Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa4"], Request.Url.AbsolutePath);

                label = "Summa6";
                fieldsStateModel.Summa6Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa6"], Request.Url.AbsolutePath);

                label = "Summa7";
                fieldsStateModel.Summa7Name = ResourceAccessor.GetResourceString("label",
                                                                System.Configuration.ConfigurationSettings.
                                                                    AppSettings["Summa7"], Request.Url.AbsolutePath);
                }
                catch (Exception ex)
                {

                    Kesco.Lib.Log.Logger.WriteEx(new DetailedException(ex.Message + "[label:" + label + "]", ex));
                }
            }
            else if (_texPeriodDate >= new DateTime(Date14, 01, 01))
            {
                fieldsStateModel.Summa2Visible = fieldsStateModel.Summa6Visible = true;
                fieldsStateModel.Summa1Visible = fieldsStateModel.Summa3Visible = fieldsStateModel.Summa4Visible = fieldsStateModel.Summa5Visible = fieldsStateModel.Summa7Visible = false;
            }
            else if (_texPeriodDate >= new DateTime(Date12, 01, 01))
            {
                fieldsStateModel.Summa2Visible = fieldsStateModel.Summa6Visible = fieldsStateModel.Summa3Visible = true;
                fieldsStateModel.Summa1Visible = fieldsStateModel.Summa4Visible = fieldsStateModel.Summa5Visible = fieldsStateModel.Summa7Visible = false;

            }
            else if (_texPeriodDate >= new DateTime(Date11, 01, 01))
            {
                fieldsStateModel.Summa2Visible = fieldsStateModel.Summa6Visible = fieldsStateModel.Summa3Visible = fieldsStateModel.Summa5Visible = true;
                fieldsStateModel.Summa1Visible = fieldsStateModel.Summa4Visible = fieldsStateModel.Summa7Visible = false;
            }
            else
            {
                fieldsStateModel.Summa4Visible = fieldsStateModel.Summa1Visible = fieldsStateModel.Summa2Visible = fieldsStateModel.Summa6Visible = fieldsStateModel.Summa3Visible = fieldsStateModel.Summa5Visible = fieldsStateModel.Summa7Visible = true;
            }
        }

		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc=_sz=sz=new V2.Docs.SZ.SZ5_(EntityID.ToString());
		}

		protected override void V3_Init()
		{
            Date11 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date11"]);
            Date12 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date12"]);
            Date14 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date14"]);
            Date17 = Convert.ToInt32(System.Configuration.ConfigurationSettings.AppSettings["Date17"]);

			_DataPlatezha=DataPlatezha;
			_Platelschik=Platelschik;

			PoluchatelName = new V3.Person();
			_PoluchatelName=PoluchatelName;
			_PoluchatelRS=PoluchatelRS;
			_PoluchatelBankName = PoluchatelBankName;

			_Period=Period;
			_NaznacheniePlatezha=NaznacheniePlatezha;

            base.V3_Init();

			sz = (V2.Docs.SZ.SZ5_)_sz;

			Summa.Binder = new V3.Binder(sz ,"_Summa");
			Summa.MinScale = sz.SummaField.DecimalScale;

			PayerStatus.Binder = new V3.Binder(sz ,"_PayerStatus");
			PayerStatus.V3EV_Changed+=new ChangedEventHandler(PayerStatus_V3EV_Changed);
			if(!postRequest)sz.PayerStatusField.FillItems(PayerStatus.Items);

			Platelschik.V3EV_Changed+=new V3.ChangedEventHandler(Platelschik_V3EV_Changed);
			Platelschik.PreRender+=new EventHandler(Platelschik_PreRender);
			

			PoluchatelName.V3EV_Changed+=new V3.ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelName.PreRender+=new EventHandler(Poluchatel_PreRender);
			PoluchatelName.Page = this;
			v3Controls.Add(PoluchatelName.ID, PoluchatelName);

			PoluchatelINN.Binder = new V3.Binder(sz, "_Poluchatel");
			PoluchatelINN.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelINN.V3EV_Changed+=new V3.ChangedEventHandler(Poluchatel_V3EV_Changed);
			PoluchatelINN.Master=PoluchatelName;
			PoluchatelKPP.Master=PoluchatelName;
			

			PoluchatelRS.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelRS_V3EV_Changed);
			PoluchatelRS.PreRender+=new EventHandler(PoluchatelRS_PreRender);
            PoluchatelRS.DataSource.Date = _DataPlatezha.ValueDateTime;
            //PoluchatelRS.DataSource.TypePerson = sz.Poluchatel._Type;
			
			PoluchatelBankFilial.Master=PoluchatelRS;

			PoluchatelBankName.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankName.PreRender+=new EventHandler(PoluchatelBank_PreRender);

			PoluchatelBankBIK.Binder = new V3.Binder(sz,"_PoluchatelBank");
			PoluchatelBankBIK.DataSource.Type.Value=V2.Persons.PersonTypes.Bank;
			PoluchatelBankBIK.DataSource.Type.Enabled = PoluchatelBankBIK.DataSource.Type.Fixed = true;
			PoluchatelBankBIK.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelBankBIK.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankBIK.Master=PoluchatelBankName;

			PoluchatelBankKS.Binder = new V3.Binder(sz,"_PoluchatelBank");
			PoluchatelBankKS.DataSource.Type.Value=V2.Persons.PersonTypes.Bank;
			PoluchatelBankKS.DataSource.Type.Enabled = PoluchatelBankKS.DataSource.Type.Fixed = true;
			PoluchatelBankKS.V3EV_BeforeSearch += new EventHandler(Person_V3EV_BeforeSearch);
			PoluchatelBankKS.V3EV_Changed+=new V3.ChangedEventHandler(PoluchatelBank_V3EV_Changed);
			PoluchatelBankKS.Master=PoluchatelBankName;
			

			Period.Binder = new V3.Binder(sz,"_Period");

			NaznacheniePlatezha.V3EV_Changed+=new ChangedEventHandler(NaznacheniePlatezha_V3EV_Changed);

			PoluchatelOKATO.Binder = new V3.Binder(sz,"_PoluchatelOKATO");
			PoluchatelOKATO.V3EV_Changed+=new ChangedEventHandler(PoluchatelOKATO_V3EV_Changed);

            PoluchatelOKTMO.Binder = new V3.Binder(sz, "_PoluchatelOKTMO");
            PoluchatelOKTMO.V3EV_Changed += new ChangedEventHandler(PoluchatelOKTMO_V3EV_Changed);

            PoluchatelOKATO.PreRender += new EventHandler(PoluchatelOKATO_PreRender);
            PoluchatelOKTMO.PreRender += new EventHandler(PoluchatelOKTMO_PreRender);

            Summa1.Binder = new V3.Binder(sz,"_Summa1");
			Summa1.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			Summa2.Binder = new V3.Binder(sz,"_Summa2");
			Summa2.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			Summa3.Binder = new V3.Binder(sz,"_Summa3");
			Summa3.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			Summa4.Binder = new V3.Binder(sz,"_Summa4");
			Summa4.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			Summa5.Binder = new V3.Binder(sz,"_Summa5");
			Summa5.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			Summa6.Binder = new V3.Binder(sz,"_Summa6");
			Summa6.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			Summa7.Binder = new V3.Binder(sz,"_Summa7");
			Summa7.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			Summa8.Binder = new V3.Binder(sz,"_SumDistrib");


			KBK1.PreRender+=new EventHandler(KBK1_PreRender);
			KBK1.Master=Summa1;
			KBK2.PreRender+=new EventHandler(KBK2_PreRender);
			KBK2.Master=Summa2;
			KBK3.PreRender+=new EventHandler(KBK3_PreRender);
			KBK3.Master=Summa3;
			KBK4.PreRender+=new EventHandler(KBK4_PreRender);
			KBK4.Master=Summa4;
			KBK5.PreRender+=new EventHandler(KBK5_PreRender);
			KBK5.Master=Summa5;
			KBK6.PreRender+=new EventHandler(KBK6_PreRender);
			KBK6.Master=Summa6;
			KBK7.PreRender+=new EventHandler(KBK7_PreRender);
			KBK7.Master=Summa7;

			RegNum1.Binder = new V3.Binder(sz,"_RegNum1");
			RegNum1.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			RegNum1.Master=Summa1;
			RegNum2.Binder = new V3.Binder(sz,"_RegNum2");
			RegNum2.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			RegNum2.Master=Summa2;
			RegNum3.Binder = new V3.Binder(sz,"_RegNum3");
			RegNum3.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			RegNum3.Master=Summa3;
			RegNum4.Binder = new V3.Binder(sz,"_RegNum4");
			RegNum4.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			RegNum4.Master=Summa4;
			RegNum5.Binder = new V3.Binder(sz,"_RegNum5");
			RegNum5.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			RegNum5.Master=Summa5;
			RegNum6.Binder = new V3.Binder(sz,"_RegNum6");
			RegNum6.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			RegNum6.Master=Summa6;
			RegNum7.Binder = new V3.Binder(sz,"_RegNum7");
			RegNum7.V3EV_Changed+=new V3.ChangedEventHandler(Summa1_V3EV_Changed);
			RegNum7.Master=Summa7;


			Summa.ReadOnly =
			Summa8.ReadOnly = true;

			PayerStatus.ReadOnly =
			DataPlatezha.ReadOnly =
				Platelschik.ReadOnly =
				PoluchatelName.ReadOnly =
				PoluchatelINN.ReadOnly =
				PoluchatelOKATO.ReadOnly=
                PoluchatelOKTMO.ReadOnly =
				PoluchatelRS.ReadOnly =
				PoluchatelBankName.ReadOnly =
				PoluchatelBankKS.ReadOnly =
				PoluchatelBankBIK.ReadOnly =
                Summa1.ReadOnly =
				KBK1.ReadOnly =
				RegNum1.ReadOnly =
				Summa2.ReadOnly =
				KBK2.ReadOnly =
				RegNum2.ReadOnly =
				Summa3.ReadOnly =
				KBK3.ReadOnly =
				RegNum3.ReadOnly =
				Summa4.ReadOnly =
				KBK4.ReadOnly =
				RegNum4.ReadOnly =
				Summa5.ReadOnly =
				KBK5.ReadOnly =
				RegNum5.ReadOnly =
				Summa6.ReadOnly =
				KBK6.ReadOnly =
				RegNum6.ReadOnly =
				Summa7.ReadOnly =
				KBK7.ReadOnly =
				RegNum7.ReadOnly =
				Period.ReadOnly =
				NaznacheniePlatezha.ReadOnly = !DocEditable;

			Platelschik.Validator = new V3.RequiredValidator();
			PoluchatelINN.Validator = new V3.RequiredValidator();
			
			PoluchatelBankKS.Validator =
			PoluchatelBankBIK.Validator = new V3.RequiredValidator(PoluchatelBankKS);

			RegNum1.Validator = new V3.RequiredWithValidator(Summa1);
			RegNum2.Validator = new V3.RequiredWithValidator(Summa2);
			RegNum3.Validator = new V3.RequiredWithValidator(Summa3);
			RegNum4.Validator = new V3.RequiredWithValidator(Summa4);
			RegNum5.Validator = new V3.RequiredWithValidator(Summa5);
			RegNum6.Validator = new V3.RequiredWithValidator(Summa6);
			RegNum7.Validator = new V3.RequiredWithValidator(Summa7);
			
	 		_Period.Validator = new V3.RequiredValidator();
			if (sz.PayerStatusField.IsRequired) PayerStatus.Validator = new V3.RequiredValidator();

            DataPlatezha.NextControl = Platelschik;
            Platelschik.NextControl = PoluchatelName;
            PoluchatelName.NextControl = PoluchatelINN.NextControl = PoluchatelBankName;
            PoluchatelRS.NextControl = PoluchatelOKTMO;
            PoluchatelOKTMO.NextControl = PoluchatelBankName;
            PoluchatelBankName.NextControl = PoluchatelBankBIK.NextControl = PoluchatelBankKS.NextControl = Period;
            Period.NextControl = NaznacheniePlatezha;
		    NaznacheniePlatezha.NextControl = DocDescription;

            Period.V3EV_Changed += new ChangedEventHandler(Period_V3EV_Changed);
			if(!postRequest)
			{
                if (!IsInDocView || EntityID < 0) DataPlatezha.SetFocus();

			    //SetSumFieldsCaptionsByTaxDate();

			    SetFieldsStateModel();
			}


				
		}
       
        private void SetSumFieldsCaptionsByTaxDate()
        {
            var _texPeriodDate = new DateTime();
            var jsScript = "";
            if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
            else
            {
                var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
            }


            if (!string.IsNullOrEmpty(oldTaxDate.Value))
            {
                if ((Convert.ToInt32(oldTaxDate.Value) < Date17 && _texPeriodDate >= new DateTime(Date17, 01, 01)) || (Convert.ToInt32(oldTaxDate.Value) >= Date17 && _texPeriodDate < new DateTime(Date17, 01, 01)))
                {
                    Summa1.Value = "";
                    Summa2.Value = "";
                    Summa4.Value = "";
                    Summa6.Value = "";
                    Summa7.Value = "";
                }
            }
            else if (_texPeriodDate < new DateTime(Date17, 01, 01) && postRequest)
            {
                Summa1.Value = "";
                Summa2.Value = "";
                Summa4.Value = "";
                Summa6.Value = "";
                Summa7.Value = "";
            }


            if ((_texPeriodDate >= new DateTime(Date11, 01, 01) && _texPeriodDate < new DateTime(Date17, 01, 01)))
            {
                jsScript += "document.getElementById('trSumma1').style.display = 'none';";
                jsScript += "document.getElementById('trSumma4').style.display = 'none';";
                jsScript += "document.getElementById('trSumma7').style.display = 'none';";

                if (postRequest)
                {
                    Summa1.Value = "";
                    Summa4.Value = "";
                    Summa7.Value = "";
                }
            }

            if (_texPeriodDate >= new DateTime(Date11, 01, 01) || _texPeriodDate == DateTime.MinValue)
            {


            }
            else
            {
                jsScript += string.Format(@"document.getElementById('tdLabelSumma1').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa1_old"], Request.Url.AbsolutePath));
                jsScript += string.Format(@"document.getElementById('tdLabelSumma4').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa4_old"], Request.Url.AbsolutePath));
                jsScript += string.Format(@"document.getElementById('tdLabelSumma7').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa7_old"], Request.Url.AbsolutePath));

                jsScript += "document.getElementById('trSumma1').style.display = '';";
                jsScript += "document.getElementById('trSumma4').style.display = '';";
                jsScript += "document.getElementById('trSumma7').style.display = '';";
            }


            if (_texPeriodDate >= new DateTime(Date12, 01, 01) || _texPeriodDate == DateTime.MinValue)
            {
                jsScript += "document.getElementById('trSumma5').style.display = 'none';";
                if (postRequest)
                {
                    Summa5.Value = "";
                }
            }
            else
                jsScript += "document.getElementById('trSumma5').style.display = '';";

            if (_texPeriodDate >= new DateTime(Date14, 01, 01) || _texPeriodDate == DateTime.MinValue)
            {
                if (postRequest)
                {
                    Summa3.Value = "";
                }
                jsScript += "document.getElementById('trSumma3').style.display = 'none';";
            }
            else
                jsScript += "document.getElementById('trSumma3').style.display = '';";


            if (_texPeriodDate >= new DateTime(Date17, 01, 01) || _texPeriodDate == DateTime.MinValue)
            {
                jsScript += string.Format(@"document.getElementById('tdLabelSumma1').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa1"], Request.Url.AbsolutePath));
                jsScript += string.Format(@"document.getElementById('tdLabelSumma4').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa4"], Request.Url.AbsolutePath));
                jsScript += string.Format(@"document.getElementById('tdLabelSumma7').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa7"], Request.Url.AbsolutePath));
                jsScript += string.Format(@"document.getElementById('tdLabelSumma2').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa2"], Request.Url.AbsolutePath));
                jsScript += string.Format(@"document.getElementById('tdLabelSumma6').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa6"], Request.Url.AbsolutePath));

                jsScript += "document.getElementById('trSumma1').style.display = '';";
                jsScript += "document.getElementById('trSumma4').style.display = '';";
                jsScript += "document.getElementById('trSumma7').style.display = '';";
            }
            else
            {
                jsScript += string.Format(@"document.getElementById('tdLabelSumma2').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa2_old"], Request.Url.AbsolutePath));
                jsScript += string.Format(@"document.getElementById('tdLabelSumma6').innerText = '{0}:';", ResourceAccessor.GetResourceString("label", System.Configuration.ConfigurationSettings.AppSettings["Summa6_old"], Request.Url.AbsolutePath));
            }

            KBK1.Value = sz._Summa1.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK8 : V2.Docs.SZ.SZ5_.KBK1 : "";
            KBK2.Value = sz._Summa2.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK9 : V2.Docs.SZ.SZ5_.KBK2 : "";
            KBK4.Value = sz._Summa4.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK10 : V2.Docs.SZ.SZ5_.KBK4 : "";
            KBK6.Value = sz._Summa6.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK11 : V2.Docs.SZ.SZ5_.KBK6 : "";
            KBK7.Value = sz._Summa7.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK12 : V2.Docs.SZ.SZ5_.KBK7 : "";
            RefreshSumField();

            if (_texPeriodDate != DateTime.MinValue)
                oldTaxDate.Value = _texPeriodDate.Year.ToString();

            JS.Write(jsScript);
        }

        void Period_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
        {
            SetSumFieldsCaptionsByTaxDate();
        }
        

		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "FillFromPrevious": FillFromPrevious(); break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}


		void FillFromPrevious()
		{
			if (sz._Platelschik.Length==0)
			{
				V3CS_Alert(ResourceAccessor.GetResourceString("NTF", "NecessarySpecifyPayer", string.Empty));
				return;
			}

			V2.Docs.SZ.SZ5_ prev =	sz.GetPrevious();

			if(prev==null)
			{
				V3CS_Alert(ResourceAccessor.GetResourceString("NTF", "PreviousDocumentNotFound", string.Empty));
				return;
			}

			sz._Poluchatel=prev._Poluchatel;
			sz._PoluchatelRS=prev._PoluchatelRS;
			sz._RegNum1=prev._RegNum1;
			sz._RegNum2=prev._RegNum2;
			sz._RegNum3=prev._RegNum3;
			sz._RegNum4=prev._RegNum4;
			sz._RegNum5=prev._RegNum5;
			sz._RegNum6=prev._RegNum6;
			sz._RegNum7=prev._RegNum7;
			sz._PoluchatelOKATO=prev._PoluchatelOKATO;
            sz._PoluchatelOKTMO = prev._PoluchatelOKTMO;

			RefreshView();
			V3CS_Alert(ResourceAccessor.GetResourceString("NTF", "DataUploaded", string.Empty));
		}


		#region RefreshView

		protected override void RefreshView()
		{
			base.RefreshView ();
			RefreshPlatelshikLook();
			RefreshPoluchatelLook();
			RefreshPoluchatelRSLook();
			RefreshPoluchatelBankLook();
			RegNum1.RefreshRequired=true;
			RegNum2.RefreshRequired=true;
			RegNum3.RefreshRequired=true;
			RegNum4.RefreshRequired=true;
			RegNum5.RefreshRequired=true;
			RegNum6.RefreshRequired=true;
			RegNum7.RefreshRequired=true;
		}

		protected void RefreshPlatelshikLook()
		{
			Platelschik.RefreshRequired=true;
		}
		protected void RefreshPoluchatelLook()
		{
			PoluchatelINN.RefreshRequired=
				PoluchatelName.RefreshRequired=
				PoluchatelKPP.RefreshRequired=true;
		}
		protected void RefreshPoluchatelRSLook()
		{
			PoluchatelRS.RefreshRequired=true;
		}
		protected void RefreshPoluchatelBankLook()
		{
			PoluchatelBankBIK.RefreshRequired=
				PoluchatelBankKS.RefreshRequired=
				PoluchatelBankName.RefreshRequired=true;
		}


		#endregion


		#region PreRender

		private void Platelschik_PreRender(object sender, EventArgs e)
		{
			if (sz._Platelschik.Length==0)
			{
				Platelschik.ValueText="";
				return;
			}

			V2.Person p = sz.Platelschik;
			if (p.Unavailable)
			{
				Platelschik.ValueText="#"+p._ID;
				Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));
				return;
			}

			if(!p.Checked)	Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(Platelschik, sz._Platelschik, sz._DataPlatezha);

			V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

			if(crd!=null&&crd.NameRus.Length==0) Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

			if (crd!=null&&crd.NameRus.Length>0) Platelschik.ValueText = crd.NameRus;
			else Platelschik.ValueText = p._Name;

            if (!p.HasBProject)
            {
                Platelschik.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNotHasBProject", string.Empty));
            }
		}

		bool poluchatelPreRendered = false;
		private void Poluchatel_PreRender(object sender, EventArgs e)
		{
			if(poluchatelPreRendered)return; poluchatelPreRendered=true;

			if(sz._Poluchatel.Length==0)
			{
				PoluchatelName.ValueText=
					PoluchatelINN.ValueText=
					PoluchatelKPP.Value="";
				return;
			}

			V2.Person p = sz.Poluchatel;
			if(p.Unavailable)
			{
				PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelName.ValueText="#"+p._ID;
				PoluchatelINN.ValueText="#"+p._ID;
				PoluchatelKPP.Text="";
				return;
			}

			if(!p.Checked) PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(PoluchatelName, sz._Poluchatel, sz._DataPlatezha);

			if(p._Inn.Length==0) PoluchatelINN.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotInn", string.Empty));

			V2.Person.Card crd=p.GetCard(sz.DataPlatezha);

			if(crd==null||crd._Kpp.Length==0) PoluchatelKPP.Ntf.Add(ResourceAccessor.GetResourceString("NTF"," PersonHasNotKpp", string.Empty));
			if(crd!=null&&crd.NameRus.Length==0) PoluchatelName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));

			if(crd!=null&&crd._Kpp.Length>0) PoluchatelKPP.Value=crd._Kpp;
			else PoluchatelKPP.Value="";

			if(crd!=null&&crd.NameRus.Length>0) PoluchatelName.ValueText = crd.NameRus;
			else PoluchatelName.ValueText = p._Name;

			if(p._Inn.Length>0) PoluchatelINN.ValueText = p._Inn;
			else PoluchatelINN.ValueText=PoluchatelINN.ReadOnly||IsPrintVersion?"":ResourceAccessor.GetResourceString("NTF", "Person_Inn", string.Empty);
		}

		private void PoluchatelRS_PreRender(object sender, EventArgs e)
		{
            if (sz._PoluchatelRS.Length == 0)
			{
				PoluchatelRS.ValueText="";
				PoluchatelBankFilial.Value="";
				return;
			}

			V2.Persons.Sklad2 rs = sz.PoluchatelRS;
			if(rs.Unavailable)
			{
				PoluchatelRS.ValueText="#"+rs._ID;
				PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSIsNotAvailable", string.Empty));
				PoluchatelBankFilial.Value="";
				return;
			}

            if (!rs.IsActual(sz.DataPlatezha == DateTime.MinValue ? DateTime.Today : sz.DataPlatezha))
                PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "NotValid", string.Empty));
			if (!rs._Resource.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency)) PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "RSCurrencyIsNotMatchPaymentCurrency", string.Empty));
			if (!rs._Rasporyaditel.Equals(sz._Poluchatel)) PoluchatelRS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "AddresseeNotAccountManager", string.Empty));


			PoluchatelRS.ValueText=NameOfAccount(rs);

			if(rs._Filial.Length>0) PoluchatelBankFilial.Value="â "+rs._Filial+"<br>";
			else PoluchatelBankFilial.Value="";

		}

		bool poluchatelBankPreRendered=false;
		private void PoluchatelBank_PreRender(object sender, EventArgs e)
		{
			if(poluchatelBankPreRendered)return;poluchatelBankPreRendered=true;

			if (sz._PoluchatelBank.Length==0)
			{
				PoluchatelBankName.ValueText=
					PoluchatelBankBIK.ValueText=
					PoluchatelBankKS.ValueText="";
				return;
			}

			V2.Person p = sz.PoluchatelBank;

			if (p.Unavailable)
			{
				PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotAvailable", string.Empty));

				PoluchatelBankName.ValueText=
					PoluchatelBankBIK.ValueText=
					PoluchatelBankKS.ValueText="#"+p._ID;

				return;
			}

			if(!p.Checked)	PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonIsNotChecked", string.Empty));

			SetPersonValidAtNtf(PoluchatelBankName, sz._PoluchatelBank, sz._DataPlatezha);

			if(p._Bik.Length==0) PoluchatelBankBIK.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotBik", string.Empty));
			if(p.KsRequired&&p._Ks.Length==0)	PoluchatelBankKS.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotKs", string.Empty));

			V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

            if (crd == null)
                PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonNoCard", string.Empty));

			if(crd!=null&&crd.NameRus.Length==0) PoluchatelBankName.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PersonHasNotShortNameRus", string.Empty));


			if(crd!=null&&crd.NameRus.Length>0) PoluchatelBankName.ValueText = crd.NameRus;
			else PoluchatelBankName.ValueText = p._Name;

			if(p._Bik.Length>0) PoluchatelBankBIK.ValueText = p._Bik;
			else PoluchatelBankBIK.ValueText=PoluchatelBankBIK.ReadOnly||IsPrintVersion?"":ResourceAccessor.GetResourceString("NTF", "Person_Bik", string.Empty);

			if(p._Ks.Length>0) PoluchatelBankKS.ValueText = p._Ks;
			else PoluchatelBankKS.ValueText=PoluchatelBankKS.ReadOnly||IsPrintVersion?"":ResourceAccessor.GetResourceString("NTF", "Person_Ks", string.Empty);
		}

		private void KBK1_PreRender(object sender, EventArgs e)
		{
            var _texPeriodDate = new DateTime();
            if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
            else
            {
                var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
            }

            KBK1.Value = sz._Summa1.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK8 : V2.Docs.SZ.SZ5_.KBK1 : "";
		}
		private void KBK2_PreRender(object sender, EventArgs e)
		{
            var _texPeriodDate = new DateTime();
            if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
            else
            {
                var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
            }

            KBK2.Value = sz._Summa2.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK9 : V2.Docs.SZ.SZ5_.KBK2 : "";
		}
		private void KBK3_PreRender(object sender, EventArgs e) {KBK3.Value=sz._Summa3.Length>0?V2.Docs.SZ.SZ5_.KBK3:"";}
		private void KBK4_PreRender(object sender, EventArgs e)
		{
            var _texPeriodDate = new DateTime();
            if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
            else
            {
                var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
            }

            KBK4.Value = sz._Summa4.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK10 : V2.Docs.SZ.SZ5_.KBK4 : "";
		}
		private void KBK5_PreRender(object sender, EventArgs e) {KBK5.Value=sz._Summa5.Length>0?V2.Docs.SZ.SZ5_.KBK5:"";}
		private void KBK6_PreRender(object sender, EventArgs e)
		{
            var _texPeriodDate = new DateTime();
            if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
            else
            {
                var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
            }

            KBK6.Value = sz._Summa6.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK11 : V2.Docs.SZ.SZ5_.KBK6 : "";
		}
		private void KBK7_PreRender(object sender, EventArgs e)
		{
            var _texPeriodDate = new DateTime();
            if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
            else
            {
                var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
            }

            KBK7.Value = sz._Summa7.Length > 0 ? _texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01) ? V2.Docs.SZ.SZ5_.KBK12 : V2.Docs.SZ.SZ5_.KBK7 : "";
		}

		#endregion


		#region Handlers

		protected override void DataPlatezha_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			base.DataPlatezha_V3EV_Changed( sender, e );
            if (sz.PoluchatelBank == null) return;
            V2.Person p = sz.PoluchatelBank;
            V2.Person.Card crd = p.GetCard(sz.DataPlatezha);

            if (crd == null)
            {
                sz._PoluchatelRS = sz._PoluchatelBank = "";
                PoluchatelBankName.Ntf.Clear();
            }
			RefreshView();
		}


		private void Platelschik_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if(e.OldValue.Equals(e.NewValue)) return;

			if(e.NewValue.Length>0&& e.NewValue.Equals(sz._Poluchatel))
			{
				SwapPlatelshikPoluchatel();
				return;
			}

			sz._Platelschik=e.NewValue;
		}
		private void Poluchatel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if(e.OldValue.Equals(e.NewValue)) return;


			if(e.NewValue.Length>0&& e.NewValue.Equals(sz._Platelschik))
			{
				SwapPlatelshikPoluchatel();
				return;
			}

			sz._Poluchatel=e.NewValue;
			sz._PoluchatelRS="";
			sz._PoluchatelBank="";

			if(e.NewValue.Length>0)
				PoluchatelRS.TryFindSingleValue();

			SetRSFilter(sz._Poluchatel, string.Empty);
		}


		private void PoluchatelRS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if(e.OldValue.Equals(e.NewValue)) return;

			sz._PoluchatelRS = e.NewValue;

			if (sz._PoluchatelRS.Length > 0 && sz._Poluchatel.Length == 0)
			{
				V2.Persons.Sklad2 rs = sz.PoluchatelRS;
				if(!rs.Unavailable)
				{
					sz._Poluchatel = rs._Rasporyaditel;
					sz._PoluchatelBank = rs._Hranitel;
				}
			}
			V3CS_RefreshPoluchatelRS();
			RefreshView();
		}

		private void PoluchatelBank_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if(e.OldValue.Equals(e.NewValue)) return;

			sz._PoluchatelRS="";
			sz._PoluchatelBank=e.NewValue;

			if(e.NewValue.Length>0)
				PoluchatelRS.TryFindSingleValue();
			RefreshView();
		}


		#endregion


		#region Rendering

		protected void RenderDistribSummStyle(System.IO.TextWriter w)
		{

			w.Write("style='DISPLAY:{0}'", sz._SumDistrib.Length>0?"BLOCK":"NONE");

		}

		protected override void RenderButtons(System.IO.TextWriter w)
		{
			Kesco.Lib.Web.DocTypes.DocType type = new Kesco.Lib.Web.DocTypes.DocType("2066");
			string msgPayment = ResourceAccessor.GetResourceString("label", "CreatePaymentAssignment", Request.Url.AbsolutePath);
			string msgPaymentOption = string.Empty;
            var _texPeriodDate = new DateTime();
			//base.RenderButtons(w);
            if (entityID != 0)
//				Kesco.Lib.Web.Corporate.ContextParams p = new Kesco.Lib.Web.Corporate.ContextParams();
//				if(p.CheckRole("74",doc._Person1))
			{

                if (string.IsNullOrEmpty(Period.Value)) _texPeriodDate = DateTime.MinValue;
                else
                {
                    var _mounthYear = Regex.Match(Period.Value, @".(\d\d\d\d)");
                    _texPeriodDate = Convert.ToDateTime("01.01" + _mounthYear.Value);
                }
                if (Summa2.Value.Length > 0)
                {
                    string fieldName = "";
                    string parametrNum = "";
                    if (_texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01))
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa2"];
                        parametrNum = "8";
                    }
                    else
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa2_old"];
                        parametrNum = "1";
                    }

                    msgPaymentOption = ResourceAccessor.GetResourceString("label", fieldName, Request.Url.AbsolutePath);
                    w.Write("<br><a href=\"");
                    w.Write(type._Url + "?docid=" + entityID + "&part=" + parametrNum);
                    w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0} ({1})</a> ", msgPayment, msgPaymentOption));
                }
			    if (Summa1.Value.Length>0)
			    {
			        string fieldName = "";
			        string parametrNum = "";
                    if (_texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01))
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa1"];
                        parametrNum = "7";
                    }
                    else
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa1_old"];
                        parametrNum = "0";
                    }

                    msgPaymentOption = ResourceAccessor.GetResourceString("label", fieldName, Request.Url.AbsolutePath);
				    w.Write("<br><a href=\"");
                    w.Write(type._Url + "?docid=" + entityID + "&part=" + parametrNum);
				    w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0} ({1})</a> ", msgPayment, msgPaymentOption));
			    }

                if (Summa7.Value.Length > 0)
                {
                    string fieldName = "";
                    string parametrNum = "";
                    if (_texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01))
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa7"];
                        parametrNum = "11";
                    }
                    else
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa7_old"];
                        parametrNum = "6";
                    }

                    msgPaymentOption = ResourceAccessor.GetResourceString("label", fieldName, Request.Url.AbsolutePath);
                    w.Write("<br><a href=\"");
                    w.Write(type._Url + "?docid=" + entityID + "&part=" + parametrNum);
                    w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0} ({1})</a> ", msgPayment, msgPaymentOption));
                }
			    if (Summa3.Value.Length>0)
			    {
				    msgPaymentOption = ResourceAccessor.GetResourceString("label", "PFstore", Request.Url.AbsolutePath);
				    w.Write("<br><a href=\"");
				    w.Write(type._Url+"?docid="+entityID+"&part=2");
				    w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0} ({1})</a> ", msgPayment, msgPaymentOption));
			    }

			    if (Summa5.Value.Length>0)
			    {
				    msgPaymentOption = ResourceAccessor.GetResourceString("label", "TFOMS", Request.Url.AbsolutePath);
				    w.Write("<br><a href=\"");
				    w.Write(type._Url+"?docid="+entityID+"&part=4");
				    w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0} ({1})</a> ", msgPayment, msgPaymentOption));
			    }
			    if (Summa6.Value.Length>0)
			    {
                    string fieldName = "";
                    string parametrNum = "";
                    if (_texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01))
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa6"];
                        parametrNum = "10";
                    }
                    else
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa6_old"];
                        parametrNum = "5";
                    }

                    msgPaymentOption = ResourceAccessor.GetResourceString("label", fieldName, Request.Url.AbsolutePath);
				    w.Write("<br><a href=\"");
                    w.Write(type._Url + "?docid=" + entityID + "&part=" + parametrNum);
				    w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0} ({1})</a> ", msgPayment, msgPaymentOption));
			    }
                if (Summa4.Value.Length > 0)
                {
                    string fieldName = "";
                    string parametrNum = "";
                    if (_texPeriodDate == DateTime.MinValue || _texPeriodDate >= new DateTime(Date17, 01, 01))
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa4"];
                        parametrNum = "9";
                    }
                    else
                    {
                        fieldName = System.Configuration.ConfigurationSettings.AppSettings["Summa4_old"];
                        parametrNum = "3";
                    }

                    msgPaymentOption = ResourceAccessor.GetResourceString("label", fieldName, Request.Url.AbsolutePath);
                    w.Write("<br><a href=\"");
                    w.Write(type._Url + "?docid=" + entityID + "&part=" + parametrNum);
                    w.Write(string.Format("\" class=\"lnkbtn\" target=\"_blank\">{0} ({1})</a> ", msgPayment, msgPaymentOption));
                }

			}


			if(IsPrintVersion||!DocEditable) return;
			w.Write("<br>");
			string msgFillFromPreviousNote = ResourceAccessor.GetResourceString("label", "FillFromPreviousNote", Request.Url.AbsolutePath);
			string msgFillFromPreviousNoteTitle = ResourceAccessor.GetResourceString("label", "FillFromPreviousNoteTitle", Request.Url.AbsolutePath);
			w.Write(string.Format("<a href=\"#\" class=\"lnkbtn\" onclick=\"if(document.activeElement==this) doSrvCmd('FillFromPrevious');\" title={0} />{1}</a>", msgFillFromPreviousNoteTitle, msgFillFromPreviousNote));

		}


		#endregion

		private void Summa1_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		    RefreshSumField();
		}

        private void RefreshSumField()
        {
            sz._Summa = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa1.Length > 0 ? sz._Summa1 : "0")
                        + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa2.Length > 0 ? sz._Summa2 : "0")
                        + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa3.Length > 0 ? sz._Summa3 : "0")
                        + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa4.Length > 0 ? sz._Summa4 : "0")
                        + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa5.Length > 0 ? sz._Summa5 : "0")
                        + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa6.Length > 0 ? sz._Summa6 : "0")
                        + Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(sz._Summa7.Length > 0 ? sz._Summa7 : "0"), 0);

            Summa.RefreshRequired = true;
        }

		protected override void CheckBeforeSave(Hashtable ht)
		{
			sz._Resource1=Kesco.Lib.Web.DataObjectModel.Env._RusCurrency;
			base.CheckBeforeSave (ht);
		}

		private void PoluchatelOKATO_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			RefreshView();
            PoluchatelOKTMO.RefreshRequired = true; 
		}

        void PoluchatelOKTMO_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
        {
            RefreshView();
            PoluchatelOKATO.RefreshRequired = true; 
        }

        void PoluchatelOKTMO_PreRender(object sender, EventArgs e)
        {
            if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
                PoluchatelOKTMO.BackColor = V3.KescoControl.EmergencyColor;

            if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
                PoluchatelOKTMO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKATO_OKTMO", string.Empty));

            if (sz._PoluchatelOKTMO.Length > 0 && (sz._PoluchatelOKTMO.Length != 8 && sz._PoluchatelOKTMO.Length != 11))            
                PoluchatelOKTMO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKTMO_LEN", string.Empty));

            if (sz._PoluchatelOKTMO.Length > 0 && Regex.IsMatch(sz._PoluchatelOKTMO, "[^0-9]", RegexOptions.IgnoreCase))
                PoluchatelOKTMO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKTMO_LEN", string.Empty));
        }

        void PoluchatelOKATO_PreRender(object sender, EventArgs e)
        {
            if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
                PoluchatelOKATO.BackColor = V3.KescoControl.EmergencyColor;

            if (sz._PoluchatelOKATO.Length == 0 && sz._PoluchatelOKTMO.Length == 0)
                PoluchatelOKATO.Ntf.Add(ResourceAccessor.GetResourceString("NTF", "PaymentNo_OKATO_OKTMO", string.Empty));

        }

		private void NaznacheniePlatezha_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			RefreshView();
		}

		private void PayerStatus_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
		}

        protected void NaznacheniePlatezhaChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
        {
            DocDescription.SetFocus();
        }

        private void OrderCode_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
        {
            if (e.OldValue.Equals(e.NewValue))
                return;

            sz._OrderCode = e.NewValue;
            RefreshView();
        }

    }
}

