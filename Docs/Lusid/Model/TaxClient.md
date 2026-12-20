# Finbourne.Sdk.Lusid.Model.TaxClient

A client of the tax area: a life company, which is a Fund that holds member Funds in a fund structure and is  inside the UK chargeable gains regime.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Id** | [ResourceId](ResourceId.md) | Required | *No description available.* |
| **DisplayName** | **string** | Required | The name of the client, which is that of the company&#39;s own Fund. |
| **MemberFunds** | [List&lt;ResourceId&gt;](ResourceId.md) | Required | The member Funds the company holds that the caller can read, ordered by scope and code. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new TaxClient(
    id: new ResourceId(...),  // required
    displayName: "...",  // required — The name of the client, which is that of the company&#39;s own Fund.
    memberFunds: new List<ResourceId>()  // required — The member Funds the company holds that the caller can read, ordered by scope and code.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaxClient>(json);
```


## Related Models

- [ResourceId](ResourceId.md)
- [ResourceId](ResourceId.md) — used in `MemberFunds`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

