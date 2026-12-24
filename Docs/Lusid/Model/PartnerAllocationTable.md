# Finbourne.Sdk.Lusid.Model.PartnerAllocationTable

A partner allocation table as it is stored: the amounts of one period's profit and loss an accountant supplied for  a partnership fund, with where the table is in its life and how many contents it has held.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **FundId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **PeriodStart** | **DateTimeOffset** | Required | The start of the period the amounts belong to, exclusive. A date: midnight UTC. |
| **PeriodEnd** | **DateTimeOffset** | Required | The end of the period the amounts belong to, inclusive. A date: midnight UTC. A fund has one table for a period. |
| **Complete** | **bool** | Required | Whether the rows are the whole of the period&#39;s allocation in every bucket, so nothing is left to share. Defaults to false. |
| **CompleteBuckets** | **List&lt;string&gt;** | Required | The buckets the rows are the whole of the period&#39;s allocation in, where the table is not complete as a whole. |
| **Rows** | [List&lt;PartnerAllocationTableRow&gt;](PartnerAllocationTableRow.md) | Required | The amounts supplied, in the order they were supplied. |
| **Status** | **string** | Required | Where the table is in its life. Available values: Draft, Computed, Booked, Reversed. A table is a Draft when it is created and when its content is replaced, and Computed once a dry run of it has passed. |
| **VarVersion** | **int** | Required | Counts the contents the table has held: 1 when it is created, and one more each time its content is replaced. A change of status alone leaves it as it is. |
| **AsAt** | **DateTimeOffset** | Required | The asAt datetime at which the table reads this way. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnerAllocationTable(
    id: new ResourceId(...),  // required
    fundId: new ResourceId(...),  // required
    periodStart: DateTimeOffset.Now,  // required — The start of the period the amounts belong to, exclusive. A date: midnight UTC.
    periodEnd: DateTimeOffset.Now,  // required — The end of the period the amounts belong to, inclusive. A date: midnight UTC. A fund has one table for a period.
    complete: true,  // required — Whether the rows are the whole of the period&#39;s allocation in every bucket, so nothing is left to share. Defaults to false.
    completeBuckets: ,  // required — The buckets the rows are the whole of the period&#39;s allocation in, where the table is not complete as a whole.
    rows: new List<PartnerAllocationTableRow>(),  // required — The amounts supplied, in the order they were supplied.
    status: "...",  // required — Where the table is in its life. Available values: Draft, Computed, Booked, Reversed. A table is a Draft when it is created and when its content is replaced, and Computed once a dry run of it has passed.
    varVersion: 0,  // required — Counts the contents the table has held: 1 when it is created, and one more each time its content is replaced. A change of status alone leaves it as it is.
    asAt: DateTimeOffset.Now  // required — The asAt datetime at which the table reads this way.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartnerAllocationTable>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)
- [PartnerAllocationTableRow](PartnerAllocationTableRow.md) — used in `Rows`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

