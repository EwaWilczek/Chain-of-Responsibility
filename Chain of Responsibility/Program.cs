using System;

namespace SupportChainDemo
{
    // Rodzaje zgloszen obslugiwane przez system.
    public enum TicketType { Technical, Billing, General }

    // Zgloszenie (bilet) klienta.
    public class Ticket
    {
        public int Id { get; }
        public TicketType Type { get; }
        public string Description { get; }

        public Ticket(int id, TicketType type, string description)
        {
            Id = id;
            Type = type;
            Description = description ?? throw new ArgumentNullException(nameof(description));
        }
    }

    // ===== Handler (abstrakcyjny) =====
    // Przechowuje nastepny ogniwo lancucha i definiuje wspolny przebieg obslugi.
    public abstract class SupportHandler
    {
        protected SupportHandler _next;

        // Ustawia kolejny handler i zwraca go (umozliwia plynne laczenie).
        public SupportHandler SetNext(SupportHandler next)
        {
            _next = next;
            return next;
        }

        // Probuje obsluzyc zgloszenie; konkretne handlery nadpisuja te metode.
        public abstract void Handle(Ticket ticket);

        // Przekazuje zgloszenie dalej lub konczy lancuch komunikatem.
        protected void PassToNext(Ticket ticket)
        {
            if (_next != null)
                _next.Handle(ticket);
            else
                Console.WriteLine($"[BRAK OBSLUGI] Zgloszenie #{ticket.Id} ({ticket.Type}) nie zostalo obsluzone.");
        }
    }

    // ===== ConcreteHandler =====
    public class TechnicalHandler : SupportHandler
    {
        public override void Handle(Ticket ticket)
        {
            if (ticket.Type == TicketType.Technical)
                Console.WriteLine($"[Dzial techniczny] Zgloszenie #{ticket.Id}: {ticket.Description}");
            else
                PassToNext(ticket);
        }
    }

    public class BillingHandler : SupportHandler
    {
        public override void Handle(Ticket ticket)
        {
            if (ticket.Type == TicketType.Billing)
                Console.WriteLine($"[Dzial rozliczen] Zgloszenie #{ticket.Id}: {ticket.Description}");
            else
                PassToNext(ticket);
        }
    }

    public class GeneralHandler : SupportHandler
    {
        public override void Handle(Ticket ticket)
        {
            if (ticket.Type == TicketType.General)
                Console.WriteLine($"[Dzial ogolny] Zgloszenie #{ticket.Id}: {ticket.Description}");
            else
                PassToNext(ticket);
        }
    }

    // ===== Client =====
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("=== System obslugi zgloszen (Chain of Responsibility) ===\n");

            // Budowa lancucha: techniczny -> rozliczenia -> ogolny.
            SupportHandler chain = new TechnicalHandler();
            var billing = new BillingHandler();
            var general = new GeneralHandler();
            chain.SetNext(billing).SetNext(general);

            // Kod kliencki generuje rozne zgloszenia i przekazuje je do lancucha.
            Ticket[] tickets =
            {
                new Ticket(1, TicketType.Billing,   "Bledna kwota na fakturze"),
                new Ticket(2, TicketType.Technical, "Nie dziala logowanie do panelu"),
                new Ticket(3, TicketType.General,   "Pytanie o godziny otwarcia"),
                new Ticket(4, TicketType.Technical, "Strona laduje sie bardzo wolno"),
            };

            foreach (var t in tickets)
                chain.Handle(t);

            Console.WriteLine("\n=== Test poprawnosci ===");
            TestChain();
        }

        private static void TestChain()
        {
            SupportHandler chain = new TechnicalHandler();
            chain.SetNext(new BillingHandler()).SetNext(new GeneralHandler());

            // 1) Zgloszenie rozliczeniowe powinno trafic do dzialu rozliczen.
            var sw = new System.IO.StringWriter();
            var original = Console.Out;
            Console.SetOut(sw);
            chain.Handle(new Ticket(10, TicketType.Billing, "test"));
            Console.SetOut(original);
            bool ok1 = sw.ToString().Contains("[Dzial rozliczen]");
            Console.WriteLine(ok1
                ? "OK: zgloszenie Billing trafia do dzialu rozliczen."
                : "BLAD: zgloszenie Billing nie zostalo poprawnie skierowane.");

            // 2) Niepelny lancuch (tylko techniczny) i zgloszenie ogolne -> brak obslugi.
            var sw2 = new System.IO.StringWriter();
            Console.SetOut(sw2);
            new TechnicalHandler().Handle(new Ticket(11, TicketType.General, "test"));
            Console.SetOut(original);
            bool ok2 = sw2.ToString().Contains("[BRAK OBSLUGI]");
            Console.WriteLine(ok2
                ? "OK: nieobsluzone zgloszenie konczy lancuch komunikatem."
                : "BLAD: brak komunikatu o nieobsluzonym zgloszeniu.");
        }
    }
}