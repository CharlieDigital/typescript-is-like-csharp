// Demonstrates: a C# 15 `closed` record hierarchy with shared fields and an exhaustive switch expression
// Guide: docs/pages/basics/unions-and-closed-hierarchies.md#closed-hierarchies-closed
// Run:   dotnet run src/csharp/fileapps/basics/unions-and-closed-hierarchies/closed-payment-hierarchy.cs

decimal Fee(Payment payment) => payment switch {
  CardPayment card => card.Amount * 0.029m,
  BankTransfer => 0.50m
  // 👆 No `_` arm; add a new subclass and the compiler warns (CS8509)
};

Payment[] payments = [
  new CardPayment(100m, "4242"),
  new BankTransfer(250m, "DE89370400440532013000")
];

foreach (var payment in payments) {
  // 👇 `Amount` lives on the base type so every case has it
  Console.WriteLine($"{payment.GetType().Name}: {payment.Amount} -> fee {Fee(payment)}");
}
// CardPayment: 100 -> fee 2.900
// BankTransfer: 250 -> fee 0.50

public closed record Payment(decimal Amount);

public sealed record CardPayment(decimal Amount, string Last4) : Payment(Amount);

public sealed record BankTransfer(decimal Amount, string Iban) : Payment(Amount);
