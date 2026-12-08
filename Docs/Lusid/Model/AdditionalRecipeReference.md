# Finbourne.Sdk.Lusid.Model.AdditionalRecipeReference

A further recipe to value the same request under. Its result is one block of additionalResults.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **RecipeId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **Label** | **string** | Optional | An optional name for the block, unique within the request ignoring case. Starts with a letter and holds  letters, digits, underscores or hyphens. When omitted the block is labelled &#39;scope/code&#39;. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AdditionalRecipeReference(
    recipeId: new ResourceId(...),  // required
    label: "..."  // optional — An optional name for the block, unique within the request ignoring case. Starts with a letter and holds  letters, digits, underscores or hyphens. When omitted the block is labelled &#39;scope/code&#39;.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AdditionalRecipeReference>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

