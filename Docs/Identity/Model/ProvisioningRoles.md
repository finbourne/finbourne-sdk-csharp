# Finbourne.Sdk.Identity.Model.ProvisioningRoles

How users signing in through the identity provider are assigned roles
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Action** | **string** | Required | How roles are assigned. One of \&quot;None\&quot; (roles are not assigned on sign in), \&quot;FromSamlAttribute\&quot; (roles are taken from the SAML attribute named by sourceAttribute) or \&quot;FixedAssignment\&quot; (every user is assigned the roles in assignments) |
| **SourceAttribute** | **string** | Optional | The name of the SAML attribute containing the roles to assign. Only used when the action is \&quot;FromSamlAttribute\&quot; |
| **Assignments** | **List&lt;string&gt;** | Optional | The ids of the roles assigned to every user. Required when the action is \&quot;FixedAssignment\&quot; and not allowed otherwise |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Identity.Model;

var instance = new ProvisioningRoles(
    action: "...",  // required — How roles are assigned. One of \&quot;None\&quot; (roles are not assigned on sign in), \&quot;FromSamlAttribute\&quot; (roles are taken from the SAML attribute named by sourceAttribute) or \&quot;FixedAssignment\&quot; (every user is assigned the roles in assignments)
    sourceAttribute: "...",  // optional — The name of the SAML attribute containing the roles to assign. Only used when the action is \&quot;FromSamlAttribute\&quot;
    assignments:   // optional — The ids of the roles assigned to every user. Required when the action is \&quot;FixedAssignment\&quot; and not allowed otherwise
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<ProvisioningRoles>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

