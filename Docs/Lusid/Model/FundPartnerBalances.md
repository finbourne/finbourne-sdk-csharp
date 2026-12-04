# Finbourne.Sdk.Lusid.Model.FundPartnerBalances

The capital balances of one register line, in the commitment currency, with what it paid outside the commitment in both currencies  and the cash it holds on account.
## Properties

| Name | Type | Required | Description |
|------|------|----------|-------------|
| **Committed** | **decimal** | Required | The committed capital. |
| **UncalledCommitment** | **decimal** | Required | The commitment not yet called. |
| **PaidIn** | **decimal** | Required | The capital paid in. |
| **Returned** | **decimal** | Required | The capital returned. |
| **Recallable** | **decimal** | Required | The returned capital that may be recalled. |
| **Unfunded** | **decimal** | Required | The unfunded capital. |
| **Funded** | **decimal** | Required | The funded capital. |
| **OutstandingCalls** | **decimal?** | Optional | Capital called but not yet paid in, counting capital that was returned as recallable and has since been recalled. Omitted while a line that has had returned capital marked recallable has not been rebuilt with recalled capital as a balance, since the figure could then miss an unpaid recall. |
| **CallCredit** | **decimal** | Optional | The credit an equalisation kept against the line&#39;s future calls, less what later calls have drawn on it: a liability to the partner, not capital, until a call applies it. Zero when the line holds none. |
| **CallsOutsideCommitment** | **decimal** | Optional | The cumulative capital the partner has paid outside the commitment, in the commitment currency: the call components named outside it (by default equalisation interest and late-payment interest), counted when they are received. One total across every such component. It is neither paid-in capital nor a draw on the uncalled commitment, so it moves no other balance. Zero when the line has paid none. |
| **CallsOutsideCommitmentPortfolioCcy** | **decimal** | Optional | The capital the partner has paid outside the commitment, in the base currency of the portfolio that holds the register line: each receipt at the rate it was booked at, never re-translated at a later rate. Zero when the line has paid none. |
| **CashOnAccount** | **decimal** | Optional | Cash a pre-funded partner has paid on account and not yet had drawn against a call or a Default, in the commitment currency: a liability to the partner, never capital, and not part of any balance above. Stays with the line when its interest is transferred, until it is withdrawn. Zero when the line holds none. |


## Usage

### Creating an instance

```csharp
using Finbourne.Sdk.Services.Lusid.Model;

var instance = new FundPartnerBalances(
    committed: 0.0d,  // required — The committed capital.
    uncalledCommitment: 0.0d,  // required — The commitment not yet called.
    paidIn: 0.0d,  // required — The capital paid in.
    returned: 0.0d,  // required — The capital returned.
    recallable: 0.0d,  // required — The returned capital that may be recalled.
    unfunded: 0.0d,  // required — The unfunded capital.
    funded: 0.0d,  // required — The funded capital.
    outstandingCalls: 0.0d,  // optional — Capital called but not yet paid in, counting capital that was returned as recallable and has since been recalled. Omitted while a line that has had returned capital marked recallable has not been rebuilt with recalled capital as a balance, since the figure could then miss an unpaid recall.
    callCredit: 0.0d,  // optional — The credit an equalisation kept against the line&#39;s future calls, less what later calls have drawn on it: a liability to the partner, not capital, until a call applies it. Zero when the line holds none.
    callsOutsideCommitment: 0.0d,  // optional — The cumulative capital the partner has paid outside the commitment, in the commitment currency: the call components named outside it (by default equalisation interest and late-payment interest), counted when they are received. One total across every such component. It is neither paid-in capital nor a draw on the uncalled commitment, so it moves no other balance. Zero when the line has paid none.
    callsOutsideCommitmentPortfolioCcy: 0.0d,  // optional — The capital the partner has paid outside the commitment, in the base currency of the portfolio that holds the register line: each receipt at the rate it was booked at, never re-translated at a later rate. Zero when the line has paid none.
    cashOnAccount: 0.0d  // optional — Cash a pre-funded partner has paid on account and not yet had drawn against a call or a Default, in the commitment currency: a liability to the partner, never capital, and not part of any balance above. Stays with the line when its interest is transferred, until it is withdrawn. Zero when the line holds none.
);
```
### Serializing to JSON

```csharp
var json = JsonConvert.SerializeObject(instance, Formatting.Indented);
```

### Deserializing from JSON

```csharp
var instance = JsonConvert.DeserializeObject<FundPartnerBalances>(json);
```



[Back to top](#) · [Back to API list](../../api_endpoints.md) · [Back to Model list](../../models.md) · [Back to README](../../../README.md)

