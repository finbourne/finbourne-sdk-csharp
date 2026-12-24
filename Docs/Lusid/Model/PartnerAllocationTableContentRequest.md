# Finbourne.Sdk.Lusid.Model.PartnerAllocationTableContentRequest

The request to replace the content of a partner allocation table: its declarations of completeness and its rows.  The table keeps its fund and its period.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Complete** | **bool** | Optional | Whether the rows are the whole of the period&#39;s allocation in every bucket, so nothing is left to share. Defaults to false. |
| **CompleteBuckets** | **List&lt;string&gt;** | Optional | The buckets the rows are the whole of the period&#39;s allocation in, where the table is not complete as a whole. |
| **Rows** | [List&lt;PartnerAllocationTableRow&gt;](PartnerAllocationTableRow.md) | Required | The amounts supplied, in the order they were supplied. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnerAllocationTableContentRequest(
    complete: true,  // optional — Whether the rows are the whole of the period&#39;s allocation in every bucket, so nothing is left to share. Defaults to false.
    completeBuckets: ,  // optional — The buckets the rows are the whole of the period&#39;s allocation in, where the table is not complete as a whole.
    rows: new List<PartnerAllocationTableRow>()  // required — The amounts supplied, in the order they were supplied.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartnerAllocationTableContentRequest>(json);
```

- [PartnerAllocationTableRow](PartnerAllocationTableRow.md) — used in `Rows`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

