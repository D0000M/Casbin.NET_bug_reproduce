using Casbin;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            Console.WriteLine("=== Testing Casbin.NET Directly ===");
            var modelPath = "basic_model.conf";
            var policyPath = "basic_policy.csv";
            
            if (!File.Exists(modelPath))
            {
                Console.WriteLine($"Model file does not exist: {modelPath}");
                return;
            }
            
            if (!File.Exists(policyPath))
            {
                Console.WriteLine($"Policy file does not exist: {policyPath}");
                return;
            }
            
            Console.WriteLine($"Model file: {modelPath}");
            Console.WriteLine($"Policy file: {policyPath}");
            
            Console.WriteLine("\n=== Creating Enforcer ===");
            var enforcer = new Enforcer(modelPath, policyPath);
            Console.WriteLine("Enforcer created successfully");
            
            // View policies
            Console.WriteLine("\n=== Current Policies ===");
            var policies = enforcer.GetPolicy();
            Console.WriteLine($"Number of policies: {policies.Count()}");
            foreach (var policy in policies)
            {
                Console.WriteLine($"Policy: [{string.Join(", ", policy)}]");
            }
            
            // Test 1: Directly pass string parameters (should succeed)
            Console.WriteLine("\n=== Test 1: alice reads data1 ===");
            var result1 = await enforcer.EnforceAsync("alice", "data1", "read");
            Console.WriteLine($"Result: {result1} (Expected: True)");
            
            // Test 2: Pass object array (should succeed)
            Console.WriteLine("\n=== Test 2: Using object array ===");
            object[] params2 = new object[] { "alice", "data1", "read" };
            var result2 = await enforcer.EnforceAsync(params2);
            Console.WriteLine($"Result: {result2} (Expected: True)");
            
            // Test 3: Should fail
            Console.WriteLine("\n=== Test 3: alice writes data1 ===");
            var result3 = await enforcer.EnforceAsync("alice", "data1", "write");
            Console.WriteLine($"Result: {result3} (Expected: False)");
            
            // Test 4: bob writes data2 (should succeed)
            Console.WriteLine("\n=== Test 4: bob writes data2 ===");
            var result4 = await enforcer.EnforceAsync("bob", "data2", "write");
            Console.WriteLine($"Result: {result4} (Expected: True)");
            
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"Stack: {ex.StackTrace}");
        }
    }
}