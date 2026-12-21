# Finbourne.Sdk.Lusid.Model.UnresolvedCustodianAccountType

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **AccountType** | **string** | Required | *No description available.* |
| **AccountSelector** | **string** | Optional | Available values: From, To. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new UnresolvedCustodianAccountType(
    accountType: "...",  // required
    accountSelector: "..."  // optional — Available values: From, To.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<UnresolvedCustodianAccountType>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

