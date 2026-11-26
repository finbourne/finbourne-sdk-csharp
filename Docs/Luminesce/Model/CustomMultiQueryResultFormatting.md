# Finbourne.Sdk.Luminesce.Model.CustomMultiQueryResultFormatting

How the result of one query of a custom multi-query is exported: formatted as its `gridState` says (as a custom multi-query saved in Workspaces keeps it for each of its queries), and its rows sorted and filtered.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Name** | **string** | Required | The name of the query, as it was given in the custom multi-query (ignoring case) |
| **GridState** | [ExportGridState](ExportGridState.md) | Optional | *No description available.* |
| **SortBy** | **string** | Optional | Order its rows by these fields, as the &#x60;sortBy&#x60; of &#x60;PUT api/SqlBackground/{executionId}/download&#x60;. Default is null, the sort order of the query itself. |
| **Filter** | **string** | Optional | An ODATA filter of its rows, as the &#x60;filter&#x60; of &#x60;PUT api/SqlBackground/{executionId}/download&#x60; |
| **SqlFilter** | **string** | Optional | A raw SQL filter of its rows, as the &#x60;sqlFilter&#x60; of &#x60;PUT api/SqlBackground/{executionId}/download&#x60; |
| **Features** | **string** | Optional | Any combination of &#x60;none&#x60;, &#x60;sort&#x60;, &#x60;filter&#x60;, &#x60;links&#x60;, &#x60;textAndNumeric&#x60;, &#x60;fullColumnAggregations&#x60;, &#x60;grouping&#x60;, &#x60;columnProperties&#x60;, &#x60;colors&#x60;, separated by commas (e.g. &#x60;sort, filter&#x60;). |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new CustomMultiQueryResultFormatting(
    name: "...",  // required — The name of the query, as it was given in the custom multi-query (ignoring case)
    gridState: new ExportGridState(...),  // optional
    sortBy: "...",  // optional — Order its rows by these fields, as the &#x60;sortBy&#x60; of &#x60;PUT api/SqlBackground/{executionId}/download&#x60;. Default is null, the sort order of the query itself.
    filter: "...",  // optional — An ODATA filter of its rows, as the &#x60;filter&#x60; of &#x60;PUT api/SqlBackground/{executionId}/download&#x60;
    sqlFilter: "...",  // optional — A raw SQL filter of its rows, as the &#x60;sqlFilter&#x60; of &#x60;PUT api/SqlBackground/{executionId}/download&#x60;
    features: "..."  // optional — Any combination of &#x60;none&#x60;, &#x60;sort&#x60;, &#x60;filter&#x60;, &#x60;links&#x60;, &#x60;textAndNumeric&#x60;, &#x60;fullColumnAggregations&#x60;, &#x60;grouping&#x60;, &#x60;columnProperties&#x60;, &#x60;colors&#x60;, separated by commas (e.g. &#x60;sort, filter&#x60;).
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CustomMultiQueryResultFormatting>(json);
```

- [ExportGridState](ExportGridState.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

