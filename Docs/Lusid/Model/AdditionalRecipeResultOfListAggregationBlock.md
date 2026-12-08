# Finbourne.Sdk.Lusid.Model.AdditionalRecipeResultOfListAggregationBlock

The outcome of valuing the request under one additional recipe. Blocks are alternatives: join them to the  primary result by the groupBy key values, never by row position, and never add a metric across blocks.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Label** | **string** | Optional | The label of the requested element, or &#39;scope/code&#39; of its recipe when none was given. |
| **RecipeId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **Status** | **string** | Required | &#39;Succeeded&#39; when the block holds a result, &#39;Failed&#39; when the recipe failed while running. Available values: Succeeded, Failed. |
| **Result** | [ListAggregationBlock](ListAggregationBlock.md) | Optional | *No description available.* |
| **Failure** | [AdditionalRecipeFailure](AdditionalRecipeFailure.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AdditionalRecipeResultOfListAggregationBlock(
    label: "...",  // optional — The label of the requested element, or &#39;scope/code&#39; of its recipe when none was given.
    recipeId: new ResourceId(...),  // optional
    status: "...",  // required — &#39;Succeeded&#39; when the block holds a result, &#39;Failed&#39; when the recipe failed while running. Available values: Succeeded, Failed.
    result: new ListAggregationBlock(...),  // optional
    failure: new AdditionalRecipeFailure(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AdditionalRecipeResultOfListAggregationBlock>(json);
```

- [ResourceId](ResourceId.md)
- [ListAggregationBlock](ListAggregationBlock.md)
- [AdditionalRecipeFailure](AdditionalRecipeFailure.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

