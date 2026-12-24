# Finbourne.Sdk.Lusid.Model.PartnerAllocationTableSummary

A partner allocation table as a list of a fund's tables gives it: everything of the stored table but its rows,  with how many rows it has. The rows are read by getting the table.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **FundId** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **PeriodStart** | **DateTimeOffset** | Required | The start of the period the amounts belong to, exclusive. A date: midnight UTC. |
| **PeriodEnd** | **DateTimeOffset** | Required | The end of the period the amounts belong to, inclusive. A date: midnight UTC. A fund has one table for a period. |
| **Complete** | **bool** | Required | Whether the rows are the whole of the period&#39;s allocation in every bucket, so nothing is left to share. Defaults to false. |
| **CompleteBuckets** | **List&lt;string&gt;** | Required | The buckets the rows are the whole of the period&#39;s allocation in, where the table is not complete as a whole. |
| **RowCount** | **int** | Required | How many rows the table has. Get the table to read them. |
| **Status** | **string** | Required | Where the table is in its life. Available values: Draft, Computed, Booked, Reversed. A table is a Draft when it is created and when its content is replaced, and Computed once a dry run of it has passed. |
| **VarVersion** | **int** | Required | Counts the contents the table has held: 1 when it is created, and one more each time its content is replaced. A change of status alone leaves it as it is. |
| **AsAt** | **DateTimeOffset** | Required | The asAt datetime at which the table reads this way. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnerAllocationTableSummary(
    id: new ResourceId(...),  // required
    fundId: new ResourceId(...),  // required
    periodStart: DateTimeOffset.Now,  // required — The start of the period the amounts belong to, exclusive. A date: midnight UTC.
    periodEnd: DateTimeOffset.Now,  // required — The end of the period the amounts belong to, inclusive. A date: midnight UTC. A fund has one table for a period.
    complete: true,  // required — Whether the rows are the whole of the period&#39;s allocation in every bucket, so nothing is left to share. Defaults to false.
    completeBuckets: ,  // required — The buckets the rows are the whole of the period&#39;s allocation in, where the table is not complete as a whole.
    rowCount: 0,  // required — How many rows the table has. Get the table to read them.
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
var instance = JsonConvert.DeserializeObject<PartnerAllocationTableSummary>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

