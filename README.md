# csharp-fraudulent-orders-investigation

A C# console application that filters and identifies potentially fraudulent orders based on specific order ID patterns.

## Description

This program performs automated fraud detection by:
1. **Scanning Order IDs**: Iterating through a collection of order identifiers
2. **Pattern Matching**: Using string methods to identify suspicious patterns
3. **Filtering Results**: Isolating orders that match fraud criteria
4. **Reporting**: Displaying flagged orders for investigation

The application demonstrates practical string manipulation and filtering techniques commonly used in fraud detection and data analysis systems.

## Fraud Detection Criteria

The system flags orders with IDs that start with **"B"** as potentially fraudulent and requiring investigation.

**Flagged Pattern**: Orders beginning with "B" (e.g., B123, B177, B179)  
**Safe Patterns**: Orders starting with other letters (A, C, G, etc.)

## Sample Data

| Order ID | Status | Reason |
|----------|--------|--------|
| B123 | ⚠️ Flagged | Starts with "B" |
| C234 | ✓ Safe | Starts with "C" |
| A345 | ✓ Safe | Starts with "A" |
| C15 | ✓ Safe | Starts with "C" |
| B177 | ⚠️ Flagged | Starts with "B" |
| G3003 | ✓ Safe | Starts with "G" |
| C235 | ✓ Safe | Starts with "C" |
| B179 | ⚠️ Flagged | Starts with "B" |

## How to Run

```bash
dotnet run
```

## Example Output

```
B123
B177
B179
```

*Only orders matching the fraud pattern (starting with "B") are displayed for investigation.*

## Concepts Demonstrated

- **String Methods**: Using `StartsWith()` for pattern matching
- **Array Iteration**: Foreach loop for processing collections
- **Conditional Logic**: If statements for filtering
- **Data Filtering**: Extracting specific records from datasets
- **Fraud Detection Logic**: Implementing business rules programmatically

## String Methods Used

### `StartsWith(string value)`
Returns `true` if the string begins with the specified value, `false` otherwise.

```csharp
"B123".StartsWith("B")  // Returns: true
"C234".StartsWith("B")  // Returns: false
```

## Real-World Applications

This pattern is used in:
- **E-commerce Fraud Detection**: Identifying suspicious order patterns
- **Security Systems**: Flagging anomalous transactions
- **Data Validation**: Filtering records by prefix or pattern
- **Compliance Monitoring**: Detecting non-compliant identifiers
- **Order Processing**: Routing orders for manual review
- **Risk Assessment**: Categorizing transactions by risk level

## Extensibility

The fraud detection logic can be extended to:
- Check multiple prefix patterns (B, X, Z)
- Validate order ID formats with regex
- Apply complex business rules (length, suffix, numeric patterns)
- Integrate with external fraud databases
- Log flagged orders to files or databases
- Send alerts for high-risk orders
