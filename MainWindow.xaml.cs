using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Calc
{
    public partial class MainWindow : Window
    {
        string MathExpression = "";
        public MainWindow()
        {
            InitializeComponent();
            List<string> themes = new List<string>() { "GreenBlueTheme", "OtherTheme" };
            ThemeSelector.ItemsSource = themes;
            ThemeSelector.SelectedIndex = 0;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "0";
            MathExpression = "";
        }

        private void Digit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                switch (btn.Tag)
                {
                    case "pm":
                        if (MathExpression.Length == 1)
                        {
                            if (LastCharIsOperator(MathExpression))
                            {
                                MathExpression = MathExpression.Replace("-", "+");
                            }
                        }
                        if (MathExpression.Length >= 2)
                        {
                            if (MathExpression[0].ToString() == "-" && MathExpression[1].ToString() == "(")
                            {
                                MathExpression = MathExpression.Replace("(", "").Replace(")", "").Substring(1);
                            }
                            else
                            {
                                MathExpression = "-" + "(" + MathExpression + ")";
                            }
                        }
                        break;
                    default:
                        {
                            MathExpression += btn.Tag.ToString();
                            break;
                        }
                }
                Display.Text = MathExpression;
            }
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string newMatchExpression = LastCharIsOperator(MathExpression) ? MathExpression.Remove(MathExpression.Length - 1) : MathExpression;
                switch (btn.Tag)
                {
                    case "-": MathExpression = newMatchExpression + "-"; break;
                    case "+": MathExpression = newMatchExpression + "+"; break;
                    case "*": MathExpression = newMatchExpression + "*"; break;
                    case ".": MathExpression = newMatchExpression + "."; break;
                    case "/": MathExpression = newMatchExpression + "÷"; break;
                }
                Display.Text = MathExpression;
            }
        }

        private void BracketsOrBackSpace_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                switch (btn.Tag)
                {
                    case "bs":
                        if (MathExpression.Length > 0)
                        {
                            MathExpression = MathExpression.Length > 1
                                ? MathExpression.Remove(MathExpression.Length - 1)
                                : "0";
                        }
                        break;
                    case "(": MathExpression += "("; break;
                    case ")": MathExpression += ")"; break;
                }
                Display.Text = MathExpression;
            }
        }

        private void CommandButton(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                switch (btn.Tag)
                {
                    case "inv":
                        var rpn = new PolishNotetion(MathExpression).PolishList;
                        var result = EvaluateRPN(rpn);
                        MathExpression = "1/" + result.ToString();
                        rpn = new PolishNotetion(MathExpression).PolishList;
                        result = EvaluateRPN(rpn);
                        MathExpression = result.ToString();
                        break;
                    case "sqrt":
                        rpn = new PolishNotetion(MathExpression).PolishList;
                        result = Math.Sqrt(EvaluateRPN(rpn));
                        MathExpression = result.ToString();
                        break;
                }
                Display.Text = MathExpression;
            }
        }

        private void Result_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                var rpn = new PolishNotetion(MathExpression).PolishList;
                var result = EvaluateRPN(rpn);
                Display.Text = result.ToString().Replace(",",".");
                MathExpression = result.ToString().Replace(",", ".");
            }
        }

        private bool LastCharIsOperator(string expression)
        {
            if (expression == "") return false;
            char last = expression[expression.Length - 1];
            return last == '+' || last == '-' || last == '*' || last == '/' || last == '÷';
        }

        private void ThemeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var style = ThemeSelector.SelectedItem as string;
            var uri = new Uri(style + ".xaml", UriKind.Relative);
            ResourceDictionary resourceDictionary = Application.LoadComponent(uri) as ResourceDictionary;
            Application.Current.Resources.Clear();
            Application.Current.Resources.MergedDictionaries.Add(resourceDictionary);
        }

        public class PolishNotetion
        {
            private List<string> _polishNotetionList;
            public List<string> PolishList => _polishNotetionList;

            public PolishNotetion(string str)
            {
                _polishNotetionList = new List<string>();
                Stack<string> st = new Stack<string>();

                foreach (string t in Split(str))
                {
                    if (double.TryParse(t.Replace('.', ','), out _))
                    {
                        _polishNotetionList.Add(t);
                    }
                    else if (t == "(")
                    {
                        st.Push(t);
                    }
                    else if (t == ")")
                    {
                        while (st.Count > 0 && st.Peek() != "(")
                            _polishNotetionList.Add(st.Pop());
                        if (st.Count > 0) st.Pop();
                    }
                    else
                    {
                        while (st.Count > 0 && Priority(st.Peek()) >= Priority(t))
                            _polishNotetionList.Add(st.Pop());
                        st.Push(t);
                    }
                }
                while (st.Count > 0)
                    _polishNotetionList.Add(st.Pop());
            }
        }

        public static int Priority(string op)
        {
            if (op == "+" || op == "-") return 1;
            if (op == "*" || op == "/") return 2;
            if (op == "neg") return 3;
            return 0;
        }

        public static List<string> Split(string expr)
        {
            List<string> list = new List<string>();
            string num = "";
            bool expectOperand = true;

            for (int i = 0; i < expr.Length; i++)
            {
                char ch = expr[i];

                if (char.IsDigit(ch) || ch == '.')
                {
                    num += ch;
                    expectOperand = false;
                }
                else if (ch == '-' && expectOperand)
                {
                    if (num != "") { list.Add(num); num = ""; }
                    list.Add("neg");
                    expectOperand = true;
                }
                else if (ch == '+' && expectOperand)
                {
                    if (num != "") { list.Add(num); num = ""; }
                    expectOperand = true;
                }
                else if (ch == '÷' || ch == '*' || ch == '/' || ch == '+' || ch == '-' || ch == '(' || ch == ')')
                {
                    if (num != "") { list.Add(num); num = ""; }
                    list.Add(ch.ToString());
                    expectOperand = (ch == '(');
                }
            }
            if (num != "") list.Add(num);
            return list;
        }

        public static double EvaluateRPN(List<string> rpn)
        {
            var stack = new Stack<double>();
            foreach (var token in rpn)
            {
                if (double.TryParse(token.Replace('.', ','), out var num))
                {
                    stack.Push(num);
                }
                else
                {
                    var b = stack.Pop();
                    var a = stack.Pop();
                    stack.Push(token switch
                    {
                        "+" => a + b,
                        "-" => a - b,
                        "*" => a * b,
                        "/" or "÷" => a / b,
                        "neg" => -b,
                        _ => 0
                    });
                }
            }
            return stack.Pop();
        }

        public static void ShowRPN(List<string> rpn)
        {
            MessageBox.Show(string.Join(" ", rpn));
        }
    }
}