# Finbourne.Sdk.Lusid.Model.CreateWithholdingTaxDeMinimisCutOffDatasetRequest

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Scope** | **string** | Required | The scope of the de minimis cut-off dataset to create. |
| **Code** | **string** | Required | The code of the de minimis cut-off dataset to create. Together with the scope this uniquely identifies the relational dataset definition that backs it. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new CreateWithholdingTaxDeMinimisCutOffDatasetRequest(
    scope: "...",  // required — The scope of the de minimis cut-off dataset to create.
    code: "..."  // required — The code of the de minimis cut-off dataset to create. Together with the scope this uniquely identifies the relational dataset definition that backs it.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CreateWithholdingTaxDeMinimisCutOffDatasetRequest>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

