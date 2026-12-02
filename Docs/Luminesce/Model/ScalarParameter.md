# Finbourne.Sdk.Luminesce.Model.ScalarParameter

Describes a scalar parameter as defined in the SQL
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Name** | **string** | Required | Name of the scalar parameter |
| **Type** | **DataType** | Required | *No description available.* |
| **Value** | **Object** | Optional | the default value of the parameter |
| **ValueOptions** | **List&lt;Object&gt;** | Optional | Values of the parameter listed as being available for choosing from. |
| **ValueOptionsColumns** | **List&lt;string&gt;** | Optional | Names of the columns describing each of ValueOptions, where ParameterValueOptionsQuery gave more than the one column of values (otherwise unset). The value is always the first column, these the up to 5 after it. |
| **ValueOptionsDetails** | **List&lt;List&lt;Object&gt;&gt;** | Optional | What describes each of ValueOptions (in the same order), one value per ValueOptionsColumns: e.g. the name of what an id is the id of, for showing as the option rather than (or as well as) the id itself. Unset when ValueOptionsColumns is. |
| **ValueMustBeFromOptions** | **bool** | Optional | Must Value be one of ValueOptions (if any)? |
| **AllowsMultipleValues** | **bool?** | Optional | May the parameter be given several values (chosen from ValueOptions, if ValueMustBeFromOptions): set only when it may, as &#x60;true&#x60;. They are given as a JSON array, e.g. &#x60;[2, 3, 7]&#x60; or &#x60;[\&quot;a\&quot;, \&quot;b\&quot;]&#x60;; any other value is just the one, and &#x60;[]&#x60; is none. |
| **ParameterValueOptionsQuery** | **string** | Optional | SQL that might have been used for generating the options list |
| **ParameterValueOptionsQueryError** | **string** | Optional | Error generated but executing ParameterValueOptionsQuery, if any |
| **DependsOn** | **List&lt;string&gt;** | Optional | Names of the other scalar parameters that ParameterValueOptionsQuery refers to (none if it refers to none). Until values for all of them are given, it is not run and ValueOptions remains unset. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Luminesce.Model;

var instance = new ScalarParameter(
    name: "...",  // required — Name of the scalar parameter
    type: ,  // required
    value: ,  // optional — the default value of the parameter
    valueOptions: ,  // optional — Values of the parameter listed as being available for choosing from.
    valueOptionsColumns: ,  // optional — Names of the columns describing each of ValueOptions, where ParameterValueOptionsQuery gave more than the one column of values (otherwise unset). The value is always the first column, these the up to 5 after it.
    valueOptionsDetails: ,  // optional — What describes each of ValueOptions (in the same order), one value per ValueOptionsColumns: e.g. the name of what an id is the id of, for showing as the option rather than (or as well as) the id itself. Unset when ValueOptionsColumns is.
    valueMustBeFromOptions: true,  // optional — Must Value be one of ValueOptions (if any)?
    allowsMultipleValues: true,  // optional — May the parameter be given several values (chosen from ValueOptions, if ValueMustBeFromOptions): set only when it may, as &#x60;true&#x60;. They are given as a JSON array, e.g. &#x60;[2, 3, 7]&#x60; or &#x60;[\&quot;a\&quot;, \&quot;b\&quot;]&#x60;; any other value is just the one, and &#x60;[]&#x60; is none.
    parameterValueOptionsQuery: "...",  // optional — SQL that might have been used for generating the options list
    parameterValueOptionsQueryError: "...",  // optional — Error generated but executing ParameterValueOptionsQuery, if any
    dependsOn:   // optional — Names of the other scalar parameters that ParameterValueOptionsQuery refers to (none if it refers to none). Until values for all of them are given, it is not run and ValueOptions remains unset.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ScalarParameter>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

