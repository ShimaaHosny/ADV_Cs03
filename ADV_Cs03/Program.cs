namespace ADV_Cs03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Create collection
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            // 2. Print collection, count, first and last grade
            Console.WriteLine("Grades: " + string.Join(", ", grades));
            Console.WriteLine("Count: " + grades.Count);
            Console.WriteLine("First Grade: " + grades.First());
            Console.WriteLine("Last Grade: " + grades.Last());

            // 3. Sort ascending
            grades.Sort();
            Console.WriteLine("Sorted Grades: " + string.Join(", ", grades));

            // 4. First grade above 90
            int firstAbove90 = grades.FirstOrDefault(g => g > 90);
            Console.WriteLine("First grade above 90: " + firstAbove90);

            // 5. All failing grades (below 75)
            var failing = grades.Where(g => g < 75).ToList();
            Console.WriteLine("Failing Grades: " + string.Join(", ", failing));

            // 6. Remove failing grades
            grades.RemoveAll(g => g < 75);
            Console.WriteLine("Grades after removing failing: " + string.Join(", ", grades));

            // 7. Check if any grade equals 100
            Console.WriteLine("Contains 100? " + grades.Contains(100));

            // 8. Convert to List<string>
            List<string> gradeStrings = grades.Select(g => $"Grade: {g}").ToList();
            Console.WriteLine("Grades as strings: " + string.Join(", ", gradeStrings));


            //---------------------------------------------------------------------------------------//
            // 1. Add players
            var leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            // 2. Print all entries (sorted by key)
            Console.WriteLine("Leaderboard:");
            foreach (var kvp in leaderboard)
            {
                Console.WriteLine($"{kvp.Key} = {kvp.Value}");
            }

            // 3. First key and value
            Console.WriteLine("First Key: " + leaderboard.First().Key);
            Console.WriteLine("First Value: " + leaderboard.First().Value);

            // 4. Check if score 500 exists
            Console.WriteLine("Contains score 500? " + leaderboard.ContainsKey(500));

            // 5. Safely get player with score 999
            leaderboard.TryGetValue(999, out string player999);
            Console.WriteLine("Player with score 999: " + (player999 ?? "Not found"));

            // 6. Remove player with score 200
            leaderboard.Remove(200);
            Console.WriteLine("Updated Leaderboard:");
            foreach (var kvp in leaderboard)
            {
                Console.WriteLine($"{kvp.Key} = {kvp.Value}");
            }
            //---------------------------------------------------------------------------------//
            var phoneBook = new Dictionary<string, string>
        {
            {"Ahmed", "01011111111"},
            {"Sara", "01022222222"},
            {"Ali", "01033333333"},
            {"Mona", "01044444444"}
        };

            // Add or update
            phoneBook["Tamer"] = "01055555555";

            // Add duplicate using .Add() with try-catch
            try
            {
                phoneBook.Add("Ahmed", "01099999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            // Add duplicate using TryAdd
            bool success = phoneBook.TryAdd("Sara", "01088888888");
            Console.WriteLine("TryAdd succeeded? " + success);

            // Search for non-existent contact
            if (!phoneBook.ContainsKey("Hany"))
                Console.WriteLine("Hany not found");

            // Get contact with fallback
            string contact = phoneBook.GetValueOrDefault("Hany", "Not Found");
            Console.WriteLine("Hany: " + contact);

            // Print all keys and values
            Console.WriteLine("Keys: " + string.Join(", ", phoneBook.Keys));
            Console.WriteLine("Values: " + string.Join(", ", phoneBook.Values));

            //--------------------------------------------------------------------//
            // 1. HashSet with case-insensitive comparer
            var emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ahmed@test.com",
            "AHMED@test.com",
            "sara@test.com",
            "Sara@Test.Com"
        };

            // 2. Count
            Console.WriteLine("Unique Emails Count: " + emails.Count);
            // Explanation: Case-insensitive, so duplicates ignored

            // 3. Sets
            var setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            var setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            var union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine("Union: " + string.Join(", ", union));

            var intersect = new HashSet<int>(setA);
            intersect.IntersectWith(setB);
            Console.WriteLine("Intersect: " + string.Join(", ", intersect));

            var except = new HashSet<int>(setA);
            except.ExceptWith(setB);
            Console.WriteLine("Except: " + string.Join(", ", except));

            // 4. Subset
            bool isSubset = new HashSet<int> { 1, 2 }.IsSubsetOf(setA);
            Console.WriteLine("{1,2} is subset of Set A? " + isSubset);

            //------------------------------------------------------------------//
            var queue = new Queue<string>();
            queue.Enqueue("Report.pdf");
            queue.Enqueue("Invoice.pdf");
            queue.Enqueue("Letter.docx");
            queue.Enqueue("Resume.pdf");
            queue.Enqueue("Photo.jpg");

            // 1. Print queue
            Console.WriteLine("Queue: " + string.Join(", ", queue));
            Console.WriteLine("Count: " + queue.Count);

            // 2. Peek
            Console.WriteLine("Next to print: " + queue.Peek());

            // 3. Process queue
            while (queue.Count > 0)
            {
                Console.WriteLine("Printing: " + queue.Dequeue());
            }

            // 4. TryDequeue on empty queue
            bool success1 = queue.TryDequeue(out string doc);
            Console.WriteLine("TryDequeue success? " + success1 + ", doc: " + doc);

            //-----------------------------------------------------------------------------//
            var history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            // 2. Peek current page
            Console.WriteLine("Current page: " + history.Peek());

            // 3. Press back 3 times
            for (int i = 0; i < 3; i++)
            {
                string leaving = history.Pop();
                Console.WriteLine("Back from: " + leaving);
            }

            // 4. Current page after going back
            Console.WriteLine("Current page now: " + history.Peek());

            // 5. TryPop on empty stack
            history.Clear();
            bool success2 = history.TryPop(out string page);
            Console.WriteLine("TryPop success? " + success2 + ", page: " + page);
        }
    }
}
