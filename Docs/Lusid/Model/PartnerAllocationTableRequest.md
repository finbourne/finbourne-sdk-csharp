# Finbourne.Sdk.Lusid.Model.PartnerAllocationTableRequest

The request to supply a partner allocation table for a partnership fund: the amounts of one period's profit and  loss that each investor record takes exactly, bucket by bucket.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Code** | **string** | Required | The code of the table. Together with the scope of the fund this uniquely identifies the table. |
| **PeriodStart** | **DateTimeOffset** | Required | The start of the period the amounts belong to, exclusive. A date: midnight UTC. |
| **PeriodEnd** | **DateTimeOffset** | Required | The end of the period the amounts belong to, inclusive. A date: midnight UTC. A fund has one table for a period. |
| **Complete** | **bool** | Optional | Whether the rows are the whole of the period&#39;s allocation in every bucket, so nothing is left to share. Defaults to false. |
| **CompleteBuckets** | **List&lt;string&gt;** | Optional | The buckets the rows are the whole of the period&#39;s allocation in, where the table is not complete as a whole. |
| **Rows** | [List&lt;PartnerAllocationTableRow&gt;](PartnerAllocationTableRow.md) | Required | The amounts supplied, in the order they were supplied. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnerAllocationTableRequest(
    code: "...",  // required — The code of the table. Together with the scope of the fund this uniquely identifies the table.
    periodStart: DateTimeOffset.Now,  // required — The start of the period the amounts belong to, exclusive. A date: midnight UTC.
    periodEnd: DateTimeOffset.Now,  // required — The end of the period the amounts belong to, inclusive. A date: midnight UTC. A fund has one table for a period.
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
var instance = JsonConvert.DeserializeObject<PartnerAllocationTableRequest>(json);
```

- [PartnerAllocationTableRow](PartnerAllocationTableRow.md) — used in `Rows`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

