# Finbourne.Sdk.Lusid.Model.SweepBlocksRequest

A request to sweep blocks, either those specified or all unswept blocks.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **BlockIds** | [List&lt;ResourceId&gt;](ResourceId.md) | Optional | The identifiers of the blocks to sweep. Required unless sweepAll is true, and must not be provided when it is. |
| **SweepAll** | **bool?** | Optional | When true, sweep all unswept blocks. It cannot be set to true when blockIds are set. |
| **LatestAllowableModificationTime** | **string** | Required | Timestamp, cut label or tenor. A block can only be swept if it was created, and none of its executions or allocations were modified, at or before this time. A tenor is relative to the current time, for example &#39;1D&#39; means one day ago. A business day tenor, for example &#39;1BD&#39;, requires calendarId. A tenor cannot go back further than 1 January 1900. For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid) |
| **CalendarId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new SweepBlocksRequest(
    blockIds: new List<ResourceId>(),  // optional — The identifiers of the blocks to sweep. Required unless sweepAll is true, and must not be provided when it is.
    sweepAll: true,  // optional — When true, sweep all unswept blocks. It cannot be set to true when blockIds are set.
    latestAllowableModificationTime: "...",  // required — Timestamp, cut label or tenor. A block can only be swept if it was created, and none of its executions or allocations were modified, at or before this time. A tenor is relative to the current time, for example &#39;1D&#39; means one day ago. A business day tenor, for example &#39;1BD&#39;, requires calendarId. A tenor cannot go back further than 1 January 1900. For more information on tenors, see [Specifying tenors in LUSID](https://support.lusid.com/docs/specifying-tenors-in-lusid)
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

