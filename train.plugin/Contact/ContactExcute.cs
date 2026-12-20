using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace train.plugin.Contact
{
	public class ContactExcute
	{
		public static string HelloWord(ModelBase model)
		{
			return $"HelloWorld!{model.inputJsonStr}";
		}
	}
}
