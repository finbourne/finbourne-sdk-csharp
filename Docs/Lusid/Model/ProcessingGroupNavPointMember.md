# Finbourne.Sdk.Lusid.Model.ProcessingGroupNavPointMember

A member due at a NAV point: a fund and the code of one of its NAV types.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **FundId** | [ResourceId](ResourceId.md) | Optional | *No description available.* |
| **NavTypeCode** | **string** | Optional | The code of the fund&#39;s NAV type the member runs, always a concrete code. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new ProcessingGroupNavPointMember(
    fundId: new ResourceId(...),  // optional
    navTypeCode: "..."  // optional — The code of the fund&#39;s NAV type the member runs, always a concrete code.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProcessingGroupNavPointMember>(json);
```


## Related Models

- [ResourceId](ResourceId.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

