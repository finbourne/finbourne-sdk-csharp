# Finbourne.Sdk.Lusid.Model.WithholdingTaxDataset

## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Scope** | **string** | Required | The scope of the relational dataset definition. |
| **Code** | **string** | Required | The code of the relational dataset definition. Together with the scope this uniquely identifies the definition. |
| **DatasetType** | **string** | Optional | The kind of withholding tax dataset this is: Anomaly or Main for one of the two rate tables, DeMinimisCutOff for a de minimis cut-off dataset, or ClaimDeadline for a claim deadline dataset. Set when the dataset is created through a withholding tax dataset definitions endpoint and never changed afterwards. Available values: Anomaly, Main, DeMinimisCutOff, ClaimDeadline. |
| **Dimensions** | [List&lt;SeriesIdentifierField&gt;](SeriesIdentifierField.md) | Required | The customer-defined dimensions created on this dataset as series identifiers, as stored. A de minimis cut-off dataset and a claim deadline dataset have none. The fields that LUSID adds are not returned here; read the full field schema from the relational dataset definition at Href. |
| **Href** | **string** | Optional | The specific Uri of the relational dataset definition. |
| **VarVersion** | [ModelVersion](ModelVersion.md) | Optional | *No description available.* |
| **Links** | [List&lt;Link&gt;](Link.md) | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new WithholdingTaxDataset(
    scope: "...",  // required — The scope of the relational dataset definition.
    code: "...",  // required — The code of the relational dataset definition. Together with the scope this uniquely identifies the definition.
    datasetType: "...",  // optional — The kind of withholding tax dataset this is: Anomaly or Main for one of the two rate tables, DeMinimisCutOff for a de minimis cut-off dataset, or ClaimDeadline for a claim deadline dataset. Set when the dataset is created through a withholding tax dataset definitions endpoint and never changed afterwards. Available values: Anomaly, Main, DeMinimisCutOff, ClaimDeadline.
    dimensions: new List<SeriesIdentifierField>(),  // required — The customer-defined dimensions created on this dataset as series identifiers, as stored. A de minimis cut-off dataset and a claim deadline dataset have none. The fields that LUSID adds are not returned here; read the full field schema from the relational dataset definition at Href.
    href: "...",  // optional — The specific Uri of the relational dataset definition.
    varVersion: new ModelVersion(...),  // optional
    links: new List<Link>()  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<WithholdingTaxDataset>(json);
```

- [SeriesIdentifierField](SeriesIdentifierField.md) — used in `Dimensions`
- [ModelVersion](ModelVersion.md)
- [Link](Link.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

