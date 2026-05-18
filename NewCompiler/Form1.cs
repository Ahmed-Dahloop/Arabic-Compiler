using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace NewCompiler
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, string> tokenPatterns = new Dictionary<string, string>
        {
            { "KEYWORD", @"\b(اذا|طالما|متغير)\b" },   
            { "IDENT", @"\b[_a-zA-Z][\w]*\b" },        
            { "NUM", @"\b\d+\b" },                     
            { "OPERATOR", @"[+\-*/><=!]+" },           
            { "ASSIGN", @"=" },                        
            { "LPAREN", @"\(" },                       
            { "RPAREN", @"\)" },                       
            { "LBRACE", @"\{" },                       
            { "RBRACE", @"\}" },                      
            { "SEMICOLON", @";" }                      
        };

        private List<Tuple<string, string>> tokens; 

        public Form1()
        {
            InitializeComponent();
         
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text.Trim();
            txtOutput.Clear();
            lblError.Text = string.Empty;

            try
            {
                
                tokens = Tokenize(input);

               
                txtOutput.AppendText("Tokens:\r\n");
                foreach (var token in tokens)
                {
                    txtOutput.AppendText($"[{token.Item1}]: {token.Item2}\r\n");
                }

                Console.Beep(); 
            }
            catch (Exception ex)
            {
                lblError.Text = $"Error: {ex.Message}";
                Console.Beep(); 
            }
        }

        private List<Tuple<string, string>> Tokenize(string input)
        {
            List<Tuple<string, string>> tokenList = new List<Tuple<string, string>>();
            int position = 0;

            while (position < input.Length)
            {
                bool matched = false;

                foreach (var pattern in tokenPatterns)
                {
                    var regex = new Regex($"^{pattern.Value}");
                    var match = regex.Match(input.Substring(position));

                    if (match.Success)
                    {
                        tokenList.Add(new Tuple<string, string>(pattern.Key, match.Value));
                        position += match.Value.Length;
                        matched = true;
                        break;
                    }
                }

                if (!matched)
                {
                    if (!char.IsWhiteSpace(input[position]))
                    {
                        throw new Exception($"Unrecognized token at position {position}: {input[position]}");
                    }
                    position++;
                }
            }

            return tokenList;
        }

        private void btnRunParser_Click(object sender, EventArgs e)
        {
           
            lblError.Text = string.Empty;
            txtOutput.Clear();

            try
            {
                
                List<string> tokenStrings = new List<string>();
                foreach (var token in tokens)
                {
                    tokenStrings.Add(token.Item2);//بياخد value بس مش key
                }

                
                Parser parser = new Parser(tokenStrings);
                ParseTreeNode parseTree = parser.ParseProgram();
                txtOutput.AppendText("Parse Tree Structure:\r\n");
                DisplayParseTree(parseTree, 0);
            }
            catch (Exception ex)
            {
            
                lblError.Text = $"Error: {ex.Message}";
                txtOutput.Clear();                                                                                                     
            }

        }

        private void DisplayParseTree(ParseTreeNode node, int level)
        {
            if (node.Children.Count == 0)
            {
                // Terminal nodes 
                txtOutput.AppendText($"{new string(' ', 4 * level)}{node.Value}\r\n");
            }
            else
            {
                // Non-terminal nodes (program, statement list, etc.)
                txtOutput.AppendText($"{new string(' ', 4 * level)}{node.Value} → ");
                txtOutput.AppendText(string.Join(" ", node.Children.ConvertAll(c => c.Value)));
                txtOutput.AppendText("\r\n");

                
                foreach (var child in node.Children)
                {
                    DisplayParseTree(child, level + 1);
                }
            }
        }

        public class ParseTreeNode
        {
            public string Value;                
            public List<ParseTreeNode> Children; 

            public ParseTreeNode(string value)
            {
                Value = value;
                Children = new List<ParseTreeNode>();
            }

            public void AddChild(ParseTreeNode child)
            {
                Children.Add(child);
            }
        }

        public class Parser
        {
            private List<string> tokens; 
            private int index = 0;       

            public Parser(List<string> inputTokens)
            {
                tokens = inputTokens;
            }

            private string CurrentToken()
            {
                return index < tokens.Count ? tokens[index] : null;
            }

            private void Match(string expected)
            {
                if (CurrentToken() == expected)
                {
                    index++;
                }
                else
                {
                    throw new Exception($"Syntax Error: Expected '{expected}', found '{CurrentToken()}'");
                }
            }

            public ParseTreeNode ParseProgram()
            {
                ParseTreeNode programNode = new ParseTreeNode("<program>");
                programNode.AddChild(ParseStatementList());
                return programNode;
            }

            private ParseTreeNode ParseStatementList()
            {
                ParseTreeNode statementListNode = new ParseTreeNode("<statement_list>");

                while (CurrentToken() != null)
                {
                    statementListNode.AddChild(ParseStatement());
                }

                return statementListNode;
            }

            private ParseTreeNode ParseStatement()
            {
                if (CurrentToken() == "اذا")
                    return ParseIfStatement();
                else if (CurrentToken() == "طالما")
                    return ParseWhileStatement();
                else if (CurrentToken() == "متغير")
                    return ParseDeclaration();
                else if (CurrentToken() != null && char.IsLetter(CurrentToken()[0]))
                    return ParseAssignment();
                else
                    throw new Exception($"Syntax Error: Unexpected token '{CurrentToken()}'");
            }

            private ParseTreeNode ParseIfStatement()
            {
                ParseTreeNode ifNode = new ParseTreeNode("<if_statement>");

                Match("اذا");
                ifNode.AddChild(new ParseTreeNode("اذا"));

                Match("(");
                ifNode.AddChild(new ParseTreeNode("("));
                ifNode.AddChild(ParseCondition());
                Match(")");
                ifNode.AddChild(new ParseTreeNode(")"));

                Match("{");
                ifNode.AddChild(new ParseTreeNode("{"));

                
                while (CurrentToken() != "}")
                {
                    ifNode.AddChild(ParseStatement());
                }

                Match("}");
                ifNode.AddChild(new ParseTreeNode("}"));

                return ifNode;
            }

            private ParseTreeNode ParseWhileStatement()
            {
                ParseTreeNode whileLoopNode = new ParseTreeNode("<while_loop>");

                Match("طالما");
                whileLoopNode.AddChild(new ParseTreeNode("طالما"));

                Match("(");
                whileLoopNode.AddChild(new ParseTreeNode("("));
                whileLoopNode.AddChild(ParseCondition());
                Match(")");
                whileLoopNode.AddChild(new ParseTreeNode(")"));

                Match("{");
                whileLoopNode.AddChild(new ParseTreeNode("{"));

                
                while (CurrentToken() != "}")
                {
                    whileLoopNode.AddChild(ParseStatement()); 
                }

                Match("}");
                whileLoopNode.AddChild(new ParseTreeNode("}"));

                return whileLoopNode;
            }

            private bool IsIdentifier(string token)
            {
                return Regex.IsMatch(token, @"\b[_a-zA-Z][\w]*\b");
            }

            private ParseTreeNode ParseDeclaration()
            {
                ParseTreeNode declarationNode = new ParseTreeNode("<declaration>");
                Match("متغير");
                declarationNode.AddChild(new ParseTreeNode(CurrentToken())); 
                Match(CurrentToken()); 
                Match("=");
                declarationNode.AddChild(new ParseTreeNode("="));
                declarationNode.AddChild(ParseExpression()); 
                Match(";");
                declarationNode.AddChild(new ParseTreeNode(";"));
                return declarationNode;
            }

            private ParseTreeNode ParseAssignment()
            {
                ParseTreeNode assignmentNode = new ParseTreeNode("<assignment>");
                assignmentNode.AddChild(new ParseTreeNode(CurrentToken())); 
                Match(CurrentToken()); 
                Match("=");
                assignmentNode.AddChild(new ParseTreeNode("="));
                assignmentNode.AddChild(ParseExpression());
                Match(";");
                assignmentNode.AddChild(new ParseTreeNode(";"));
                return assignmentNode;
            }

            private ParseTreeNode ParseExpression()
            {
                ParseTreeNode exprNode = new ParseTreeNode("<expression>");
                exprNode.AddChild(ParseTerm());

                while (CurrentToken() == "+" || CurrentToken() == "-")
                {
                    string operatorToken = CurrentToken();
                    Match(operatorToken);
                    exprNode.AddChild(new ParseTreeNode(operatorToken));
                    exprNode.AddChild(ParseTerm()); 
                }

                return exprNode;
            }

            private ParseTreeNode ParseTerm()
            {
                ParseTreeNode termNode = new ParseTreeNode("<term>");

                termNode.AddChild(ParseFactor()); 

                while (CurrentToken() == "*" || CurrentToken() == "/")
                {
                    string operatorToken = CurrentToken();
                    Match(operatorToken);
                    termNode.AddChild(new ParseTreeNode(operatorToken));
                    termNode.AddChild(ParseFactor()); 
                }

                return termNode;
            }

            private ParseTreeNode ParseFactor()
            {
                ParseTreeNode factorNode = new ParseTreeNode("<factor>");

                if (Regex.IsMatch(CurrentToken(), @"\b[_a-zA-Z][\w]*\b"))
                {
                    factorNode.AddChild(new ParseTreeNode("IDENT"));
                    factorNode.AddChild(new ParseTreeNode(CurrentToken()));
                    Match(CurrentToken());
                }
                else if (Regex.IsMatch(CurrentToken(), @"\b\d+\b"))
                {
                    factorNode.AddChild(new ParseTreeNode("NUM"));
                    factorNode.AddChild(new ParseTreeNode(CurrentToken()));
                    Match(CurrentToken());
                }
                else
                {
                    throw new Exception($"Syntax Error: Unexpected token '{CurrentToken()}' in factor");
                }

                return factorNode;
            }

            private ParseTreeNode ParseCondition()
            {
                ParseTreeNode conditionNode = new ParseTreeNode("<condition>");
                conditionNode.AddChild(ParseExpression());
                conditionNode.AddChild(ParseRelationalOperator());
                conditionNode.AddChild(ParseExpression());
                return conditionNode;
            }

            private ParseTreeNode ParseRelationalOperator()
            {
                ParseTreeNode relationalOpNode = new ParseTreeNode("<relational_operator>");
                if (CurrentToken() == "==" || CurrentToken() == "!=" || CurrentToken() == ">" || CurrentToken() == "<" || CurrentToken() == ">=" || CurrentToken() == "<=")
                {
                    relationalOpNode.AddChild(new ParseTreeNode(CurrentToken()));
                    Match(CurrentToken());
                }
                else
                {
                    throw new Exception($"Syntax Error: Expected relational operator, found '{CurrentToken()}'");
                }
                return relationalOpNode;
            }
        }

        
    }
}