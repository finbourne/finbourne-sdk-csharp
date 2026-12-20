# Finbourne.Sdk.Lusid.Model.AllocationEventBatchReceiptRequest

The request used to record cash received from several investors against one booked capital call.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Receipts** | [List&lt;AllocationEventReceiptRequest&gt;](AllocationEventReceiptRequest.md) | Required | The receipts to record, between 1 and 500. Each carries a reference, and each is from a different investor record. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AllocationEventBatchReceiptRequest(
    receipts: new List<AllocationEventReceiptRequest>()  // required — The receipts to record, between 1 and 500. Each carries a reference, and each is from a different investor record.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AllocationEventBatchReceiptRequest>(json);
```


## Related Models

- [AllocationEventReceiptRequest](AllocationEventReceiptRequest.md) — used in `Receipts`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

