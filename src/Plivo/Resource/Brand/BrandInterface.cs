using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Plivo.Client;

namespace Plivo.Resource.Brand
{
    /// <summary>
    /// Brand interface.
    /// </summary>
    public class BrandInterface : ResourceInterface
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="T:plivo.Resource.Brand.BrandInterface"/> class.
        /// </summary>
        /// <param name="client">Client.</param>
        public BrandInterface(HttpClient client) : base(client)
        {
            Uri = "Account/" + Client.GetAuthId() + "/";
        }

        #region GET
         /// <summary>
        /// Get Brand with the specified uuid.
        /// </summary>
        /// <returns>The get.</returns>
        /// <param name="brand_id">BrandID.</param>
        public GetBrand Get(string brandID)
        {
			return ExecuteWithExceptionUnwrap(() =>
			{
				var response = Task.Run(async () => await GetResource<GetBrand>("10dlc/Brand/"+brandID).ConfigureAwait(false)).Result;
                // response.Interface = this;
				return response;
			});
        }
        /// <summary>
        /// Asynchronously get Brand with the specified brandID.
        /// </summary>
        /// <returns>The get.</returns>
        /// <param name="brand_id"> BrandID.</param>
        public async Task<GetBrand> GetAsync(string brandID)
        {
            var response = await GetResource<GetBrand>("10dlc/Brand/"+brandID);
            response.Interface = this;
            return response;
        }
        #endregion
        #region List
        /// <summary>
        /// <summary>
        /// List Brand list type and status.
        /// </summary>
        /// <returns>The list.</returns>
        /// <param name="type">type.</param>
        /// <param name="status">status.</param>
        /// <param name="authplus_status">Auth+ statuses to filter by, comma separated, e.g. "REQUIRED,FAILED".</param>
        public BrandListResponse<ListBrands> List(uint? limit = null, uint? offset = null, string authplus_status = null)
        {
            var mandatoryParams = new List<string> {""};
            var data = CreateData(
                mandatoryParams,
                new
                {
                    limit,
                    offset,
                    authplus_status
                });

			return ExecuteWithExceptionUnwrap(() =>
			{
				var resources = Task.Run(async () => await ListResources<BrandListResponse<ListBrands>>("10dlc/Brand", data).ConfigureAwait(false)).Result;
				resources.Brands.ForEach(
					(obj) => obj.Interface = this
				);
                Console.WriteLine(resources);

				return resources;
			});
        }
        /// <summary>
        /// <summary>
        /// List Brand list type and status.
        /// </summary>
        /// <returns>The list.</returns>
        /// <param name="type">type.</param>
        /// <param name="status">status.</param>
        /// <param name="authplus_status">Auth+ statuses to filter by, comma separated, e.g. "REQUIRED,FAILED".</param>
        public async Task<BrandListResponse<ListBrands>> ListAsync(uint? limit = null, uint? offset = null, string authplus_status = null)
        {
            var mandatoryParams = new List<string> {""};
            var data = CreateData(
                mandatoryParams,
                new
                {
                    limit,
                    offset,
                    authplus_status
                });

            var resources = await ListResources<BrandListResponse<ListBrands>>("10dlc/Brand", data);
            resources.Brands.ForEach(
                (obj) => obj.Interface = this
            );

            return resources;
        }
        #endregion
        #region Create
        /// <summary>
        /// Create Brand with the specified vertical, city, ein etc.
        /// </summary>
        /// <returns>The create.</returns>
        /// <param name="brand_alias">brand_alias.</param>
        /// <param name="profile_uuid">profile_uuid.</param>
        /// <param name="brand_type">brand_type.</param>
        /// <param name="secondary_vetting">secondary_vetting.</param>

        public BrandCreateResponse Create(string brand_alias, string profile_uuid, string brand_type, bool secondary_vetting=false, string url=null, string method=null)
        {
        var mandatoryParams = new List<string>{"brand_alias", "profile_uuid"};
        var data = CreateData(
            mandatoryParams,
            new
            {
                brand_alias,
                profile_uuid,
                brand_type,
                secondary_vetting,
                url,
                method
            });
		return ExecuteWithExceptionUnwrap(() =>
		{
				var result = Task.Run(async () => await Client.Update<BrandCreateResponse>(Uri + "10dlc/Brand/", data).ConfigureAwait(false)).Result;
				result.Object.StatusCode = result.StatusCode;
                return result.Object;
		});
        }

		 /// <summary>
        /// Create Brand .
       /// <returns>The create.</returns>
        /// <param name="brand_alias">brand_alias.</param>
        /// <param name="profile_uuid">profile_uuid.</param>
        /// <param name="brand_type">brand_type.</param>
        /// <param name="secondary_vetting">secondary_vetting.</param>
		public async Task<BrandCreateResponse> CreateAsync(string brand_alias, string profile_uuid, string brand_type, bool secondary_vetting=false, string url=null, string method=null)
		{

			 var mandatoryParams = new List<string>{"brand_alias", "profile_uuid"};
        var data = CreateData(
            mandatoryParams,
            new
            {
                brand_alias,
                profile_uuid,
                brand_type,
                secondary_vetting,
                url,
                method
            });

			var result = await Client.Update<BrandCreateResponse>(Uri + "10dlc/Brand/", data);
            result.Object.StatusCode = result.StatusCode;
			return result.Object;
		}
		#endregion
        #region ListUsecases
        /// <summary>
        /// Get List of possible Usecases with the specified brandID.
        /// </summary>
        /// <returns>The ListUsecases.</returns>
        /// <param name="brand_id">brandID.</param>
        
        public GetBrandUsecases ListUsecases(string brandID)
        {
			return ExecuteWithExceptionUnwrap(() =>
			{
				var response = Task.Run(async () => await GetResource<GetBrandUsecases>("10dlc/Brand/"+brandID+"/usecases").ConfigureAwait(false)).Result;
				return response;
			});
        }
        /// <summary>
        /// Asynchronously get Brand Usecases with the specified brandId.
        /// </summary>
        /// <returns>The get.</returns>
        /// <param name="brand_id">brandID.</param>
        public async Task<GetBrandUsecases> ListUsecasesAsync(string brandID)
        {
            var response = await GetResource<GetBrandUsecases>("10dlc/Brand/"+brandID+"/usecases");
            return response;
        }
        #endregion
        #region Authplus
        /// <summary>
        /// Start Auth+ for a brand: the business contact email gets a PIN to verify.
        /// Charged when accepted. If the call times out or returns a 500, check AuthplusStatus
        /// with Get before calling again: Auth+ may have started.
        /// </summary>
        /// <returns>The Auth+ status.</returns>
        /// <param name="brandID">brandID.</param>
        /// <param name="business_contact_email">Left out, the email on the brand's profile is used.</param>
        public BrandAuthplusResponse TriggerAuthplus(string brandID, string business_contact_email = null)
        {
            var mandatoryParams = new List<string> {""};
            var data = CreateData(
                mandatoryParams,
                new
                {
                    business_contact_email
                });

            return ExecuteWithExceptionUnwrap(() =>
            {
                var result = Task.Run(async () => await Client.Update<BrandAuthplusResponse>(Uri + "10dlc/Brand/" + brandID + "/authplus/", data).ConfigureAwait(false)).Result;
                result.Object.StatusCode = result.StatusCode;
                return result.Object;
            });
        }
        /// <summary>
        /// Asynchronously start Auth+ for a brand: the business contact email gets a PIN to verify.
        /// Charged when accepted. If the call times out or returns a 500, check AuthplusStatus
        /// with Get before calling again: Auth+ may have started.
        /// </summary>
        /// <returns>The Auth+ status.</returns>
        /// <param name="brandID">brandID.</param>
        /// <param name="business_contact_email">Left out, the email on the brand's profile is used.</param>
        public async Task<BrandAuthplusResponse> TriggerAuthplusAsync(string brandID, string business_contact_email = null)
        {
            var mandatoryParams = new List<string> {""};
            var data = CreateData(
                mandatoryParams,
                new
                {
                    business_contact_email
                });

            var result = await Client.Update<BrandAuthplusResponse>(Uri + "10dlc/Brand/" + brandID + "/authplus/", data);
            result.Object.StatusCode = result.StatusCode;
            return result.Object;
        }
        /// <summary>
        /// Resend the Auth+ PIN email while Auth+ is in progress. The previous PIN stops working.
        /// Free, and allowed an hour after the last PIN email.
        /// </summary>
        /// <returns>The message.</returns>
        /// <param name="brandID">brandID.</param>
        public BrandAuthplusResponse ResendAuthplus(string brandID)
        {
            return ExecuteWithExceptionUnwrap(() =>
            {
                var result = Task.Run(async () => await Client.Update<BrandAuthplusResponse>(Uri + "10dlc/Brand/" + brandID + "/authplus/resend/").ConfigureAwait(false)).Result;
                result.Object.StatusCode = result.StatusCode;
                return result.Object;
            });
        }
        /// <summary>
        /// Asynchronously resend the Auth+ PIN email while Auth+ is in progress. The previous PIN stops working.
        /// Free, and allowed an hour after the last PIN email.
        /// </summary>
        /// <returns>The message.</returns>
        /// <param name="brandID">brandID.</param>
        public async Task<BrandAuthplusResponse> ResendAuthplusAsync(string brandID)
        {
            var result = await Client.Update<BrandAuthplusResponse>(Uri + "10dlc/Brand/" + brandID + "/authplus/resend/");
            result.Object.StatusCode = result.StatusCode;
            return result.Object;
        }
        #endregion
        #region Delete
        /// <summary>
        /// Delete brand with the specified brandID.
        /// </summary>
        /// <returns>message</returns>
        /// <param name="brand_id">brandID.</param>
        
        public DeleteResponse<DeleteBrand> Delete(string brandID)
        {
			return ExecuteWithExceptionUnwrap(() =>
			{
				var response = Task.Run(async () => await DeleteResource<DeleteResponse<DeleteBrand>>("10dlc/Brand/"+brandID).ConfigureAwait(false)).Result;
				return response;
			});
        }
        /// <summary>
        /// Asynchronously delete Brand with the specified brandId.
        /// </summary>
        /// <returns>message</returns>
        /// <param name="brand_id">brandID.</param>
        public async Task<DeleteResponse<DeleteBrand>> DeleteAsync(string brandID)
        {
            var response = await DeleteResource<DeleteResponse<DeleteBrand>>("10dlc/Brand/"+brandID);
            return response;
        }
        #endregion

    
    }
}