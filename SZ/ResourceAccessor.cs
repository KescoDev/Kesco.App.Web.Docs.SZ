using System.Resources;
using System.Reflection;


namespace Kesco.Lib.Web.DataObjectModel.Web.V3
{
	public class ResourceAccessor
	{
		private static readonly Assembly _assembly = Assembly.GetExecutingAssembly();
		private static readonly string _assemblyName = Assembly.GetExecutingAssembly().FullName.Split(',')[0];

		public static string GetNtfResourceString(string resourceString)
		{
			Kesco.Lib.Web.Corporate.ContextParams contex = new Kesco.Lib.Web.Corporate.ContextParams();
			if (contex._CurrentEmployee == string.Empty) return string.Empty;

			string fullResourceString = string.Format("NTF_{0}_{1}", resourceString, contex.CurrentEmployee._Language);
			ResourceManager rm = new ResourceManager(string.Format("{0}.NTF_LabelList", _assemblyName), _assembly);

			string rs = rm.GetString(fullResourceString);
			return (rs != null) ? rs : resourceString;
		}

		public static string GetResourceString(string stringType, string fieldName, string url)
		{
			Kesco.Lib.Web.Corporate.ContextParams contex = new Kesco.Lib.Web.Corporate.ContextParams();
			if (contex._CurrentEmployee == string.Empty)
				return string.Empty;

			string pageName = string.Empty;
			if (stringType == "NTF")
				pageName = stringType;
			else
			{
				string[] urlPart =  url.Split('/');
				pageName = urlPart[urlPart.Length - 1].Split('.')[0];
			}
			string assemblyName = _assembly.FullName.Split(',')[0];
		    string lang = "";

		    switch (contex.CurrentEmployee._Language)
		    {
                case "ru":
                case "en":
                case "et":
		            lang = contex.CurrentEmployee._Language;
		            break;
                default:
                    lang = "en";
		            break;
		    }

            string resourceFieldName = string.Format("{0}_{1}_{2}", pageName, fieldName, lang);
			ResourceManager rm = new ResourceManager(string.Format("{0}.{1}_LabelList", assemblyName, pageName), _assembly);

			return (rm.GetString(resourceFieldName) != null) ? rm.GetString(resourceFieldName) : string.Empty;
		}
	}
}
