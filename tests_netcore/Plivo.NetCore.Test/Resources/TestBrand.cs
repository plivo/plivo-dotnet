using System.Collections.Generic;
using Xunit;
using Plivo.Exception;
using Plivo.Http;
using Plivo.Resource;
using Plivo.Resource.Brand;
using Plivo.Utilities;
using System;

namespace Plivo.NetCore.Test.Resources
{
    public class TestBrand : BaseTestCase
    {
        [Fact]
        public void TestBrandList()
        {
            var data = new Dictionary<string, object>();
            var request =
                new PlivoRequest(
                    "GET",
                    "Account/MAXXXXXXXXXXXXXXXXXX/10dlc/Brand/",
                    "",
                    data);

            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandListResponse.json"
                );
            Setup<ListResponse<ListBrands>>(
                200,
                response
            );
           var resp =  Api.Brand.List();
            AssertRequest(request);
        }

        [Fact]
        public void TestBrandGet()
        {
            var id = "BRPXS6E";
            var request =
                new PlivoRequest(
                    "GET",
                    "Account/MAXXXXXXXXXXXXXXXXXX/10dlc/Brand/" + id + "/",
                    "");

            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandGetResponse.json"
                );
            Setup<GetBrand>(
                200,
                response
            );
            var resp =  Api.Brand.Get(id);
            AssertRequest(request);
        }

        [Fact]
        public void TestBrandUsecase()
        {
            var id = "BSWXXXX";
            var request =
                new PlivoRequest(
                    "GET",
                    "Account/MAXXXXXXXXXXXXXXXXXX/10dlc/Brand/" + id + "/usecases/",
                    "");

            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandListUsecase.json"
                );
            Setup<GetBrandUsecases>(
                200,
                response
            );
            var resp =  Api.Brand.ListUsecases(id);
            AssertRequest(request);
        }

        [Fact]
        public void TestBrandDelete()
        {
            var id = "BSWXXXX";
            var request =
                new PlivoRequest(
                    "DELETE",
                    "Account/MAXXXXXXXXXXXXXXXXXX/10dlc/Brand/" + id + "/",
                    "");

            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandDeleteResponse.json"
                );
            Setup<DeleteResponse<DeleteBrand>>(
                200,
                response
            );
            var resp =  Api.Brand.Delete(id);
            AssertRequest(request);
        }

        [Fact]
        public void TestBrandTriggerAuthplus()
        {
            var id = "BRPXS6E";
            var request =
                new PlivoRequest(
                    "POST",
                    "Account/MAXXXXXXXXXXXXXXXXXX/10dlc/Brand/" + id + "/authplus/",
                    "",
                    new Dictionary<string, object>
                    {
                        {"business_contact_email", "jane.doe@example.com"}
                    });

            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandTriggerAuthplusResponse.json"
                );
            Setup<BrandAuthplusResponse>(
                200,
                response
            );
            var resp = Api.Brand.TriggerAuthplus(id, business_contact_email: "jane.doe@example.com");
            AssertRequest(request);
            Assert.Equal("INITIATED", resp.AuthplusStatus);
            Assert.Equal("Auth+ verification started.", resp.Message);
            Assert.Equal("e1474046-0723-11ed-ab02-0242ac110004", resp.ApiId);
            Assert.Equal(200u, resp.StatusCode);

            resp = Api.Brand.TriggerAuthplusAsync(id, business_contact_email: "jane.doe@example.com").Result;
            AssertRequest(request);
            Assert.Equal("INITIATED", resp.AuthplusStatus);
            Assert.Equal(200u, resp.StatusCode);
        }

        [Fact]
        public void TestBrandTriggerAuthplusWithProfileEmail()
        {
            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandTriggerAuthplusResponse.json"
                );
            Setup<BrandAuthplusResponse>(
                200,
                response
            );
            Api.Brand.TriggerAuthplus("BRPXS6E");
            Assert.Empty(TestClient.Request.Data);

            Api.Brand.TriggerAuthplusAsync("BRPXS6E").Wait();
            Assert.Empty(TestClient.Request.Data);
        }

        [Fact]
        public void TestBrandTriggerAuthplusRefused()
        {
            Setup<BrandAuthplusResponse>(
                409,
                @"{""api_id"": ""e1474046-0723-11ed-ab02-0242ac110004"", ""error"": ""Auth+ is already completed for this brand.""}"
            );
            var refused = Assert.Throws<PlivoRestException>(() => Api.Brand.TriggerAuthplus("BRPXS6E"));
            Assert.Equal(409u, refused.StatusCode);
            Assert.Contains("Auth+ is already completed for this brand.", refused.Message);
        }

        [Fact]
        public void TestBrandResendAuthplus()
        {
            var id = "BRPXS6E";
            var request =
                new PlivoRequest(
                    "POST",
                    "Account/MAXXXXXXXXXXXXXXXXXX/10dlc/Brand/" + id + "/authplus/resend/",
                    "");

            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandResendAuthplusResponse.json"
                );
            Setup<BrandAuthplusResponse>(
                200,
                response
            );
            var resp = Api.Brand.ResendAuthplus(id);
            AssertRequest(request);
            Assert.Equal("Verification email sent.", resp.Message);
            Assert.Equal(200u, resp.StatusCode);

            resp = Api.Brand.ResendAuthplusAsync(id).Result;
            AssertRequest(request);
            Assert.Equal("Verification email sent.", resp.Message);
            Assert.Equal(200u, resp.StatusCode);
        }

        [Fact]
        public void TestBrandListByAuthplusStatus()
        {
            var request =
                new PlivoRequest(
                    "GET",
                    "Account/MAXXXXXXXXXXXXXXXXXX/10dlc/Brand/",
                    "",
                    new Dictionary<string, object>
                    {
                        {"authplus_status", "REQUIRED,FAILED"}
                    });

            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandListResponse.json"
                );
            Setup<ListResponse<ListBrands>>(
                200,
                response
            );
            var resp = Api.Brand.List(authplus_status: "REQUIRED,FAILED");
            AssertRequest(request);
            Assert.Equal("COMPLETED", resp.Brands[0].AuthplusStatus);
            Assert.Equal("jane.doe@example.com", resp.Brands[0].BusinessContactEmail);
            Assert.Null(resp.Brands[1].AuthplusStatus);
            Assert.Null(resp.Brands[1].BusinessContactEmail);

            Api.Brand.ListAsync(authplus_status: "REQUIRED,FAILED").Wait();
            AssertRequest(request);
        }

        [Fact]
        public void TestBrandGetAuthplusFields()
        {
            var response =
                System.IO.File.ReadAllText(
                    SOURCE_DIR + @"../Mocks/brandGetResponse.json"
                );
            Setup<GetBrand>(
                200,
                response
            );
            var resp = Api.Brand.Get("BRPXS6E");
            Assert.Equal("COMPLETED", resp.Brand.AuthplusStatus);
            Assert.Equal("jane.doe@example.com", resp.Brand.BusinessContactEmail);
        }
    }
}
