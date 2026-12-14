// Avalonia controls use process-wide property and collection-event services.
// Do not access those services concurrently from multiple test workers.
[assembly: DoNotParallelize]
