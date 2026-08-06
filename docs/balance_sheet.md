# Balance Sheet Read Model

The Balance Sheet in the School ERP Accounting system answers the question:
**"What is the financial position of the organization AS OF a specific date?"**

## Reporting Architecture

The Balance Sheet directly queries the accounting truth (`JournalEntryLine`) and is independent of other reports like Profit & Loss.

```mermaid
graph TD
    J[Journal Entry Lines]
    A[Accounting Balance Helper]
    
    J --> A
    A --> PL[Profit & Loss Reader]
    A --> BS[Balance Sheet Reader]
    
    PL -.-> |Conceptually| NetResult[Net Profit/Loss]
    BS --> |Calculates inline| NetResult
    
    NetResult --> CYP[Current Year Profit Synthetic Account]
    CYP --> Eq[Equity Section]
```

### Key Architectural Decisions

1. **Independent Derivation**
   The Balance Sheet reads directly from posted journals. It does not call the Profit & Loss module to obtain the net result. Both modules independently calculate the result using the same base data.

2. **Synthetic Current Year Profit Account**
   To satisfy the Accounting Equation (`Assets = Liabilities + Equity`), the Balance Sheet synthesizes a dynamic account called "Current Year Profit" (Account Code: `CYP`). This represents the net movement of all Income and Expense accounts during the financial year up to the `AsOfDate`.
   This account is injected into the root of the Equity section.

3. **Accounting Equation Enforcement**
   The Balance Sheet always verifies that the Accounting Equation holds true. The DTO includes a boolean flag `AccountingEquationSatisfied` and a `Difference` field.

4. **Zero-Balance Exclusion Logic**
   Accounts are only excluded if they have absolutely no activity up to the `AsOfDate`. That is, if `Opening == 0`, `Movement == 0`, and `Closing == 0`. An account with movement that happens to result in a closing balance of zero is retained for audit transparency.

## Future Migration Readiness

When migrating 10 years of legacy ERP data, we expect to load "Opening Balances" (representing the Balance Sheet as of the day before the new system starts) and then process new journals from that point forward.

The Balance Sheet is fully compatible with this approach:
- Opening balances will be entered as standard journal entries (e.g., via a "Migration" or "Opening Balance" voucher) dated prior to the active financial year, or precisely on the start date as recognized starting positions.
- Because it aggregates dynamically from all prior activity, past years' retained earnings will naturally roll up if the data is migrated fully, or can be explicitly seeded in a "Retained Earnings" equity account during migration.
