using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace train.plugin
{
	public class CustomAPIExample : PluginBase
	{
		public CustomAPIExample(string unsecureConfiguration, string secureConfiguration)
			: base(typeof(CustomAPIExample))
		{

		}

		protected override void ExecuteDataversePlugin(ILocalPluginContext localPluginContext)
		{
			ResultModel output = new ResultModel();

			var tracingService = localPluginContext.TracingService;
			var context = localPluginContext.PluginExecutionContext;
			var serviceFactory = localPluginContext.OrgSvcFactory;
			IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);
			IOrganizationService OrganizationServiceAdmin = serviceFactory.CreateOrganizationService(null);

			// 修复：参数判空和类型安全
			string apiNameParameter = context.InputParameters.Contains("ApiNameParameter") && context.InputParameters["ApiNameParameter"] != null
				? context.InputParameters["ApiNameParameter"].ToString()
				: throw new InvalidPluginExecutionException("缺少 ApiNameParameter 参数");
			string stringParameter = context.InputParameters.Contains("StringParameter") && context.InputParameters["StringParameter"] != null
				? context.InputParameters["StringParameter"].ToString()
				: "";

			string apiName = apiNameParameter;

			if (!apiName.Contains('/'))
				throw new InvalidPluginExecutionException("Api 参数格式有误，需包含‘/’，即文件名或类名+‘/’+方法名");
			var arr = apiName.Split('/');
			if (arr.Length != 2)
				throw new InvalidPluginExecutionException("Api 参数格式有误，需为 类名/方法名");

			var className = arr[0];
			var funName = arr[1];
			var url = GetClassFullName($"{className}Excute");
			tracingService.Trace($"查找类型全名: {url}");
			Type t = Type.GetType(url);
			if (t == null)
			{
				tracingService.Trace($"未找到类型: {url}");
				throw new InvalidPluginExecutionException($"未找到类型: {url}");
			}
			MethodInfo mt = t.GetMethod(funName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
			if (mt == null)
			{
				tracingService.Trace($"没有获取到相应的函数: {funName} in {className}");
				throw new InvalidPluginExecutionException($"没有获取到相应的函数: {funName} in {className}");
			}

			var userLcid = GetUserLcid(OrganizationServiceAdmin, context.InitiatingUserId);
			ModelBase model = new ModelBase()
			{
				service = service,
				serviceAdmin = OrganizationServiceAdmin,
				userId = context.InitiatingUserId,
				inputJsonStr = stringParameter,
				tracingService = tracingService,
				userLcid = userLcid
			};

			try
			{
				object result;
				if (mt.IsStatic)
				{
					result = mt.Invoke(null, new object[] { model });
				}
				else
				{
					var instance = Activator.CreateInstance(t);
					result = mt.Invoke(instance, new object[] { model });
				}
				output.data = result?.ToString();
				output.isSuccess = true;
				output.msg = "执行成功";

				context.OutputParameters["StringProperty"] = JsonSerializer.Serialize(output);
			}
			catch (Exception ex)
			{
				output.isSuccess = false;
				var jsonOptions = new JsonSerializerOptions();
				jsonOptions.Converters.Add(new ExceptionJsonConverter<Exception>());
				output.data = JsonSerializer.Serialize(ex, jsonOptions);
				output.msg = ex.InnerException?.Message ?? ex.Message;
				tracingService.Trace(output.msg);
				tracingService.Trace(output.data);
				throw new InvalidPluginExecutionException(output.msg);
			}
		}

		public int GetUserLcid(IOrganizationService service, Guid userId,
			int defaultLcid = 1033)
		{
			var query = new Microsoft.Xrm.Sdk.Query.QueryExpression("usersettings")
			{
				ColumnSet = new Microsoft.Xrm.Sdk.Query.ColumnSet("uilanguageid")
			};
			query.Criteria.AddCondition("systemuserid", Microsoft.Xrm.Sdk.Query.ConditionOperator.Equal, userId);

			var result = service.RetrieveMultiple(query);
			if (result.Entities.Count > 0)
			{
				return result.Entities[0].GetAttributeValue<int>("uilanguageid");
			}
			return defaultLcid;
		}

		private string GetClassFullName(string className)
		{
			string fullName = string.Empty;
			foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
			{
				if (type.Name == className)
				{
					fullName = type.FullName;
					break;
				}
			}
			return fullName;
		}
	}
}
