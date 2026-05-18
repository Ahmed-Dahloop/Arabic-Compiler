# Arabic-Compiler

## 📌 Project Description
This project is a **lexical analyzer (scanner)** for an Arabic-based programming language.  
It reads source code written in Arabic keywords and converts it into a list of tokens using regular expressions.

---

## 🎯 Objective
Build a scanner that:
- Reads input source code
- Identifies tokens using regex rules
- Ignores whitespace
- Outputs a list of tokens

---

## 🧩 Token Specification

| Token Name | Description | Regex | Examples |
|------------|-------------|-------|----------|
| KEYWORD | Arabic reserved words | اذا \| طالما \| متغير | اذا, طالما, متغير |
| IDENT | Identifiers (variables/functions) | `[a-zA-Z_]\w*` | x, اسم, var_1 |
| NUM | Integer numbers | `\d+` | 10, 42, 2024 |
| OPERATOR | Arithmetic & relational operators | + - * / < > != == <= >= | x+y, x>5 |
| ASSIGN | Assignment operator | = | x = 5 |
| LPAREN | Left parenthesis | \( | ( |
| RPAREN | Right parenthesis | \) | ) |
| LBRACE | Left brace | \{ | { |
| RBRACE | Right brace | \} | } |
| SEMICOLON | Statement end | ; | ; |
| WS | Whitespace (ignored) | \s+ | space, tab |

---

## 📜 Language Rules

### 1. Keywords
Reserved words in Arabic language:
- اذا → if condition
- طالما → while loop
- متغير → variable declaration

---

### 2. Identifiers
Must:
- Start with letter or `_`
- Followed by letters or numbers

✔ Valid:
- x, _myVar, اسم  
❌ Invalid:
- 1var, @name

---

### 3. Numbers
Only integers supported:
✔ 10, 42, 2024  
❌ 3.14, -5

---

### 4. Operators
- Arithmetic: + - * /
- Relational: == != > < >= <=

---

### 5. Other Symbols
- = assignment
- ( ) grouping
- { } blocks
- ; statement end

---

متغير x = 10;
KEYWORD: متغير
IDENT: x
ASSIGN: =
NUM: 10
SEMICOLON: ;
