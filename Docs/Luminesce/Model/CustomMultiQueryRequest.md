# Finbourne.Sdk.Luminesce.Model.CustomMultiQueryRequest

A caller-supplied set of queries to run in the background, as one multi-query.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **ExecutionId** | **string** | Optional | An explicit ExecutionId to use.  This must be blank OR assigned to a valid GUID-as-a-string. |
| **ScalarParameters** | **Dictionary&lt;string, string&gt;** | Optional | Scalar parameter values, handed to every query that runs (e.g. filling in &#x60;:someParameter:defaultValue&#x60; style references). At most 100, each named as it is in the SQL (without any &#x60;[ ]&#x60; around it, so &#x60;Portfolio scope&#x60; for &#x60;:[Portfolio scope]:&#x60;) in at most 256 characters, with a value of at most 4096. |
| **Queries** | [List&lt;CustomMultiQueryItem&gt;](CustomMultiQueryItem.md) | Required | The queries to run.  Those ready are started in the order given here (one still waiting on those it refers to does not hold up a later one), and each may only refer to queries earlier in the list. |
| **QueriesFromWorkspace** | **string** | Optional | A custom multi-query saved in the Workspaces API to take the queries from, rather than giving them in &#x60;Queries&#x60; (exactly one of which must be given), e.g. &#x60;shared/SomeWorkspace/items/sets/SomeSet&#x60;. What this request leaves unspecified of &#x60;maxInParallel&#x60;, &#x60;timeoutSeconds&#x60;, &#x60;keepForSeconds&#x60; and &#x60;queryName&#x60; is taken from it too, and its saved scalar parameter values are used for any this request does not give (unless &#x60;ignoreLastSavedValues&#x60;). It may instead be a Saved Query, e.g. &#x60;shared/SomeWorkspace/items/queries/SomeQuery&#x60;, run as the one query, named &#x60;Result&#x60;. |
| **IgnoreLastSavedValues** | **bool?** | Optional | With &#x60;queriesFromWorkspace&#x60;, whether the values saved with it (those it was last run with) are ignored: its scalar parameter values, so only this request&#39;s own &#x60;scalarParameters&#x60; are used, any it does not give taking the default in the SQL; and its export settings, so an &#x60;export&#x60; is only as this request gives it, whatever it leaves unspecified taking its default. Defaults to false.  Without &#x60;queriesFromWorkspace&#x60; there are no saved values, so this changes nothing. |
| **MaxInParallel** | **int?** | Optional | Maximum number of the queries that may run concurrently.  Defaults to 1, meaning they run one after another. Explicitly null means as many as their dependencies allow. |
| **TimeoutSeconds** | **int?** | Optional | Maximum time each query may run for, in seconds, timed from when it starts: &lt;0 → ∞, 0 or null → 1200s (20m). There is no limit on the set as a whole.  Null (or absent) with &#x60;queriesFromWorkspace&#x60; is that saved with it. |
| **KeepForSeconds** | **int?** | Optional | Maximum time the results may be kept for, in seconds: &lt;0 → 1200 (20m), 0 or null → 28800 (8h), max &#x3D; 2,678,400 (31d). Null (or absent) with &#x60;queriesFromWorkspace&#x60; is that saved with it. |
| **ExecutionFlags** | **SqlExecutionFlags** | Optional | *No description available.* |
| **QueryName** | **string** | Optional | A name for this set of queries.  This goes into logs and is returned when listing the sets of queries. |
| **Export** | [CustomMultiQueryExport](CustomMultiQueryExport.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new CustomMultiQueryRequest(
    executionId: "...",  // optional — An explicit ExecutionId to use.  This must be blank OR assigned to a valid GUID-as-a-string.
    scalarParameters: ,  // optional — Scalar parameter values, handed to every query that runs (e.g. filling in &#x60;:someParameter:defaultValue&#x60; style references). At most 100, each named as it is in the SQL (without any &#x60;[ ]&#x60; around it, so &#x60;Portfolio scope&#x60; for &#x60;:[Portfolio scope]:&#x60;) in at most 256 characters, with a value of at most 4096.
    queries: new List<CustomMultiQueryItem>(),  // required — The queries to run.  Those ready are started in the order given here (one still waiting on those it refers to does not hold up a later one), and each may only refer to queries earlier in the list.
    queriesFromWorkspace: "...",  // optional — A custom multi-query saved in the Workspaces API to take the queries from, rather than giving them in &#x60;Queries&#x60; (exactly one of which must be given), e.g. &#x60;shared/SomeWorkspace/items/sets/SomeSet&#x60;. What this request leaves unspecified of &#x60;maxInParallel&#x60;, &#x60;timeoutSeconds&#x60;, &#x60;keepForSeconds&#x60; and &#x60;queryName&#x60; is taken from it too, and its saved scalar parameter values are used for any this request does not give (unless &#x60;ignoreLastSavedValues&#x60;). It may instead be a Saved Query, e.g. &#x60;shared/SomeWorkspace/items/queries/SomeQuery&#x60;, run as the one query, named &#x60;Result&#x60;.
    ignoreLastSavedValues: true,  // optional — With &#x60;queriesFromWorkspace&#x60;, whether the values saved with it (those it was last run with) are ignored: its scalar parameter values, so only this request&#39;s own &#x60;scalarParameters&#x60; are used, any it does not give taking the default in the SQL; and its export settings, so an &#x60;export&#x60; is only as this request gives it, whatever it leaves unspecified taking its default. Defaults to false.  Without &#x60;queriesFromWorkspace&#x60; there are no saved values, so this changes nothing.
    maxInParallel: 0,  // optional — Maximum number of the queries that may run concurrently.  Defaults to 1, meaning they run one after another. Explicitly null means as many as their dependencies allow.
    timeoutSeconds: 0,  // optional — Maximum time each query may run for, in seconds, timed from when it starts: &lt;0 → ∞, 0 or null → 1200s (20m). There is no limit on the set as a whole.  Null (or absent) with &#x60;queriesFromWorkspace&#x60; is that saved with it.
    keepForSeconds: 0,  // optional — Maximum time the results may be kept for, in seconds: &lt;0 → 1200 (20m), 0 or null → 28800 (8h), max &#x3D; 2,678,400 (31d). Null (or absent) with &#x60;queriesFromWorkspace&#x60; is that saved with it.
    executionFlags: ,  // optional
    queryName: "...",  // optional — A name for this set of queries.  This goes into logs and is returned when listing the sets of queries.
    export: new CustomMultiQueryExport(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CustomMultiQueryRequest>(json);
```

- [CustomMultiQueryItem](CustomMultiQueryItem.md) — used in `Queries`
- [CustomMultiQueryExport](CustomMultiQueryExport.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

