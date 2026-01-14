/*
Fraudulent Order Investigation System
Scans a collection of order IDs and identifies potentially fraudulent orders
based on specific pattern matching criteria (orders starting with "B").
Demonstrates string filtering, conditional logic, and fraud detection algorithms.
*/

// Array of order IDs to be scanned for potential fraud
// Contains a mix of orders from different sources (B, C, A, G prefixes)
string[] orderIDs = ["B123", "C234", "A345", "C15", "B177", "G3003", "C235", "B179"];

// Iterate through each order ID to perform fraud detection analysis
foreach (string orderID in orderIDs)
{
  // Check if the order ID starts with "B" - the fraud detection pattern
  // StartsWith() performs a case-sensitive prefix check
  // Orders beginning with "B" are flagged as potentially fraudulent
  if (orderID.StartsWith("B"))
  {
    // Output the flagged order ID for investigation
    // Only suspicious orders are displayed to investigators
    Console.WriteLine(orderID);
  }
}