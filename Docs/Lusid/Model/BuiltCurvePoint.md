# Finbourne.Sdk.Lusid.Model.BuiltCurvePoint

The values of a built curve at one date.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Date** | **DateTimeOffset** | Optional | The date of the point. |
| **Tenor** | **string** | Optional | The tenor from the curve&#39;s base date, when the point was asked for as a tenor. |
| **IsNode** | **bool** | Optional | True for one of the curve&#39;s own nodes: the date of one of the inputs it was built from.  False for a point that was asked for. |
| **Values** | **Dictionary&lt;string, decimal&gt;** | Optional | The values at the point, by name. Which names are present depends on the curve family.  Absent when the point could not be read. |
| **Failure** | **string** | Optional | Why the point could not be read, for example a point beyond the last node of a curve whose extrapolation  is None. The other points are unaffected. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new BuiltCurvePoint(
    date: DateTimeOffset.Now,  // optional — The date of the point.
    tenor: "...",  // optional — The tenor from the curve&#39;s base date, when the point was asked for as a tenor.
    isNode: true,  // optional — True for one of the curve&#39;s own nodes: the date of one of the inputs it was built from.  False for a point that was asked for.
    values: ,  // optional — The values at the point, by name. Which names are present depends on the curve family.  Absent when the point could not be read.
    failure: "..."  // optional — Why the point could not be read, for example a point beyond the last node of a curve whose extrapolation  is None. The other points are unaffected.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<BuiltCurvePoint>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

