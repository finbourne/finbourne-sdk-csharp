# Finbourne.Sdk.Horizon.Model.CreateInstanceRequest

A request to add a new instance to an integration.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **InstanceOptionalProps** | [Dictionary&lt;string, LusidPropertyDefinitionOverridesByType&gt;](LusidPropertyDefinitionOverridesByType.md) | Optional | *No description available.* |
| **IntegrationType** | **string** | Required | *No description available.* |
| **Name** | **string** | Required | *No description available.* |
| **Description** | **string** | Required | *No description available.* |
| **Enabled** | **bool** | Required | *No description available.* |
| **Triggers** | [List&lt;Trigger&gt;](Trigger.md) | Required | *No description available.* |
| **Details** | **Object** | Required | Base DTO type of an integration configuration specific to the integration type.              N.B. ASP.NET Core model validation is normally applied automatically when [ApiController] is added to a controller, however it doesn&#39;t work here with the polymorphic integration subtypes of this class (see https://github.com/dotnet/aspnetcore/issues/27882). The workaround here is to implement the IValidatableObject interface and each subtype must call Validate() or ValidateContents() on its properties (the validation is not recursive).  Located in Horizon.Integrations.Web so both specific integration projects and Horizon.WebApi can reference it. |
| **PostProcessTasks** | [List&lt;PostProcessTask&gt;](PostProcessTask.md) | Optional | Post-process tasks for the instance. On update the stored tasks are replaced by this set when it is present, an empty set clears them, and omitting the field leaves them unchanged. |
| **AlertRules** | [List&lt;AlertRule&gt;](AlertRule.md) | Optional | Alert rules for the instance. On update the stored rules are replaced by this set when it is present, an empty set clears them, and omitting the field leaves them unchanged. |
| **Calendars** | [List&lt;DataflowCalendarId&gt;](DataflowCalendarId.md) | Optional | LUSID business calendars for the instance, consulted by business-day aware alert rules (union semantics). On update the stored set is replaced by this set when it is present, an empty set clears it, and omitting the field leaves it unchanged. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Horizon.Model;

var instance = new CreateInstanceRequest(
    instanceOptionalProps: new LusidPropertyDefinitionOverridesByType(...),  // optional
    integrationType: "...",  // required
    name: "...",  // required
    description: "...",  // required
    enabled: true,  // required
    triggers: new List<Trigger>(),  // required
    details: ,  // required — Base DTO type of an integration configuration specific to the integration type.              N.B. ASP.NET Core model validation is normally applied automatically when [ApiController] is added to a controller, however it doesn&#39;t work here with the polymorphic integration subtypes of this class (see https://github.com/dotnet/aspnetcore/issues/27882). The workaround here is to implement the IValidatableObject interface and each subtype must call Validate() or ValidateContents() on its properties (the validation is not recursive).  Located in Horizon.Integrations.Web so both specific integration projects and Horizon.WebApi can reference it.
    postProcessTasks: new List<PostProcessTask>(),  // optional — Post-process tasks for the instance. On update the stored tasks are replaced by this set when it is present, an empty set clears them, and omitting the field leaves them unchanged.
    alertRules: new List<AlertRule>(),  // optional — Alert rules for the instance. On update the stored rules are replaced by this set when it is present, an empty set clears them, and omitting the field leaves them unchanged.
    calendars: new List<DataflowCalendarId>()  // optional — LUSID business calendars for the instance, consulted by business-day aware alert rules (union semantics). On update the stored set is replaced by this set when it is present, an empty set clears it, and omitting the field leaves it unchanged.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<CreateInstanceRequest>(json);
```


## Related Models

- [LusidPropertyDefinitionOverridesByType](LusidPropertyDefinitionOverridesByType.md)
- [Trigger](Trigger.md)
- [PostProcessTask](PostProcessTask.md) — used in `PostProcessTasks`
- [AlertRule](AlertRule.md) — used in `AlertRules`
- [DataflowCalendarId](DataflowCalendarId.md) — used in `Calendars`


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

