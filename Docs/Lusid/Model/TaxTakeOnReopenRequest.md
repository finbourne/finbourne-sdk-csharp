# Finbourne.Sdk.Lusid.Model.TaxTakeOnReopenRequest

A request to reopen a signed-off chargeable gains take-on.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Reason** | **string** | Required | The reason for reopening the take-on. It is kept on the take-on&#39;s history. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxTakeOnReopenRequest(
    reason: "..."  // required — The reason for reopening the take-on. It is kept on the take-on&#39;s history.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxTakeOnReopenRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

