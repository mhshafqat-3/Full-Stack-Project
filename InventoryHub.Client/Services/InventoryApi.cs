using System.Net.Http.Json;
using InventoryHub.Client.Models;
namespace InventoryHub.Client.Services;
public sealed class InventoryApi(HttpClient http){
 public async Task<PageResult<Product>> List(string search,int page,CancellationToken ct=default)=>await http.GetFromJsonAsync<PageResult<Product>>($"api/products?search={Uri.EscapeDataString(search)}&page={page}&pageSize=8",ct)??new([],0,page,8);
 public async Task Create(ProductInput input){using var response=await http.PostAsJsonAsync("api/products",input);await Check(response);}
 public async Task Update(int id,ProductInput input){using var response=await http.PutAsJsonAsync($"api/products/{id}",input);await Check(response);}
 public async Task Delete(int id){using var response=await http.DeleteAsync($"api/products/{id}");await Check(response);}
 private static async Task Check(HttpResponseMessage r){if(!r.IsSuccessStatusCode)throw new HttpRequestException($"API returned {(int)r.StatusCode}: {await r.Content.ReadAsStringAsync()}");}
}
