using System.Net;
using quanlykho.Tests.HaTang;

namespace quanlykho.Tests;

public class ProxyTests
{
    [Fact]
    public async Task SauProxyHttps_ChuyenDenTrangDangNhapBangHttps()
    {
        using var factory = new UngDungFactory { DangNhapGia = false };
        var client = factory.TaoClient(null);
        client.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.StartsWith("https://", response.Headers.Location!.ToString());
    }
}
