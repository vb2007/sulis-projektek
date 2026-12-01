using HorgaszAdmin_VB_Lib.Enums;
using HorgaszAdmin_VB_Lib.Models;
using HorgaszAdmin_VB_Lib.Services;

namespace HorgaszAdmin_VB_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PermitEvaluator evaluator = new();

            Angler adult = new("Kiss Béla", new DateOnly(1990, 1, 1));
            Angler child = new("Kiss Peti", new DateOnly(2018, 1, 1));

            adult.MembershipFeeYears.Add(2026);

            FishingArea river = new("Tisza");
            FishingArea protectedArea = new("Védett tó", true);

            Request(evaluator, adult, river, PermitType.Daily, "2026-05-01", "2026-05-01");
            Request(evaluator, adult, river, PermitType.Daily, "2026-05-01", "2026-05-01");
            Request(evaluator, adult, protectedArea, PermitType.Annual, "2026-03-01", "2026-12-31");
            Request(evaluator, child, protectedArea, PermitType.Daily, "2026-05-10", "2026-05-10");
            Request(evaluator, adult, protectedArea, PermitType.Daily, "2026-05-10", "2026-05-10");
            Request(evaluator, child, protectedArea, PermitType.Daily, "2026-05-10", "2026-05-10", adult);
            Request(evaluator, adult, river, PermitType.Periodic, "2026-06-01", "2026-06-10");
        }

        static void Request(PermitEvaluator evaluator, Angler angler, FishingArea area,
            PermitType type, string start, string end, Angler? companion = null)
        {
            Result result = evaluator.Evaluate(angler, area, type, DateOnly.Parse(start), DateOnly.Parse(end), companion);

            Console.WriteLine($"{angler.Name} - {area.Name} - {type} {start}..{end}: {result}");
        }
    }
}
