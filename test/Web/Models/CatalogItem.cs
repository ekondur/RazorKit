namespace RazorKit.Web.Test.Models;

public enum Shipping { Standard, Express }

public record CatalogItem(string Name, decimal Price, DateTime Listed, bool Available,
    Shipping Shipping, string Category, int Stock);
