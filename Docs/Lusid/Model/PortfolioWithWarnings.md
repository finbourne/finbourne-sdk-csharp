# Finbourne.Sdk.Lusid.Model.PortfolioWithWarnings

A portfolio together with warnings about its configuration.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Portfolio** | [Portfolio](Portfolio.md) | Optional | *No description available.* |
| **Warnings** | [List&lt;Warning&gt;](Warning.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PortfolioWithWarnings(
    portfolio: new Portfolio(...),  // optional
    warnings: new List<Warning>(),  // optional
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PortfolioWithWarnings>(json);
```


## Related Models

- [Portfolio](Portfolio.md)
- [Warning](Warning.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

