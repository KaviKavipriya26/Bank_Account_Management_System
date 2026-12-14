
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using BankAccountManagementSystem.Models;
using BankAccountManagementSystem.Services;

namespace BankAccountManagementSystem.Services
{
    public class UserApiService
    {
        private readonly HttpClient httpClient;

        private const string ApiUrl =
            "https://jsonplaceholder.typicode.com/users";

        public UserApiService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<ApiResponse<List<ApiUser>>> GetUsersAsync()
        {
            try
            {
                Console.WriteLine("\nConnecting to JSONPlaceholder API...");

                using HttpResponseMessage response =
                    await httpClient.GetAsync(ApiUrl);

                response.EnsureSuccessStatusCode();

                List<ApiUser>? users =
                    await response.Content.ReadFromJsonAsync<List<ApiUser>>();

                if (users == null)
                {
                    throw new ApiException(
                        "API returned an empty response."
                    );
                }

                return ApiResponse<List<ApiUser>>.Success(users);
            }
            catch (HttpRequestException ex)
            {
                return ApiResponse<List<ApiUser>>.Failure(ex.Message);
            }
            catch (JsonException ex)
            {
                return ApiResponse<List<ApiUser>>.Failure(ex.Message);
            }
            catch (TaskCanceledException ex)
            {
                return ApiResponse<List<ApiUser>>.Failure(ex.Message);
            }
            catch (ApiException ex)
            {
                return ApiResponse<List<ApiUser>>.Failure(ex.Message);
            }
            finally
            {
                Console.WriteLine("API request processing completed.");
            }
        }
    }
}
