using System.Data;
using System.Text;
 
public class Program {
    public static void Main() {
        var evaluator = new Evaluator();
        while (evaluator.ParseLine()) {
            try {
                Console.WriteLine(evaluator.Evaluate());
            }
            catch (Exception) {
                Console.WriteLine("Error");
            }
        }
    }
}
 
class Evaluator {
    static Dictionary<char, int> priority = new() {
        ['+'] = 1,
        ['-'] = 1,
        ['*'] = 2,
        ['/'] = 2,
        ['('] = 0,
        [')'] = 1
    };
    string line = "";
    public bool ParseLine() {
        string? newLine = Console.ReadLine();
        if (newLine == null) {
            return false;
        }
        line = newLine;
        return true;
    }
 
    public int Evaluate() {
        return EvaluateRPN(ToRPN());
    }
 
    List<string> ToRPN() {
        var output = new List<string>();
        var stack = new Stack<char>();
 
        stack.Push('(');
        for (int i = 0; i < line.Length; i++) {
            var token = line[i];
            if (char.IsDigit(token)) {
                var number = new StringBuilder();
                while (i < line.Length && char.IsDigit(line[i])) {
                    number.Append(line[i]);
                    i++;
                }
                i--;
                output.Add(number.ToString());
            }
            else if (token == '(') {
                stack.Push(token);
            }
            else if (token == ')') {
                while (stack.Peek() != '(') {
                    output.Add(stack.Pop().ToString());
                }
                stack.Pop();
            }
            else {
                while (priority[stack.Peek()] >= priority[token]) {
                    output.Add(stack.Pop().ToString());
                }
                stack.Push(token);
            }
        }
 
        while (stack.Count > 1) {
            output.Add(stack.Pop().ToString());
        }
 
        return output;
    }
 
    static int EvaluateRPN(List<string> rpn) {
        var stack = new Stack<int>();
        foreach (var token in rpn) {
            if (int.TryParse(token, out var number)) {
                stack.Push(number);
            }
            else {
                var right = stack.Pop();
                var left = stack.Pop();
                stack.Push(token switch {
                    "+" => checked(left + right),
                    "-" => checked(left - right),
                    "*" => checked(left * right),
                    "/" => checked(left / right),
                    _ => throw new Exception()
                });
            }
        }
        return stack.Pop();
    }
}