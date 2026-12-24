using System.ComponentModel.DataAnnotations;
using System.Collections.Concurrent;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(o => o.AddPolicy("client", p => p.WithOrigins("http://localhost:5100").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddSingleton<InventoryStore>();
var app = builder.Build();
app.UseExceptionHandler(e => e.Run(async c => { c.Response.StatusCode=500; await c.Response.WriteAsJsonAsync(new {error="Unexpected server error"}); }));
app.UseCors("client");
app.MapGet("/api/products", (InventoryStore store, string? search, int page=1, int pageSize=10) => {
    page=Math.Clamp(page,1,100000); pageSize=Math.Clamp(pageSize,1,100);
    var all=store.All().Where(x=>string.IsNullOrWhiteSpace(search) || x.Name.Contains(search,StringComparison.OrdinalIgnoreCase) || x.Category.Contains(search,StringComparison.OrdinalIgnoreCase)).OrderBy(x=>x.Id).ToArray();
    return Results.Ok(new PageResult<Product>(all.Skip((page-1)*pageSize).Take(pageSize).ToArray(),all.Length,page,pageSize));
});
app.MapGet("/api/products/{id:int}",(int id,InventoryStore store)=>store.Get(id) is {} item?Results.Ok(item):Results.NotFound());
app.MapPost("/api/products",(ProductInput input,InventoryStore store)=>{
    var errors=Validate(input); if(errors.Length>0)return Results.ValidationProblem(new Dictionary<string,string[]> {{"product",errors}});
    var item=store.Add(input);return Results.Created($"/api/products/{item.Id}",item);
});
app.MapPut("/api/products/{id:int}",(int id,ProductInput input,InventoryStore store)=>{
    var errors=Validate(input);if(errors.Length>0)return Results.ValidationProblem(new Dictionary<string,string[]> {{"product",errors}});
    return store.Update(id,input) is {} item?Results.Ok(item):Results.NotFound();
});
app.MapDelete("/api/products/{id:int}",(int id,InventoryStore store)=>store.Delete(id)?Results.NoContent():Results.NotFound());
app.Run();
static string[] Validate(ProductInput x){var results=new List<ValidationResult>();Validator.TryValidateObject(x,new ValidationContext(x),results,true);return results.Select(x=>x.ErrorMessage??"Invalid field").ToArray();}
public record Product(int Id,string Name,string Category,int Quantity,decimal Price);
public record ProductInput([property:Required, StringLength(80,MinimumLength=2)] string Name,[property:Required, StringLength(50)] string Category,[property:Range(0,1000000)] int Quantity,[property:Range(typeof(decimal),"0","100000000")] decimal Price);
public record PageResult<T>(T[] Items,int Total,int Page,int PageSize);
public sealed class InventoryStore {
 private readonly ConcurrentDictionary<int,Product> data=new();private int next=0;
 public InventoryStore(){Add(new("Laptop","Electronics",12,850));Add(new("Mouse","Accessories",65,18));Add(new("Notebook","Stationery",120,3.5m));}
 public Product[] All()=>data.Values.ToArray();
 public Product? Get(int id)=>data.GetValueOrDefault(id);
 public Product Add(ProductInput x){int id=Interlocked.Increment(ref next);var p=new Product(id,x.Name.Trim(),x.Category.Trim(),x.Quantity,x.Price);data[id]=p;return p;}
 public Product? Update(int id,ProductInput x){while(data.TryGetValue(id,out var old)){var updated=new Product(id,x.Name.Trim(),x.Category.Trim(),x.Quantity,x.Price);if(data.TryUpdate(id,updated,old))return updated;}return null;}
 public bool Delete(int id)=>data.TryRemove(id,out _);
}
