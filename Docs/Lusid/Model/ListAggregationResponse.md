# Finbourne.Sdk.Lusid.Model.ListAggregationResponse

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AggregationEffectiveAt** | **DateTimeOffset** | Optional | *No description available.* |
| **AggregationAsAt** | **DateTimeOffset** | Optional | *No description available.* |
| **Href** | **string** | Optional | *No description available.* |
| **Data** | **List&lt;Dictionary&lt;string, Object&gt;&gt;** | Optional | *No description available.* |
| **AggregationCurrency** | **string** | Optional | *No description available.* |
| **DataSchema** | [ResultDataSchema](ResultDataSchema.md) | Optional | *No description available.* |
| **AggregationFailures** | [List&lt;AggregationMeasureFailureDetail&gt;](AggregationMeasureFailureDetail.md) | Optional | *No description available.* |
| **RecipeId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **ScenarioDiagnostics** | [ScenarioDiagnostics](ScenarioDiagnostics.md) | Optional | *No description available.* |
| **RecipeProvenance** | [RecipeProvenance](RecipeProvenance.md) | Optional | *No description available.* |
| **Warnings** | [List&lt;Warning&gt;](Warning.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |
| **AdditionalResults** | [List&lt;AdditionalRecipeResultOfListAggregationBlock&gt;](AdditionalRecipeResultOfListAggregationBlock.md) | Optional | One entry per element of the request&#39;s additionalRecipes, in request order. Absent when none was requested.  Blocks are alternatives: join them by the groupBy key values and never by row position. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ListAggregationResponse(
    aggregationEffectiveAt: DateTimeOffset.Now,  // optional
    aggregationAsAt: DateTimeOffset.Now,  // optional
    href: "...",  // optional
    data: ,  // optional
    aggregationCurrency: "...",  // optional
    dataSchema: new ResultDataSchema(...),  // optional
    aggregationFailures: new List<AggregationMeasureFailureDetail>(),  // optional
    recipeId: new ResourceId(...),  // optional
    scenarioDiagnostics: new ScenarioDiagnostics(...),  // optional
    recipeProvenance: new RecipeProvenance(...),  // optional
    warnings: new List<Warning>(),  // optional
    links: new List<Link>(),  // optional
    additionalResults: new List<AdditionalRecipeResultOfListAggregationBlock>()  // optional — One entry per element of the request&#39;s additionalRecipes, in request order. Absent when none was requested.  Blocks are alternatives: join them by the groupBy key values and never by row position.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ListAggregationResponse>(json);
```

- [ResultDataSchema](ResultDataSchema.md)
- [AggregationMeasureFailureDetail](AggregationMeasureFailureDetail.md)
- [ResourceId](ResourceId.md)
- [ScenarioDiagnostics](ScenarioDiagnostics.md)
- [RecipeProvenance](RecipeProvenance.md)
- [Warning](Warning.md)
- [Link](Link.md)
- [AdditionalRecipeResultOfListAggregationBlock](AdditionalRecipeResultOfListAggregationBlock.md) — used in `AdditionalResults`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

