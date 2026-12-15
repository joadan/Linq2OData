using Linq2OData.Core;
using Linq2OData.Core.Builders;
using System.Net;
using System.Text;

namespace Linq2OData.Tests;

/// <summary>
/// Tests that <c>QueryBuilder.Count()</c> sends the right system query option for each OData version
/// and that the total count is read back from the response.
/// </summary>
public class QueryCountTests
{
	[ODataEntitySet("Products")]
	public class TestProduct : IODataEntitySet
	{
		[ODataMember("ID")]
		public int ID { get; set; }

		public string _Key => $"ID={ID}";
	}

	private const string V1To3Body = """{"d":{"results":[{"ID":1}],"__count":"42"}}""";
	private const string V4Body = """{"value":[{"ID":1}],"@odata.count":42}""";

	[Theory]
	[InlineData(ODataVersion.V2, V1To3Body, "$inlinecount=allpages")]
	[InlineData(ODataVersion.V3, V1To3Body, "$inlinecount=allpages")]
	[InlineData(ODataVersion.V4, V4Body, "$count=true")]
	public async Task Count_SendsVersionSpecificOption_AndReadsTotal(ODataVersion version, string body, string expectedOption)
	{
		var handler = new CapturingHandler(body);
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.com/odata/") };
		var builder = new QueryBuilder<TestProduct>(new ODataClient(httpClient, version));

		var response = await builder.Count().ExecuteResponseAsync();

		var query = Uri.UnescapeDataString(handler.LastRequestUri!.Query);
		Assert.Contains(expectedOption, query);
		Assert.Equal(42, response.Count);
		Assert.Single(response.Data!);
	}

	[Theory]
	[InlineData(ODataVersion.V2, V1To3Body)]
	[InlineData(ODataVersion.V4, V4Body)]
	public async Task WithoutCount_SendsNoCountOption(ODataVersion version, string body)
	{
		var handler = new CapturingHandler(body);
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.com/odata/") };
		var builder = new QueryBuilder<TestProduct>(new ODataClient(httpClient, version));

		await builder.ExecuteAsync();

		var query = handler.LastRequestUri!.Query;
		Assert.DoesNotContain("count", query, StringComparison.OrdinalIgnoreCase);
	}

	private class CapturingHandler(string responseBody) : HttpMessageHandler
	{
		public Uri? LastRequestUri { get; private set; }

		protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			LastRequestUri = request.RequestUri;
			return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
			});
		}
	}
}
