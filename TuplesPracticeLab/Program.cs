using TuplesPracticeLab.Demos;
using TuplesPracticeLab.Exercises;

var menuItems = new (string Title, Func<Task> Run)[]
{
    ("Basic Tuple Syntax Demo", () => RunSync(BasicTupleSyntaxDemo.Run)),
    ("Named Tuple Elements Demo", () => RunSync(NamedTupleElementsDemo.Run)),
    ("Return Multiple Values Demo", () => RunSync(ReturnMultipleValuesDemo.Run)),
    ("Tuple Deconstruction Demo", () => RunSync(TupleDeconstructionDemo.Run)),
    ("Tuple Discards Demo", () => RunSync(TupleDiscardsDemo.Run)),
    ("Tuples vs Out Parameters Demo", () => RunSync(TuplesVsOutParametersDemo.Run)),
    ("Refactor Out to Tuple Demo", () => RunSync(RefactorOutToTupleDemo.Run)),
    ("Tuples vs Records Demo", () => RunSync(TuplesVsRecordsDemo.Run)),
    ("Tuples vs Anonymous Types Demo", () => RunSync(TuplesVsAnonymousTypesDemo.Run)),
    ("Tuples in LINQ Select Demo", () => RunSync(TuplesInLinqSelectDemo.Run)),
    ("Tuples in GroupBy Demo", () => RunSync(TuplesInGroupByDemo.Run)),
    ("Tuples in Ordering Demo", () => RunSync(TuplesInOrderingDemo.Run)),
    ("Tuples in Dictionaries Demo", () => RunSync(TuplesInDictionariesDemo.Run)),
    ("Tuple Equality Demo", () => RunSync(TupleEqualityDemo.Run)),
    ("Tuples with Switch Expressions Demo", () => RunSync(TuplesWithSwitchExpressionsDemo.Run)),
    ("Tuple Foreach Deconstruction Demo", () => RunSync(TupleForeachDeconstructionDemo.Run)),
    ("Tuples with Local Functions Demo", () => RunSync(TuplesWithLocalFunctionsDemo.Run)),
    ("Async Tuple Demo", AsyncTupleDemo.RunAsync),
    ("Private Tuple Public Record Demo", () => RunSync(PrivateTuplePublicRecordDemo.Run)),
    ("Tuple Overuse Demo", () => RunSync(TupleOveruseDemo.Run)),
    ("Tuple Mutability Demo", () => RunSync(TupleMutabilityDemo.Run)),
    ("Tuple Parsing and Validation Demo", () => RunSync(TupleParsingValidationDemo.Run)),
    ("Tuple Pagination Demo", () => RunSync(TuplePaginationDemo.Run)),
    ("Student Challenges", () => RunSync(TupleStudentChallenges.Run)),
    ("Student Challenge Solutions", () => RunSync(TupleStudentChallenges.ShowSolutions))
};

while (true)
{
    Console.Clear();
    Console.WriteLine("Tuples Practice Lab");
    Console.WriteLine("-------------------");

    for (int i = 0; i < menuItems.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {menuItems[i].Title}");
    }

    Console.WriteLine("0. Exit");
    Console.Write("Choose a demo: ");

    string? input = Console.ReadLine();
    if (input == "0")
    {
        break;
    }

    if (int.TryParse(input, out int choice) && choice >= 1 && choice <= menuItems.Length)
    {
        Console.Clear();
        Console.WriteLine(menuItems[choice - 1].Title);
        Console.WriteLine(new string('-', menuItems[choice - 1].Title.Length));
        await menuItems[choice - 1].Run();
    }
    else
    {
        Console.WriteLine("Invalid choice.");
    }

    Console.WriteLine();
    Console.Write("Press Enter to return to the menu...");
    Console.ReadLine();
}

static Task RunSync(Action action)
{
    action();
    return Task.CompletedTask;
}
