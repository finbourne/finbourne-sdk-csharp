# Finbourne.Sdk.Lusid.Model.SweepBlocksRequest

A request to sweep specified blocks.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **BlockIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Required | The identifiers of the blocks to sweep. |
| **LatestAllowableModificationTime** | **string** | Required | Timestamp, cut label or tenor. A block can only be swept if none of its executions or allocations were modified after this time. A tenor is relative to the current time, for example &#39;1D&#39; means one day ago. A business day tenor, for example &#39;1BD&#39;, requires calendarId. A tenor cannot go back further than 1 January 1900. For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid) |
| **CalendarId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SweepBlocksRequest(
    blockIds: new List<ResourceId>(),  // required — The identifiers of the blocks to sweep.
    latestAllowableModificationTime: "...",  // required — Timestamp, cut label or tenor. A block can only be swept if none of its executions or allocations were modified after this time. A tenor is relative to the current time, for example &#39;1D&#39; means one day ago. A business day tenor, for example &#39;1BD&#39;, requires calendarId. A tenor cannot go back further than 1 January 1900. For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid)
    calendarId: new ResourceId(...)  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<SweepBlocksRequest>(json);
```


## Related Models

- [ResourceId](ResourceId.md) — used in `BlockIds`
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

