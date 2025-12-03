namespace _20251202_709
{
    using System;

    class Solution
    {
        public string ToLowerCase(string input) 
        {
            string result = "";  

            char[] chars = input.ToCharArray();

            foreach (char x in chars) 
            {
                if (x >= 'A' && x <= 'Z') 
                    result += (char)(x + 32); 
                else
                    result += x; 
            }

            return result; 
        }
    }

    class Program
    {
        static void Main()
        {
            Solution sol = new Solution();
            Console.Write("請輸入字串：");
            string input = Console.ReadLine();
            string output = sol.ToLowerCase(input);
            Console.WriteLine("轉換後：" + output);
        }
    }

}
