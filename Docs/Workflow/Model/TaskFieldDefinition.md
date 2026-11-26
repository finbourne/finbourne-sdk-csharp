# Finbourne.Sdk.Workflow.Model.TaskFieldDefinition

Defines a Task Definition Field
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Name** | **string** | Required | The name of this Field |
| **Type** | **string** | Required | The value type for the field. Available values are: \&quot;String\&quot;, \&quot;Decimal\&quot;, \&quot;DateTime\&quot;, \&quot;Boolean\&quot;) |
| **ReadOnlyStates** | [ReadOnlyStates](ReadOnlyStates.md) | Optional | *No description available.* |
| **ValueConstraints** | [ValueConstraints](ValueConstraints.md) | Optional | *No description available.* |
| **DisplayName** | **string** | Optional | Display name for field definition |
| **Description** | **string** | Optional | Description for field definition |
| **Category** | **string** | Optional | Display group for the field. Fields sharing a category are presented together in the UI |
| **ContainsUrl** | **bool?** | Optional | Deprecated: use valueFormat \&quot;Url\&quot; instead. A field with containsUrl true is reported with valueFormat \&quot;Url\&quot; |
| **Multiline** | **bool?** | Optional | Whether the field should be rendered as a multi-line text area |
| **ValueFormat** | **string** | Optional | How the field&#39;s value should be rendered. Available values are: \&quot;Text\&quot;, \&quot;Url\&quot;, \&quot;Formula\&quot;. Defaults to \&quot;Text\&quot; |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Workflow.Model;

var instance = new TaskFieldDefinition(
    name: "...",  // required — The name of this Field
    type: "...",  // required — The value type for the field. Available values are: \&quot;String\&quot;, \&quot;Decimal\&quot;, \&quot;DateTime\&quot;, \&quot;Boolean\&quot;)
    readOnlyStates: new ReadOnlyStates(...),  // optional
    valueConstraints: new ValueConstraints(...),  // optional
    displayName: "...",  // optional — Display name for field definition
    description: "...",  // optional — Description for field definition
    category: "...",  // optional — Display group for the field. Fields sharing a category are presented together in the UI
    containsUrl: true,  // optional — Deprecated: use valueFormat \&quot;Url\&quot; instead. A field with containsUrl true is reported with valueFormat \&quot;Url\&quot;
    multiline: true,  // optional — Whether the field should be rendered as a multi-line text area
    valueFormat: "..."  // optional — How the field&#39;s value should be rendered. Available values are: \&quot;Text\&quot;, \&quot;Url\&quot;, \&quot;Formula\&quot;. Defaults to \&quot;Text\&quot;
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<TaskFieldDefinition>(json);
```

- [ReadOnlyStates](ReadOnlyStates.md)
- [ValueConstraints](ValueConstraints.md)


[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

