using System;
using Kesco.Lib.Web.DBManager;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace sz.Controls
{
	public class DocTypeDsoEx : Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DsoDocType 
	{

		public class SearchTextOption : FOptText
		{

			protected override void RenderSqlLValue()
			{
				ds.w.Write("(T0.ТипДокумента+N' '+ T0.TypeDoc)");
			}

			
			public SearchTextOption(Kesco.Lib.Web.DBManager.DSO  ds,string id) : base(ds,id)
			{
				rl = false;
				description = "ТипДокумента";				
				flagsMask = FOptFlags.Enabled|FOptFlags.Fixed|FOptFlags.WordsBeginWith|FOptFlags.WordsContain;
			}
		}

		public class ParentIDsOption : Kesco.Lib.Web.DBManager.FOptInt
		{
			protected override void RenderSqlLValue()
			{
				ds.w.Write( "T0.Parent" );
			}


			public ParentIDsOption( Kesco.Lib.Web.DBManager.DSO filter, string id ) : base( filter, id )
			{
				description = "код родительского типа документа";

				flags = FOptFlags.MatchAnyItem;
				flagsMask = FOptFlags.Enabled | FOptFlags.Fixed | FOptFlags.Inverse;
				itemFlagsDefault = FOptItemFlags.Equals;
				itemFlagsMask = FOptItemFlags.Equals | FOptItemFlags.Less | FOptItemFlags.More;
			}
		}


		protected SearchTextOption searchText;
		public SearchTextOption SearchText
		{
			get { return searchText; }
		}

		protected ParentIDsOption parentIDs;
		public ParentIDsOption ParentIDs
		{
			get { return parentIDs; }
		}

		public DocTypeDsoEx() : base()
		{
			searchText = new SearchTextOption(this, "search");
			parentIDs = new ParentIDsOption(this, "parent");
		}

	}

}
