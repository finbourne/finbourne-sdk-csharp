# Finbourne.Sdk.Lusid.Model.PartnerAllocationTableDryRunResult

The dry run of a partner allocation table: the table as the dry run left it, the period's allocation with the  table's rows applied, and what became of each bucket the table holds. Nothing is booked.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Table** | [PartnerAllocationTable](PartnerAllocationTable.md) | Required | *No description available.* |
| **Run** | [PartnerAllocationRunResult](PartnerAllocationRunResult.md) | Required | *No description available.* |
| **Buckets** | [List&lt;PartnerAllocationTableBucketOutcome&gt;](PartnerAllocationTableBucketOutcome.md) | Required | What became of each bucket the table holds. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnerAllocationTableDryRunResult(
    table: new PartnerAllocationTable(...),  // required
    run: new PartnerAllocationRunResult(...),  // required
    buckets: new List<PartnerAllocationTableBucketOutcome>()  // required — What became of each bucket the table holds.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartnerAllocationTableDryRunResult>(json);
```


## Related Models

- [PartnerAllocationTable](PartnerAllocationTable.md)
- [PartnerAllocationRunResult](PartnerAllocationRunResult.md)
- [PartnerAllocationTableBucketOutcome](PartnerAllocationTableBucketOutcome.md) — used in `Buckets`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

