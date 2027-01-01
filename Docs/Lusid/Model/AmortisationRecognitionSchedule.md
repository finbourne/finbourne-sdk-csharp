# Finbourne.Sdk.Lusid.Model.AmortisationRecognitionSchedule

The points at which a portfolio recognises the amortisation its holdings accrue. Between two of them a holding  keeps the amortised cost of the last one, and what it has accrued since is reported as unrecognised. A disposal  recognises what the units disposed of had accrued. A schedule applies from the effective date it is set at, and  a later change leaves the recognition dates before it as they were.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Frequency** | **string** | Optional | Available values: Continuous, Daily, Weekly, Fortnightly, Monthly, Quarterly, SemiAnnual, Annual, DisposalOnly. |
| **ReferenceDay** | **string** | Optional | Available values: Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday. |
| **YearEndMonth** | **int?** | Optional | *No description available.* |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new AmortisationRecognitionSchedule(
    frequency: "...",  // optional — Available values: Continuous, Daily, Weekly, Fortnightly, Monthly, Quarterly, SemiAnnual, Annual, DisposalOnly.
    referenceDay: "...",  // optional — Available values: Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday.
    yearEndMonth: 0  // optional
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<AmortisationRecognitionSchedule>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

