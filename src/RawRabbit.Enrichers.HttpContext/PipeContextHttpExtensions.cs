using RawRabbit.Pipe;

namespace RawRabbit.Enrichers.HttpContext
{
	public static class PipeContextHttpExtensions
	{
		public const string HttpContext = "HttpContext";

#if NET9_0 || NET8_0 || NET7_0 || NET6_0 || NET5_0 || NETCOREAPP3_1 || NETCOREAPP3_0 || NETCOREAPP2_2 || NETCOREAPP2_1 || NETCOREAPP2_0 || NETSTANDARD2_1 || NETSTANDARD2_0 || NETSTANDARD1_6
		public static IPipeContext UseHttpContext(this IPipeContext pipeContext, Microsoft.AspNetCore.Http.HttpContext httpContext)
		{
			pipeContext.Properties.AddOrReplace(HttpContext, httpContext);
			return pipeContext;
		}

		public static Microsoft.AspNetCore.Http.HttpContext GetHttpContext(this IPipeContext pipeContext)
		{
			return pipeContext.Get<Microsoft.AspNetCore.Http.HttpContext>(HttpContext);
		}
#endif

#if NET451
		public static IPipeContext UseHttpContext(this IPipeContext pipeContext, System.Web.HttpContext httpContext)
		{
			pipeContext.Properties.AddOrReplace(HttpContext, httpContext);
			return pipeContext;
		}

		public static System.Web.HttpContext GetHttpContext(this IPipeContext pipeContext)
		{
			return pipeContext.Get<System.Web.HttpContext>(HttpContext);
		}
#endif
	}
}
