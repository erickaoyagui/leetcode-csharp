using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solutions
{
    public class ValidParenthesesSolution
    {
        public bool IsValid(string s)
        {
            // Create a stack to keep track of opening brackets
            Stack<char> stack = new Stack<char>();

            // Iterate through each character in the string
            foreach (char c in s)
            {
                // If the character is an opening bracket, push it onto the stack
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                // If the character is a closing bracket, check if it matches the top of the stack
                else
                {
                    // If the stack is empty or the top of the stack does not match the closing bracket, return false
                    if (stack.Count == 0 || !IsMatchingPair(stack.Pop(), c))
                    {
                        return false;
                    }
                }
            }
            // If the stack is empty, all brackets were matched correctly; otherwise, return false
            return stack.Count == 0;
        }

        private bool IsMatchingPair(char open, char close)
        {
            if (
                (open == '(' && close == ')') ||
                (open == '[' && close == ']') ||
                (open == '{' && close == '}')
            ) return true;
            else return false;
        }
    }
}