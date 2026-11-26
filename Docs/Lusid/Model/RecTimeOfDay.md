# Finbourne.Sdk.Lusid.Model.RecTimeOfDay

A local time of day to the minute, read in the time zone of the side that names it.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Hours** | **int** | Required | The hour of the day, 0 to 23. |
| **Minutes** | **int** | Required | The minute of the hour, 0 to 59. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new RecTimeOfDay(
    hours: 0,  // required — The hour of the day, 0 to 23.
    minutes: 0  // required — The minute of the hour, 0 to 59.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<RecTimeOfDay>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

