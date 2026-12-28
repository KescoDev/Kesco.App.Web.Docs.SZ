using System;
using System.Collections;

namespace docs.SZ
{
	/// <summary>
	/// Summary description for Controller.
	/// </summary>
	public class Controller
	{
		string id;			//идентификатор контроллера в сессиии
		Queue messages;		//отладочные сообщения
		
		public string ID{get{return id;}}
		public Queue Messages {get{return messages;}}
	
		protected void Trace(string message)
		{
			messages.Enqueue(message);
		}
	

		public Controller(string id)
		{
			this.id=id;
			messages = new Queue();
			
			messages.Enqueue("new controller was created");
		}
	}
}
