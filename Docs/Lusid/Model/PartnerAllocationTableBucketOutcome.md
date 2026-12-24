# Finbourne.Sdk.Lusid.Model.PartnerAllocationTableBucketOutcome

What became of one bucket a partner allocation table holds in a dry run.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Bucket** | **string** | Required | The allocation bucket. |
| **PoolAmount** | **decimal** | Required | The period&#39;s amount in the bucket, signed as the partners&#39; capital moves. |
| **Supplied** | **decimal** | Required | The sum of the table&#39;s rows in the bucket. |
| **Remainder** | **decimal** | Required | The pool amount less the supplied sum, of either sign. Zero for a complete bucket. |
| **Complete** | **bool** | Required | Whether the table declares the bucket complete. |
| **RemainderSharedBy** | **List&lt;string&gt;** | Required | The investor records who shared the remainder. Empty when there was none. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new PartnerAllocationTableBucketOutcome(
    bucket: "...",  // required — The allocation bucket.
    poolAmount: 0.0d,  // required — The period&#39;s amount in the bucket, signed as the partners&#39; capital moves.
    supplied: 0.0d,  // required — The sum of the table&#39;s rows in the bucket.
    remainder: 0.0d,  // required — The pool amount less the supplied sum, of either sign. Zero for a complete bucket.
    complete: true,  // required — Whether the table declares the bucket complete.
    remainderSharedBy:   // required — The investor records who shared the remainder. Empty when there was none.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<PartnerAllocationTableBucketOutcome>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

