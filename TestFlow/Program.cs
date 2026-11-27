using System;
using Microsoft.EntityFrameworkCore;
namespace TestFlow
{
    internal class Program
    {
        public async static void AddTestCase(TestCases newTestCase)
        {
            try
            {
                using (TestFlowContect ctx = new())
                {
                    ctx.TestCases.Add(newTestCase);
                    int rows = ctx.SaveChanges();
                    Console.WriteLine($"{rows} lines modified ");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }

        public static void DeleteTestCase(TestCases newTestCase = null, int testCaseId = 0)
        {
            if (newTestCase == null && testCaseId == 0)
            {
                throw new Exception("חובה לשלוח לפחות פרמטר אחד");
            }
            try
            {
                using TestFlowContect ctx = new();
                int targetId = testCaseId != 0 ? testCaseId : (newTestCase?.Id ?? 0);
                if (targetId != 0)
                {
                    var entity = ctx.TestCases.Find(targetId);
                    if (entity != null)
                    {
                        ctx.TestCases.Remove(entity);
                        ctx.SaveChanges();
                        Console.WriteLine("השדות נמחקו בהצלחה");
                    }
                    else
                    {
                        Console.WriteLine("הנושא לא נמצא במסד הנתונים.");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"cant delete: {e.Message}");
            }
        }
        public static void GetSuitesWithProjectByFilter(string projectNamePart)
        {
            try
            {
                using TestFlowContect ctx = new();

                var filteredSuites = ctx.TestSuites
                    .Include(ts => ts.Project)
                    .Where(ts => ts.Project != null && ts.Project.Name.Contains(projectNamePart))
                    .ToList();

                Console.WriteLine($"\n--- TestSuites where Project Name contains '{projectNamePart}' ---");
                foreach (var suite in filteredSuites)
                {
                    Console.WriteLine($"Suite Id: {suite.Id} | Suite Name: {suite.Name} | Project: {suite.Project?.Name}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error querying suites: {e.Message}");
            }
        }
        public static void PrintAllTablesContent()
        {
            try
            {
                using TestFlowContect ctx = new();

                Console.WriteLine("\n=== Projects ===");
                foreach (var p in ctx.Projects.ToList())
                {
                    Console.WriteLine($"Id: {p.Id} | Name: {p.Name} | Description: {p.Description} | CreatedAt: {p.CreatedAt}");
                }

                Console.WriteLine("\n=== TestSuites ===");
                foreach (var ts in ctx.TestSuites.Include(s => s.Project).ToList())
                {
                    Console.WriteLine($"Id: {ts.Id} | Name: {ts.Name} | ProjectId: {ts.ProjectId} ({ts.Project?.Name}) | Description: {ts.Description}");
                }

                Console.WriteLine("\n=== TestCases ===");
                foreach (var tc in ctx.TestCases.ToList())
                {
                    Console.WriteLine($"Id: {tc.Id} | Title: {tc.Title} | TestSuiteId: {tc.TestSuiteId} | ExpectedResult: {tc.ExpectedResult}");
                }

                Console.WriteLine("\n=== Users ===");
                foreach (var u in ctx.Users.ToList())
                {
                    Console.WriteLine($"Id: {u.Id} | NationalId: {u.NationalId} | Name: {u.Name} | Email: {u.Email} | Role: {u.Role}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error printing tables: {e.Message}");
            }
        }

        static void Main(string[] args)
        {
            TestFlowContect ctx = new TestFlowContect();

            
            if (ctx.Database.EnsureCreated())
            {
                Console.WriteLine("DB is created now");
            }
            else
            {
                Console.WriteLine("DB has been exists");
            }

            GetSuitesWithProjectByFilter("E-Commerce");
            PrintAllTablesContent();

            // יצירת פרויקטים (ללא ציון Id ידני - מסד הנתונים נותן לבד)
            //Projects p1 = new Projects()
            //{
            //    Name = "E-Commerce System",
            //    Description = "Online shopping web app",
            //    CreatedById = 1,
            //    CreatedAt = DateTime.Now
            //};

            //Projects p2 = new Projects()
            //{
            //    Name = "Mobile Banking",
            //    Description = "iOS and Android financial app",
            //    CreatedById = 1,
            //    CreatedAt = DateTime.Now
            //};

            //Projects p3 = new Projects()
            //{
            //    Name = "Admin Dashboard",
            //    Description = "Management portal",
            //    CreatedById = 1,
            //    CreatedAt = DateTime.Now
            //};

            //ctx.Projects.AddRange(p1, p2, p3);
            //ctx.SaveChanges(); // שומרים כדי שייווצרו IDs אמיתיים לפרויקטים

            //// יצירת סוויטות בדיקה (ללא Id ידני, משתמשים ב-p1.Id שנוצר אוטומטית)
            //TestSuites ts1 = new TestSuites()
            //{
            //    ProjectId = p1.Id,
            //    Name = "Checkout Flow",
            //    Description = "Payment and order completion tests"
            //};

            //TestSuites ts2 = new TestSuites()
            //{
            //    ProjectId = p1.Id,
            //    Name = "User Authentication",
            //    Description = "Login and registration tests"
            //};

            //TestSuites ts3 = new TestSuites()
            //{
            //    ProjectId = p2.Id,
            //    Name = "Fund Transfer",
            //    Description = "Money transfer between accounts"
            //};

            //ctx.TestSuites.AddRange(ts1, ts2, ts3);
            //ctx.SaveChanges(); // שומרים כדי שייווצרו IDs לסוויטות


            //// --- 1. הוספת 3 נתונים ללא הפונקציה (ישירות דרך AddRange, ללא Id ידני) ---
            //TestCases tc1 = new TestCases()
            //{
            //    TestSuiteId = ts1.Id,
            //    Title = "Pay with Credit Card",
            //    Description = "Verify successful payment using valid credit card details",
            //    PreConditions = new string[] { "User has items in cart", "Checkout page is open" },
            //    Steps = new string[] { "Enter card number", "Enter CVV", "Click Pay" },
            //    ExpectedResult = "Order confirmation screen is displayed",
            //    CreatedById = 1,
            //    CreatedAt = DateTime.Now
            //};

            //TestCases tc2 = new TestCases()
            //{
            //    TestSuiteId = ts2.Id,
            //    Title = "Valid Login",
            //    Description = "Verify login with correct credentials",
            //    PreConditions = new string[] { "User is registered" },
            //    Steps = new string[] { "Enter email", "Enter password", "Click Login" },
            //    ExpectedResult = "User redirected to home page",
            //    CreatedById = 1,
            //    CreatedAt = DateTime.Now
            //};

            //TestCases tc3 = new TestCases()
            //{
            //    TestSuiteId = ts3.Id,
            //    Title = "Transfer Funds Successfully",
            //    Description = "Verify money transfer to another account",
            //    PreConditions = new string[] { "Sufficient balance in account" },
            //    Steps = new string[] { "Enter target account", "Enter amount", "Confirm transfer" },
            //    ExpectedResult = "Balance updated and success message shown",
            //    CreatedById = 1,
            //    CreatedAt = DateTime.Now
            //};

            //ctx.TestCases.AddRange(tc1, tc2, tc3);
            //ctx.SaveChanges();
            //Console.WriteLine("3 rows added successfully to each table!");


            //// --- 2. הוספת נתון 1 נוסף דרך הפונקציה (קליטה מהמשתמש באנגלית) ---
            //Console.WriteLine("\n=== Add New Test Case via Function ===");
            //Console.Write("Enter Test Title: ");
            //string titleInput = Console.ReadLine();

            //Console.Write("Enter Expected Result: ");
            //string expectedInput = Console.ReadLine();

            //TestCases userTestCase = new TestCases()
            //{
            //    TestSuiteId = ts1.Id,
            //    Title = titleInput,
            //    Description = "Created by user input",
            //    PreConditions = new string[] { "User is logged in" },
            //    Steps = new string[] { "Step 1", "Step 2" },
            //    ExpectedResult = expectedInput,
            //    CreatedById = 1,
            //    CreatedAt = DateTime.Now
            //};

            //AddTestCase(userTestCase);


            //// --- 3. מחיקת 2 דברים באמצעות הפונקציה (אחד לפי ID ואחד לפי אובייקט) ---

            //// א. מחיקה לפי ID (לדוגמה מחיקת הטסט שה-Id שלו הוא 1)
            //Console.WriteLine("\n--- Deleting by ID ---");
            //DeleteTestCase(testCaseId: 1);

            //// ב. מחיקה לפי אובייקט (לדוגמה מחיקת הטסט שה-Id שלו הוא 2 דרך שליחת האובייקט tc2)
            //Console.WriteLine("\n--- Deleting by Object ---");
            //DeleteTestCase(newTestCase: tc2);
        }
    }
}