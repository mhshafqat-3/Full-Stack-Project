using System.ComponentModel.DataAnnotations;
namespace InventoryHub.Client.Models;
public record Product(int Id,string Name,string Category,int Quantity,decimal Price);
public sealed class ProductInput {
 [Required, StringLength(80,MinimumLength=2)] public string Name {get;set;}="";
 [Required, StringLength(50)] public string Category {get;set;}="";
 [Range(0,1000000)] public int Quantity {get;set;}
 [Range(typeof(decimal),"0","100000000")] public decimal Price {get;set;}
}
public record PageResult<T>(T[] Items,int Total,int Page,int PageSize);
