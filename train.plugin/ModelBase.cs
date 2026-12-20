using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace train.plugin
{
	public class ModelBase
	{
		public IOrganizationService service { get; set; }
		public IOrganizationService serviceAdmin { get; set; }
		public Guid userId { get; set; }

		public int userLcid { get; set; }
		public string inputJsonStr { get; set; }
		public ITracingService tracingService { get; set; }
	}

	public class ResultModel
	{
		/// <summary>
		/// 是否执行成功
		/// </summary>
		public bool isSuccess { get; set; }
		/// <summary>
		/// 消息
		/// </summary>
		public string msg { get; set; }
		/// <summary>
		/// 返回数据
		/// </summary>
		public string data { get; set; }
	}
}
